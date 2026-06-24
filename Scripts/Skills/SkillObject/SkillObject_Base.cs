using Sirenix.OdinInspector;
using UnityEngine;

public class SkillObject_Base : MonoBehaviour
{
    public LayerMask whatIsEnemy;
    public Transform targetCheck;
    public float checkRadius= 0.8f;
    public float damage=10;
    [Title("技能伤害的特效"),Required]public GameObject onHitVfx;

    protected Entity_Stats playerStats;
    protected DamageScaleData damageScaleData;
    protected Skill_Shard shardManager;
    protected ElementType currentElement;
    protected bool targetGetHit;
    protected Transform lastTarget;
    public Animator anim { get; private set; }
    public SpriteRenderer spr {  get; private set; }

    public Rigidbody2D rg {  get; private set; }
    protected virtual void Awake()
    {
        anim=GetComponentInChildren<Animator>();
        spr=GetComponentInChildren<SpriteRenderer>();
        rg=GetComponentInChildren<Rigidbody2D>();
    }
    protected Collider2D[] GetEnemiesAround(Transform t,float radius)
    {
        return Physics2D.OverlapCircleAll(t.position,radius,whatIsEnemy);
    }
   
    protected void DamageEnemiesInRadius(Transform t, float radius)
    {
        foreach (Collider2D target in GetEnemiesAround(t, radius))
        {
            IDamagable damageable=target.GetComponent<IDamagable>();
            if (damageable == null) continue;

            Enemy enemy = target.GetComponent<Enemy>();
            if (enemy != null)
                HandleFlip(enemy);
            AttackData attackData = playerStats.GetAttackData(damageScaleData);
            float elementalDamage = attackData.elementDamage;
            ElementType element = attackData.element;
            float damage = attackData.physicalDamage;
            bool isCrit = attackData.isCrit;

            if (element != ElementType.None)
                target.GetComponent<Entity_StatusHandler>().ApplyStatusElement(element, attackData.effectData);

            targetGetHit = damageable.TakeDamage(damage,elementalDamage,element,transform);
            if(targetGetHit)
            {
                lastTarget = target.transform;
                Instantiate(onHitVfx, target.transform.position, Quaternion.identity);
            }
            currentElement=element;
        }
    }
    public void HandleFlip(Enemy enemy)
    {
        if((transform.position.x<enemy.transform.position.x&&enemy.faceRight)||
            (transform.position.x > enemy.transform.position.x && enemy.faceRight == false))
        {
            enemy.Flip();
        }
    }
    public Transform GetClosestTarget()
    {
        Transform target = null;
        float closestDistance = Mathf.Infinity;
        foreach (var enemy in GetEnemiesAround(transform, 10))
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                target=enemy.transform;
                closestDistance = distance;
            }
        }
        return target;
    }
    private void OnDrawGizmos()
    {
        if (targetCheck == null)
        {
            return;
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(targetCheck.position, checkRadius);
    }
}
