using UnityEngine;

public class SkillObject_SwordSpin : SkillObject_Sword
{
    [SerializeField] int maxDistance;
    [SerializeField] float attacksPerSecond;
    [SerializeField] float attackTimer;

    [SerializeField] float existTime;
    [SerializeField] float existTimer;

    private bool returning;
    protected override void Update()
    {
        SwordComeBack();
        HandleAttack();
        HandleStop();
    }
    public override void SetupSword(Skill_ThrowSword throwSword, Vector2 direction)
    {
        base.SetupSword(throwSword, direction);
        maxDistance=throwSword.maxSpinDistance;
        attacksPerSecond=throwSword.attackPerSecond;
        existTime=throwSword.existTime;
        existTimer = existTime;
        anim.SetBool("Spin",true);
    }
    public void HandleAttack()
    {
        existTimer-=Time.deltaTime;
        if (existTimer < 0)
        {
            //返回玩家
            SetRigidBodyEnable(false);
            throwSword.SwordCanComeback();
        }
        attackTimer-=Time.deltaTime;
        if( attackTimer < 0 )
        {
            DamageEnemiesInRadius(transform, 0.8f);
            attackTimer = 1f / attacksPerSecond;
        }
    }
    public void HandleStop()
    {
        float distance = Vector3.Distance(transform.position, swordHolderPos.position);
        if (distance > maxDistance && rg.simulated)
        {
            Debug.Log(maxDistance);
            throwSword.OutOfMixDistance(true);
            throwSword.SetEnableComeback(true);
            shouldComeback = true;
            attacksPerSecond = 1;

            SetRigidBodyEnable(false);
        }
    }
    protected override void StopSword(Collider2D collision)
    {
        HandleSwordTopDownFlip(collision);
        SetRigidBodyEnable(false);
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (returning)
            return;
        bool hitGround = collision.gameObject.layer == LayerMask.NameToLayer("Ground");
        if (hitGround)
        {
            anim.SetBool("Spin", false);
        }
        SetRigidBodyEnable(false);
    }
}
