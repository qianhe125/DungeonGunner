using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_StatSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Player_Stats playerStats;
    private RectTransform rect;
    private UI ui;

    [SerializeField] private StatType statType;
    [SerializeField] private TextMeshProUGUI statName;
    [SerializeField] private TextMeshProUGUI statValue;

    private void OnValidate()
    {
        gameObject.name = "UI_Slot_" + UtilityHelper.GetStatNameByType(statType);
        statName.text = UtilityHelper.GetStatNameByType(statType);
    }

    private void Awake()
    {
        ui = GetComponentInParent<UI>();
        rect = GetComponent<RectTransform>();
        playerStats = FindFirstObjectByType<Player_Stats>();
    }

    public void UpdateStatValue()
    {
        if (playerStats == null)
        {
            Debug.Log("player_Stats未找到");
        }
        Stats statToUpdate = playerStats.GetStatsBtType(statType);
        if (statToUpdate == null && statType != StatType.ElementalDamage)//ElementalDamage类型一定找不到,所以不需要返回
        {
            Debug.Log(statType + "存在问题");
            return;
        }
        statValue.text = GetStatsValue(statType).ToString() + (UtilityHelper.IsPercentageStat(statType) ? "%" : "");
    }

    public float GetStatsValue(StatType statType)
    {
        return statType switch
        {
            //Major Stats
            StatType.Strength => playerStats.Major.strength.GetValue(),
            StatType.Agility => playerStats.Major.agility.GetValue(),
            StatType.Intelligence => playerStats.Major.intelligences.GetValue(),
            StatType.Vitality => playerStats.Major.vitality.GetValue(),
            //Offense
            StatType.Damage => playerStats.GetBaseDamage(),
            StatType.CritChance => playerStats.GetCritChance(),
            StatType.CritPower => playerStats.GetCritPower(),
            StatType.ArmorReduction => playerStats.GetArmorReduction() * 100,
            StatType.AttackSpeed => (playerStats.GetPercentageSpeed() * 100f),
            //Defense
            StatType.MaxHealth => playerStats.GetMaxHealth(),
            StatType.HealthRegen => playerStats.ResourceGroup.healthRegen.GetValue(),
            StatType.Evasion => playerStats.GetEvasion() * 100,
            StatType.Armor => playerStats.GetBaseArmor(),
            //Elemental damage stats
            StatType.IceDamage => playerStats.Offense.iceDamage.GetValue(),
            StatType.FireDamage => playerStats.Offense.fireDamage.GetValue(),
            StatType.LightningDamage => playerStats.Offense.lightningDamage.GetValue(),
            StatType.ElementalDamage => playerStats.GetElementalDamage(out ElementType element, 1),
            //Elemental damage stats
            StatType.IceResistance => playerStats.GetElementalResistance(ElementType.Ice) * 100,
            StatType.FireResistance => playerStats.GetElementalResistance(ElementType.Fire) * 100,
            StatType.LightningResistance => playerStats.GetElementalResistance(ElementType.Lightning) * 100,
            _ => 0,
        };
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.statTooltip.ShowTooltip(true, rect, statType);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.statTooltip.ShowTooltip(false, null);
    }
}