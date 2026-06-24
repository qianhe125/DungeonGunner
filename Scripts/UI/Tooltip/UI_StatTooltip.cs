using TMPro;
using UnityEngine;

public class UI_StatTooltip : UI_Tooltip
{
    private Player_Stats player_Stats;
    [SerializeField] private TextMeshProUGUI textStatTooltip;

    protected override void Awake()
    {
        base.Awake();
        player_Stats = FindFirstObjectByType<Player_Stats>();
        textStatTooltip = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void ShowTooltip(bool show, RectTransform targetRect, StatType statType)
    {
        base.ShowTooltip(show, targetRect);
        textStatTooltip.text = GetStatTooltip(statType);
    }

    public string GetStatTooltip(StatType type)
    {
        return type switch
        {
            //Major Stats
            StatType.Strength => "每点增加一点伤害和0.5%的暴击伤害",
            StatType.Agility => "每点增加0.5%的闪避和0.3%的暴击几率",
            StatType.Intelligence => "每点增加0,5%的元素抵抗和1点的元素伤害(如果元素伤害的值为0,将无效益)",
            StatType.Vitality => "每点增加5点最大血量和1点护甲值",
            //Offense
            StatType.Damage => "决定玩家的物理伤害",
            StatType.CritChance => "决定玩家能否造成暴击伤害",
            StatType.CritPower => "造成暴击伤害的倍率",
            StatType.ArmorReduction => "一定比例的伤害将被忽略",
            StatType.AttackSpeed => "决定你的攻击速度",
            //Defense
            StatType.MaxHealth => "决定你的最大血量",
            StatType.HealthRegen => "决定每秒恢复多少血量",
            StatType.Evasion => $"有几率躲避攻击,最大上限是{UtilityHelper.evasionMax}",
            StatType.Armor => $"减少收到的物理伤害,护甲减伤的最大值,最大上限是{UtilityHelper.armorMitigationMax}",
            //Elemental damage stats
            StatType.IceDamage => "决定你的冰属性伤害",
            StatType.FireDamage => "决定你的火属性攻击力",
            StatType.LightningDamage => "决定你的雷属性攻击力",
            StatType.ElementalDamage => "总的元素伤害由三种元素共同决定\n" +
                                                                "攻击产生的元素减益效果将对应自身最高数值的元素属性\n" +
                                                                "其他的元素将贡献50%的伤害收益\n" +
                                                                $"当前的元素为 : {UtilityHelper.GetElementNameByType(player_Stats.GetCurrentElementType())}",
            //Elemental damage stats
            StatType.IceResistance => "减少受到的冰属性伤害",
            StatType.FireResistance => "减少受到的火属性伤害",
            StatType.LightningResistance => "减少受到的雷属性伤害",
            _ => "",
        };
    }
}