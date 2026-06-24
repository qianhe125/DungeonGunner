using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity
{
    private static Player instance;

    public static Player Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<Player>();
                if (Instance == null)
                {
                    Debug.Log("未找到");
                }
            }
            return instance;
        }
    }

    public static Action OnPlayerDeath;

    public UI ui { get; private set; }
    public Player_SkillManager skillManager { get; private set; }
    public Player_VFX vfx { get; private set; }
    public Entity_Health health { get; private set; }
    public Entity_StatusHandler statusHandler { get; private set; }
    public Player_Stats playerStats { get; private set; }
    public Player_Combat playerCombat { get; private set; }
    public Inventory_Player playerInventory { get; private set; }

    #region States

    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }
    public Player_WallSlideState wallSlideState { get; private set; }
    public Player_WallJumpState wallJumpState { get; private set; }
    public Player_DashState dashState { get; private set; }
    public Player_BasicAttack attackState { get; private set; }
    public Player_JumpAttackState jumpAttackState { get; private set; }
    public Player_DeadState deadState { get; private set; }
    public Player_CounterAttackState counterAttackState { get; private set; }
    public Player_SwordThrowState swordThrowState { get; private set; }

    public Player_SwordComeback swordComeback { get; private set; }

    public Player_DomainExpansionState domainExpansionState { get; private set; }

    #endregion States

    public PlayerInputSet playerInput { get; private set; }
    public Vector2 moveInput { get; private set; }
    public Vector2 mousePosition { get; private set; }
    private Coroutine queuedAttackCo;

    [Title("移动速度"), BoxGroup("移动信息")]
    [SerializeField] private float moveSpeed;

    [Title("跳跃的力量"), BoxGroup("移动信息")]
    [SerializeField] private float jumpForce = 12f;

    [Title("空中左右移动的距离"), PropertyRange(0, 1), BoxGroup("移动信息")]
    public float inAirMultiplier = .7f;

    [Title("墙的阻力"), PropertyRange(0, 1), BoxGroup("移动信息")]
    public float wallSlideMultiplier = .7f;

    [ShowInInspector, Title("墙上跳跃的力大小"), BoxGroup("移动信息")]
    [SerializeField] private Vector2 wallJumpForce = new Vector2(6, 12);

    [Title("冲刺时间"), BoxGroup("移动信息")]
    public float dashDuration = .25f;

    [Title("冲刺速度"), BoxGroup("移动信息")]
    public float dashSpeed = 20;

    [Title("攻击时的冲击力"), BoxGroup("攻击信息")]
    [SerializeField] private List<Vector2> attackVelocity = new List<Vector2>();

    [Title("攻击时间"), BoxGroup("攻击信息")]
    public float attackVelocityDuration = .1f;

    [Title("攻击段数被重置的时间"), BoxGroup("攻击信息")]
    public float attackResetTime = 1f;

    [Title("攻击时下落的力"), BoxGroup("攻击信息")]
    [SerializeField] private Vector2 jumpAttackVelocity;

    public float GetMoveSpeed() => activeSlowMultiplier * moveSpeed;

    public float GetJumpSpeed() => activeSlowMultiplier * jumpForce;

    public Vector2 GetWallJumpSpeed() => activeSlowMultiplier * wallJumpForce;

    public Vector2 GetJumpAttackVelocity() => activeSlowMultiplier * jumpAttackVelocity;

    public List<Vector2> GetAttackVelocityArray()
    {
        if (attackVelocity.Count == 0)
        {
            Debug.Log("数组为0");
            return null;
        }
        List<Vector2> newAttackVelocityArray = new List<Vector2>(attackVelocity.Count);
        for (int i = 0; i < attackVelocity.Count; i++)
        {
            newAttackVelocityArray.Add(attackVelocity[i] * activeSlowMultiplier);
        }
        return newAttackVelocityArray;
    }

    protected override void Awake()
    {
        base.Awake();

        ui = FindAnyObjectByType<UI>();
        playerInput = new PlayerInputSet();
        skillManager = GetComponentInChildren<Player_SkillManager>();
        vfx = GetComponent<Player_VFX>();
        statusHandler = GetComponent<Entity_StatusHandler>();
        health = GetComponent<Entity_Health>();
        playerStats = GetComponent<Player_Stats>();
        playerCombat = GetComponent<Player_Combat>();
        playerInventory = GetComponent<Inventory_Player>();

        #region States

        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "dash");
        attackState = new Player_BasicAttack(this, stateMachine, "basicAttack");
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "jumpAttack");
        deadState = new Player_DeadState(this, stateMachine, "dead");
        counterAttackState = new Player_CounterAttackState(this, stateMachine, "counterAttack");
        swordThrowState = new Player_SwordThrowState(this, stateMachine, "swordThrow");
        swordComeback = new Player_SwordComeback(this, stateMachine, "swordComeback");
        domainExpansionState = new Player_DomainExpansionState(this, stateMachine, "jumpFall");

        #endregion States
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    public void TeleportPlayer(Vector3 position) => transform.position = position;

    public override void EntityDeath()
    {
        base.EntityDeath();
        OnPlayerDeath?.Invoke();
        stateMachine.ChangeState(deadState);
    }

    public void EnterAttackStateWithDelay()
    {
        if (queuedAttackCo != null)
        {
            StopCoroutine(queuedAttackCo);
        }
        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    private void TryInteract()
    {
        Transform closest = null;
        float closestDistance = Mathf.Infinity;
        Collider2D[] objectsAround = Physics2D.OverlapCircleAll(transform.position, 1.5f);

        foreach (var target in objectsAround)
        {
            IInteractable interactable = target.GetComponent<IInteractable>();
            if (interactable == null) { continue; }
            float distance = Vector2.Distance(transform.position, target.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = target.transform;
            }
        }
        if (closest == null)
        {
            return;
        }
        closest.GetComponent<IInteractable>().Interact();
    }

    private IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(attackState);
    }

    private void OnEnable()
    {
        playerInput.Enable();
        playerInput.Player.Move.performed += (ctx) =>
        {
            moveInput = ctx.ReadValue<Vector2>();
        };
        playerInput.Player.Move.canceled += (ctx) =>
        {
            moveInput = Vector2.zero;
        };
        playerInput.Player.ToggleSkillTree.performed += _ =>
        {
            ui.ToggleSkillTreeUI();
        };
        playerInput.Player.ToggleInventory.performed += _ =>
        {
            ui.ToggleInventoryPanelUI();
        };
        playerInput.Player.Spell.performed += _ =>
        {
            skillManager.shard.TryUseSkill();
        };
        playerInput.Player.Spell.performed += _ =>
        {
            skillManager.timeEcho.TryUseSkill();
        };
        playerInput.Player.Mouse.performed += (ctx) =>
        {
            mousePosition = ctx.ReadValue<Vector2>();
        };
        playerInput.Player.Interact.performed += _ =>
        {
            TryInteract();
        };
    }

    private void OnDisable()
    {
        playerInput.Disable();
    }
}