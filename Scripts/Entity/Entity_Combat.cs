using Sirenix.OdinInspector;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class Entity_Combat : MonoBehaviour
{
    [Title("攻击中心点"), BoxGroup("攻击相关")]
    public Transform targetCheck;

    [Title("环绕中心点的圆范围"), BoxGroup("攻击相关")]
    public float targetCheckRadius;

    [Title("会被攻击的层级"), BoxGroup("攻击相关")]
    public LayerMask whatIsTarget;

    [Title("伤害信息")]
    [SerializeField] private DamageScaleData basicAttackScale;

    private Entity_VFX onHitVFX;
    private Entity_Stats stats;

    //监听造成伤害时的数值
    public Action<float> OnDoingPhysicalDamage;

    private void Start()
    {
        onHitVFX = GetComponent<Entity_VFX>();
        stats = GetComponent<Entity_Stats>();
    }

    public void PerformAttack()
    {
        foreach (Collider2D target in GetDetectedCollider())
        {
            //GetComponent<T>() 方法不仅会查找类型 T 完全匹配的组件，还会查找所有 继承自 T 的组件
            IDamagable health = target.GetComponent<IDamagable>();
            if (health == null)
                continue;
            AttackData attackData = stats.GetAttackData(basicAttackScale);

            float elementalDamage = attackData.elementDamage;
            ElementType element = attackData.element;
            float damage = attackData.physicalDamage;
            bool isCrit = attackData.isCrit;

            //Debug.Log("施加的攻击元素为:" + element);

            bool onDamage = health.TakeDamage(damage, elementalDamage, element, transform);//传入的isCrit 作为变量,检测是否出现暴击
            if (element != ElementType.None)
            {
                var statusHandler = target.GetComponent<Entity_StatusHandler>();
                statusHandler?.ApplyStatusElement(element, attackData.effectData);
            }
            if (onDamage)
            {
                OnDoingPhysicalDamage?.Invoke(damage);
                onHitVFX.CreateOnHitVFX(target.transform, isCrit);
            }
            //Debug.Log($"{gameObject.name}...元素伤害为:{elementalDamage}");
        }
    }

    //public void ApplyStatusEffect(Transform target,ElementType element,float scaleFactor=1f)
    //{
    //    Entity_StatusHandler statusHandler=target.GetComponent<Entity_StatusHandler>();
    //    if (statusHandler == null) return;

    //    if (element == ElementType.Ice && statusHandler.CanBeApplied(element))
    //    {
    //        statusHandler.ApplyChilledEffect(defaultDuration, chillSlowMultiplier*scaleFactor);
    //    }
    //    else if (element == ElementType.Fire && statusHandler.CanBeApplied(element))
    //    {
    //        scaleFactor = fireScale;
    //        float fireDamage= stats.Offense.fireDamage.GetValue()*scaleFactor;
    //        statusHandler.ApplyBurnedEffect(defaultDuration, fireDamage);
    //    }
    //    else if(element==ElementType.Lightning && statusHandler.CanBeApplied(element))
    //    {
    //        scaleFactor= lightningScale;
    //        float electrifyDamage=stats.Offense.lightningDamage.GetValue()*scaleFactor;
    //        statusHandler.ApplyShockEffect(defaultDuration, electrifyDamage,electrifyChargeBuildUp);
    //    }
    //}
    protected Collider2D[] GetDetectedCollider()
    {
        return Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, whatIsTarget);
    }

    protected void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }
}