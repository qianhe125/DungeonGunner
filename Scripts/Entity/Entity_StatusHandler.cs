using System.Collections;
using UnityEngine;

public class Entity_StatusHandler : MonoBehaviour
{
    private ElementType currentEffect = ElementType.None;
    private Entity entity;
    private Entity_VFX entityVfx;
    private Entity_Stats stats;
    private Entity_Health health;
    private Coroutine shockCo;

    [SerializeField] private float currentCharge;
    [SerializeField] private float maxCharge = 1f;

    private void Start()
    {
        entity = GetComponent<Entity>();
        entityVfx = GetComponent<Entity_VFX>();
        stats = GetComponent<Entity_Stats>();
        health = GetComponent<Entity_Health>();
    }

    public void RemoveAllNegativeEffects()
    {
        Debug.Log("已执行--1");
        StopAllCoroutines();
        currentEffect = ElementType.None;
        entityVfx.StopAllCoroutine();
    }

    public void ApplyStatusElement(ElementType elementType, ElementalEffectData damageScale)
    {
        if (elementType == ElementType.Ice && CanBeApplied(ElementType.Ice))
        {
            //Debug.Log("冰属性效果:" + damageScale.chillSlowEffect);
            ApplyChilledEffect(damageScale.chillDuration, damageScale.chillSlowEffect);
        }
        if (elementType == ElementType.Fire && CanBeApplied(ElementType.Fire))
        {
            //Debug.Log("火焰伤害:"+damageScale.burnDamage);
            ApplyBurnedEffect(damageScale.burnDuration, damageScale.burnDamage);
        }
        if (elementType == ElementType.Lightning && CanBeApplied(ElementType.Lightning))
        {
            //Debug.Log("电属性效果:" + damageScale.shockDamage);
            ApplyShockEffect(damageScale.shockDuration, damageScale.shockDamage, damageScale.shockCharge);
        }
    }

    private void ApplyShockEffect(float duration, float damage, float charge)
    {
        float lightningResistance = stats.Defense.lightningRes.GetValue();
        float finalDamage = (1 - lightningResistance) * damage;

        currentCharge += charge;
        if (currentCharge >= maxCharge)
        {
            health.ReduceHP(damage);
            entityVfx.CreateLightningStrikeVFX();
            StopShockEffect();
        }

        if (shockCo != null)
        {
            StopCoroutine(shockCo);
        }
        shockCo = StartCoroutine(ShockEffectCo(duration));
    }

    public void StopShockEffect()
    {
        currentEffect = ElementType.Lightning;
        currentCharge = 0;
        entityVfx.StopAllCoroutine();
    }

    private IEnumerator ShockEffectCo(float duration)
    {
        currentEffect = ElementType.Lightning;
        entityVfx.PlayOnStatus(duration, ElementType.Lightning);

        yield return new WaitForSeconds(duration);
        StopShockEffect();
    }

    private void ApplyBurnedEffect(float duration, float totalDamage)
    {
        float fireResistance = stats.Defense.fireRes.GetValue();
        float finalDamage = totalDamage * (1 - fireResistance);

        StartCoroutine(BurnedEffect(duration, finalDamage));
    }

    private IEnumerator BurnedEffect(float duration, float totalDamage)
    {
        currentEffect = ElementType.Fire;
        entityVfx.PlayOnStatus(duration, ElementType.Fire);

        int tickPerSecond = 2;
        int tickCount = Mathf.RoundToInt(duration * tickPerSecond);

        float damagePerTick = totalDamage / tickCount;
        float tickDuration = 1f / tickPerSecond;

        for (int i = 0; i < tickCount; i++)
        {
            health.ReduceHP(damagePerTick);
            //Debug.Log("受到伤害" + damagePerTick);
            yield return new WaitForSeconds(tickDuration);
        }
        currentEffect = ElementType.None;
    }

    private void ApplyChilledEffect(float duration, float slowMultiplier)
    {
        //冰元素抵抗可以减弱减速效果
        float iceResistance = stats.GetElementalResistance(ElementType.Ice);
        float reduceMultiplier = 1 - iceResistance;
        //自身速度减慢,附着元素变化,颜色闪烁
        //Debug.Log("寒冰效果释放");
        entity.SlowDownEntity(duration * reduceMultiplier, slowMultiplier);
        StartCoroutine(ChilledEffectCo(duration * reduceMultiplier));
    }

    private IEnumerator ChilledEffectCo(float duration)
    {
        currentEffect = ElementType.Ice;
        entityVfx.PlayOnStatus(duration, ElementType.Ice);
        yield return new WaitForSeconds(duration);
        currentEffect = ElementType.None;
    }

    public bool CanBeApplied(ElementType element)
    {
        if (element == ElementType.Lightning && currentEffect == ElementType.Lightning)
            return true;

        return currentEffect == ElementType.None;
    }
}