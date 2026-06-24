using Sirenix.OdinInspector;
using System;
using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    [SerializeField] private Stat_SetupSO setup;
    [SerializeField] private Stat_ResourceGroup resources;
    [SerializeField] private Stat_OffenseGroup offense;
    [SerializeField] private Stat_MajorGroup major;
    [SerializeField] private Stat_DefenseGroup defense;

    public Stat_ResourceGroup ResourceGroup => resources;
    public Stat_MajorGroup Major => major;
    public Stat_DefenseGroup Defense => defense;
    public Stat_OffenseGroup Offense => offense;

    public AttackData GetAttackData(DamageScaleData damageScale)
    {
        return new AttackData(this, damageScale);
    }

    private void OnValidate()
    {
        ApplyDefaultStatSetup();
    }

    #region Setup

    [ContextMenu("设置默认属性")]
    [Title("设置默认属性"), Button(ButtonHeight = 50), GUIColor("green")]
    public void ApplyDefaultStatSetup()
    {
        if (setup == null)
        {
            Debug.Log("No default stat setup assigned");
            return;
        }

        resources.maxHealth.SetBaseValue(setup.maxHealth);
        resources.healthRegen.SetBaseValue(setup.healthRegen);

        major.strength.SetBaseValue(setup.strength);
        major.agility.SetBaseValue(setup.agility);
        major.intelligences.SetBaseValue(setup.intelligences);
        major.vitality.SetBaseValue(setup.vitality);

        offense.attackSpeed.SetBaseValue(setup.attackSpeed);
        offense.damage.SetBaseValue(setup.damage);
        offense.critChance.SetBaseValue(setup.critChance);
        offense.critPower.SetBaseValue(setup.critPower);
        offense.armorReduction.SetBaseValue(setup.armorReduction);

        offense.iceDamage.SetBaseValue(setup.iceDamage);
        offense.fireDamage.SetBaseValue(setup.fireDamage);
        offense.lightningDamage.SetBaseValue(setup.lightningDamage);

        defense.armor.SetBaseValue(setup.armor);
        defense.evasion.SetBaseValue(setup.evasion);

        defense.iceRes.SetBaseValue(setup.iceRes);
        defense.fireRes.SetBaseValue(setup.fireRes);
        defense.lightningRes.SetBaseValue(setup.lightningRes);
    }

    public Stats GetStatsBtType(StatType statType)
    {
        return statType switch
        {
            StatType.MaxHealth => resources.maxHealth,
            StatType.HealthRegen => resources.healthRegen,
            StatType.Strength => major.strength,
            StatType.Agility => major.agility,
            StatType.Intelligence => major.intelligences,
            StatType.Vitality => major.vitality,
            StatType.AttackSpeed => offense.attackSpeed,
            StatType.Damage => offense.damage,
            StatType.CritChance => offense.critChance,
            StatType.CritPower => offense.critPower,
            StatType.ArmorReduction => offense.armorReduction,
            StatType.FireDamage => offense.fireDamage,
            StatType.IceDamage => offense.iceDamage,
            StatType.LightningDamage => offense.lightningDamage,
            StatType.Armor => defense.armor,
            StatType.Evasion => defense.evasion,
            StatType.IceResistance => defense.iceRes,
            StatType.FireResistance => defense.fireRes,
            StatType.LightningResistance => defense.lightningRes,
            _ => null,
        };
    }

    #endregion Setup

    public ElementType GetCurrentElementType()
    {
        GetElementalDamage(out ElementType elementType);
        return elementType;
    }

    public float GetElementalDamage(out ElementType elementType, float scaleFactor = 1f)
    {
        float fireDamage = offense.fireDamage.GetValue();
        float iceDamage = offense.iceDamage.GetValue();
        float lightningDamage = offense.lightningDamage.GetValue();
        float bonusElementalDamage = major.intelligences.GetValue();

        float highestDamage = Mathf.Max(fireDamage, iceDamage, lightningDamage);
        if (highestDamage == 0)
        {
            elementType = ElementType.None;
            return 0;
        }
        float effectValue;
        if (fireDamage == highestDamage)
        {
            elementType = ElementType.Fire;
            effectValue = fireDamage + iceDamage * 0.5f + lightningDamage * 0.5f;
        }
        else if (iceDamage == highestDamage)
        {
            elementType = ElementType.Ice;
            effectValue = fireDamage * 0.5f + iceDamage + lightningDamage * 0.5f;
        }
        else
        {
            elementType = ElementType.Lightning;
            effectValue = fireDamage * 0.5f + iceDamage * 0.5f + lightningDamage;
        }

        float finalDamage = effectValue + bonusElementalDamage;
        return finalDamage * scaleFactor;
    }

    public float GetBaseDamage() => offense.damage.GetValue() + major.strength.GetValue();

    public float GetCritChance() => offense.critChance.GetValue() + major.agility.GetValue() * .3f;

    public float GetCritPower() => offense.critPower.GetValue() + (major.strength.GetValue() * .5f);

    public float GetBaseArmor() => defense.armor.GetValue() + major.vitality.GetValue();

    public float GetPercentageSpeed() => offense.attackSpeed.GetValue() / 100f;

    //只会得到0~1之间的小数
    public float GetElementalResistance(ElementType element, float scaleFactor = 1f)
    {
        float baseResistance = element switch
        {
            ElementType.None => 0,
            ElementType.Fire => defense.fireRes.GetValue(),
            ElementType.Ice => defense.iceRes.GetValue(),
            ElementType.Lightning => defense.lightningRes.GetValue(),
            _ => throw new System.NotImplementedException(),
        };
        float bonusResistance = major.intelligences.GetValue() * 0.5f;
        float resistance = (baseResistance + bonusResistance) / 100f;
        float resistanceCap = UtilityHelper.elementalResistanceMax;
        return Mathf.Clamp(resistance, 0, resistanceCap);
    }

    public float GetPhysicalDamage(out bool isCrit, float scaleFactor = 1f)
    {
        float baseDamage = GetBaseDamage();
        float critChance = GetCritChance();
        float critPower = GetCritPower() / 100f;

        isCrit = UnityEngine.Random.Range(0, 100) < critChance;
        float finalDamage = isCrit ? baseDamage * critPower : baseDamage;
        return finalDamage * scaleFactor;
    }

    public float GetArmorReduction()
    {
        return offense.armorReduction.GetValue() / 100f;
    }

    public float GetArmorMitigation(float armorReduction)
    {
        float totalArmor = GetBaseArmor();

        float reductionMultiplier = Mathf.Clamp(1 - armorReduction, 0, 1f);
        float effectArmor = totalArmor * reductionMultiplier;
        //100作为一个参考值
        float mitigation = effectArmor / (effectArmor + 100f);

        float mitigationCap = UtilityHelper.armorMitigationMax;

        return Mathf.Clamp(mitigation, 0, mitigationCap);
    }

    public float GetMaxHealth()
    {
        float baseHP = resources.maxHealth.GetValue();
        float bonus = 5 * major.vitality.GetValue();

        return baseHP + bonus;
    }

    public float GetEvasion()
    {
        float baseEvasion = defense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * 0.5f;

        float referenceValue = 100f;//150f=>50%,100f=>60%,50f=>80%

        float totalEvasion = baseEvasion + bonusEvasion;
        float finalEvasion = totalEvasion / (totalEvasion + referenceValue);

        float evasionCap = UtilityHelper.evasionMax;
        float value = Mathf.Clamp(finalEvasion, 0, evasionCap);
        return (float)Math.Round(value, 2);//四舍五入精确到小数点后两位
    }
}