using System;

[Serializable]
public class ElementalEffectData
{
    public float chillDuration = 3;
    public float chillSlowEffect = 0.6f;

    public float burnDuration;
    public float burnDamage;

    public float shockDuration;
    public float shockDamage;
    public float shockCharge;

    public ElementalEffectData(Entity_Stats stats, DamageScaleData damageScale)
    {
        chillDuration = damageScale.chillDuration;
        chillSlowEffect = damageScale.chillSlowMultiplier;

        burnDuration = damageScale.burnDuration;
        burnDamage = stats.Offense.fireDamage.GetValue() * damageScale.burnDamageScale;

        shockDuration = damageScale.shockDuration;
        shockDamage = stats.Offense.lightningDamage.GetValue() * damageScale.shockDamageScale;
        shockCharge = damageScale.shockCharge;
    }
}