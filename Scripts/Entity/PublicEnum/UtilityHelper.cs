using UnityEngine;

public class UtilityHelper
{
    public const float evasionMax = .6f;

    public const float armorMitigationMax = .8f;

    public const float elementalResistanceMax = 0.75f;

    public static string GetStatNameByType(StatType type)
    {
        return type switch
        {
            StatType.MaxHealth => "最大生命值",
            StatType.HealthRegen => "生命恢复",
            StatType.Strength => "力量",
            StatType.Agility => "灵敏",
            StatType.Intelligence => "智力",
            StatType.Vitality => "活力",
            StatType.AttackSpeed => "攻击速度",
            StatType.Damage => "伤害",
            StatType.CritChance => "暴击率",
            StatType.CritPower => "暴击伤害",
            StatType.ArmorReduction => "护甲穿透",
            StatType.FireDamage => "火属性伤害",
            StatType.IceDamage => "冰属性伤害",
            StatType.LightningDamage => "雷属性伤害",
            StatType.Armor => "护甲",
            StatType.Evasion => "闪避",
            StatType.IceResistance => "冰属性抵抗",
            StatType.FireResistance => "火属性抵抗",
            StatType.LightningResistance => "雷属性抵抗",
            StatType.ElementalDamage => "元素伤害",
            _ => "未知属性",
        };
    }

    public static bool IsPercentageStat(StatType type)
    {
        return type switch
        {
            StatType.CritChance => true,
            StatType.CritPower => true,
            StatType.ArmorReduction => true,
            StatType.IceResistance => true,
            StatType.FireResistance => true,
            StatType.LightningResistance => true,
            StatType.AttackSpeed => true,
            StatType.Evasion => true,
            _ => false,
        };
    }

    public static string GetElementNameByType(ElementType elementType)
    {
        return elementType switch
        {
            ElementType.None => "暂无",
            ElementType.Fire => "火属性",
            ElementType.Ice => "冰属性",
            ElementType.Lightning => "雷属性",
            _ => "",
        };
    }
}