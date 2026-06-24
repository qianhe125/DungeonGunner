using Sirenix.OdinInspector;
using System.Collections;
using UnityEngine;

public class Enemy : Entity
{
    public Enemy_Health health { get; private set; }
    public Enemy_Idle idleState;
    public Enemy_Move moveState;
    public Enemy_Attack attackState;
    public Enemy_BattleState battleState;
    public Enemy_Dead deadState;
    public Enemy_Stunned stunnedState;

    [Title("移动攻击的速度"), BoxGroup("攻击信息")]
    public float battleMoveSpeed = 3f;

    [Title("攻击的范围"), BoxGroup("攻击信息")]
    public float attackDistance = 2f;

    [Title("仇恨持续的时间"), BoxGroup("攻击信息")]
    public float battleTimeDuration = 5f;

    [ReadOnly, BoxGroup("攻击信息")]
    public float lastTimeWasInBattle = 0f;

    [Title("攻击后撤的方向"), BoxGroup("攻击信息")]
    public Vector2 retreatDir;

    [Title("需要后撤的检测范围"), BoxGroup("攻击信息")]
    public float minRetreatDistance = 1f;

    [Title("敌人移动的速度"), BoxGroup("敌人移动")]
    public float moveSpeed = 2f;

    [Title("敌人发呆的速度"), BoxGroup("敌人移动")]
    public float idleTime = 1f;

    [PropertyRange(0f, 2f), Title("移动的动画速度"), BoxGroup("敌人移动")]
    public float moveAnimatorMultiplier = 1f;

    [Title("敌人被反击的时间"), BoxGroup("反击敌人")]
    public float stunnedDuration = 1f;

    [Title("敌人被反击的作用力"), BoxGroup("反击敌人")]
    public Vector2 stunnedVelocity = new Vector2(7, 7);

    [Title("是否可以反击"), BoxGroup("反击敌人"), ReadOnly, ShowInInspector]
    protected bool canBeStunned = false;

    [Title("玩家的层级"), BoxGroup("玩家信息")]
    public LayerMask whatIsPlayer;

    [Title("检测玩家的距离"), BoxGroup("玩家信息")]
    public float checkDistance;

    [Title("检测玩家的点位"), BoxGroup("玩家信息")]
    public Transform playerCheck;

    [Title("攻击检测玩家的点位"), BoxGroup("玩家信息")]
    public Transform attackPlayerCheck;

    public Transform player { get; private set; }

    public float GetMoveSpeed() => moveSpeed * activeSlowMultiplier;

    public float GetBattleMoveSpeed() => battleMoveSpeed * activeSlowMultiplier;

    public void EnabledCounterWindow(bool enable) => canBeStunned = enable;

    protected override void Awake()
    {
        base.Awake();
        health = GetComponent<Enemy_Health>();
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
    }

    public void HandlePlayerDeath()
    {
        stateMachine.ChangeState(idleState);
    }

    public override void EntityDeath()
    {
        base.EntityDeath();
        stateMachine.ChangeState(deadState);
        Destroy(gameObject, 3f);
    }

    public void TryEnterBattleState(Transform player)
    {
        if (stateMachine.currentState == battleState || stateMachine.currentState == attackState)
        {
            return;
        }
        this.player = player;
        stateMachine.ChangeState(battleState);
    }

    public Transform GetPlayerReference()
    {
        if (player == null)
        {
            player = PlayerDetected().transform;
        }
        return player;
    }

    public RaycastHit2D PlayerDetected()//不会出现隔墙检测
    {
        RaycastHit2D hit2D = Physics2D.Raycast(attackPlayerCheck.position, Vector2.right * faceDir, checkDistance, whatIsPlayer | whatIsGround);//墙与玩家同时检测
        if (hit2D.collider == null || hit2D.collider.gameObject.layer != LayerMask.NameToLayer("Player"))//没有检测到或者只要检测到非玩家,都会停止检测
        {
            return default;//collider==null , point==(0,0)
        }
        return hit2D;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.green;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + checkDistance * faceDir, playerCheck.position.y));
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(attackPlayerCheck.position, new Vector3(attackPlayerCheck.position.x + attackDistance * faceDir, attackPlayerCheck.position.y));
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + minRetreatDistance * -1 * faceDir, playerCheck.position.y));
    }

    private void OnEnable()
    {
        Player.OnPlayerDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        Player.OnPlayerDeath -= HandlePlayerDeath;
    }
}