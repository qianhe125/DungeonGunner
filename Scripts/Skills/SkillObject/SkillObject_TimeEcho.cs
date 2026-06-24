using UnityEngine;

public class SkillObject_TimeEcho : SkillObject_Base
{
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private GameObject deathEffect;
    [SerializeField] private GameObject healHealthVFX;
    [SerializeField] private float wispMoveSpeed = 15f;

    public int maxAttackCount { get; private set; }

    private Skill_TimeEcho timeEcho;
    private float timeEchoDuration;
    private Transform playerPos;
    private bool shouldMoveToPlayer;
    private VFXAutoController vfxController;
    private Entity_Health playerHealth;
    private Player_SkillManager skillManager;
    private Entity_StatusHandler statusHandler;
    private SkillObject_Health skillObjectHealth;

    protected override void Awake()
    {
        base.Awake();
        skillObjectHealth = GetComponent<SkillObject_Health>();
        healHealthVFX.SetActive(false);
    }

    private void Update()
    {
        if (shouldMoveToPlayer)
        {
            HandleWispMovement();
        }
        else
        {
            HorizontalMovement();
            anim.SetFloat("yVelocity", rg.linearVelocityY);
        }
    }

    private void HandleWispMovement()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerPos.transform.position, wispMoveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, playerPos.position) < 0.5f && vfxController == null)
        {
            HandleTouch();
            Destroy(gameObject);
        }
    }

    private void HandleTouch()
    {
        float healAmount = skillObjectHealth.lastDamageTaken * timeEcho.GetPercentDamageHealed();
        playerHealth.IncreaseHealth(healAmount);
        //如果不符合升级会减少0
        float amountInSeconds = timeEcho.GetCooldownReduceInSeconds();
        skillManager.ReduceAllSkillCooldownBy(amountInSeconds);

        if (timeEcho.CanRemoveNegativeEffects())
        {
            statusHandler.RemoveAllNegativeEffects();
        }
    }

    public void PerformAttack()
    {
        DamageEnemiesInRadius(targetCheck, 1f);
        if (timeEcho.upgradeType != SkillUpgradeType.TimeEcho_ChanceToMultiply)
        {
            return;
        }
        if (targetGetHit == false)
            return;
        bool canDuplicate = Random.value < timeEcho.GetDuplicateChance();
        float xOffset = transform.position.x < lastTarget.position.x ? 1 : -1;
        if (canDuplicate)
        {
            timeEcho.CreateTimeEcho(lastTarget.position + new Vector3(xOffset, 0, 0));
        }
    }

    public void ShouldMoveToPlayer()
    {
        shouldMoveToPlayer = true;
        healHealthVFX.SetActive(true);
    }

    public void HandleDeath()
    {
        vfxController = Instantiate(deathEffect, transform.position, Quaternion.identity).GetComponent<VFXAutoController>();
        if (timeEcho.ShouldBeWisp())
        {
            TurnIntoWisp(vfxController);
        }
        else
        {
            shouldMoveToPlayer = false;
            Debug.Log("已摧毁-----1");
            Destroy(gameObject);
        }
    }

    private void TurnIntoWisp(VFXAutoController vfxController)
    {
        vfxController.OnDestroyToDo += ShouldMoveToPlayer;
        anim.gameObject.SetActive(false);
        rg.simulated = false;
    }

    public void SetupThisTimeEcho(Skill_TimeEcho timeEcho)
    {
        this.timeEcho = timeEcho;
        this.timeEchoDuration = timeEcho.timeEchoDuration;
        this.playerHealth = timeEcho.player.health;
        maxAttackCount = timeEcho.GetMaxAttackCount();
        damageScaleData = timeEcho.damageScale;
        playerStats = timeEcho.player.stats;
        playerPos = timeEcho.transform.root;
        skillManager = timeEcho.skillManager;
        statusHandler = timeEcho.player.statusHandler;

        FlipToTarget();
        anim.SetBool("canAttack", maxAttackCount > 0);
        Invoke(nameof(HandleDeath), timeEchoDuration);
    }

    private void FlipToTarget()
    {
        Transform target = GetClosestTarget();
        if (target == null) return;
        if (target.position.x < transform.position.x)
        {
            transform.Rotate(0, 180, 0);
        }
    }

    public void HorizontalMovement()
    {
        RaycastHit2D hitGround = Physics2D.Raycast(transform.position, Vector2.down, 1.5f, whatIsGround);
        if (hitGround.collider != null)
        {
            rg.linearVelocity = new Vector2(0, rg.linearVelocityY);
        }
    }
}