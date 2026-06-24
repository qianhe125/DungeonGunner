using Sirenix.OdinInspector;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Skill Data", fileName = "Skill Data - ")]
public class Skill_DataSO:ScriptableObject 
{
    [Title("技能名称")]
    public string displayName;
    [TextArea] [Title("技能描述")]
    public string description;
    [Title("技能图片")]
    public Sprite icon;

    [Title("花费的天赋点")]
    public int cost;
    [Title("是否默认解锁")]
    public bool unlockByDefault;
    [Title("技能类型")]
    public SkillType skillType;
    [Title("技能升级的信息")]
    public UpgradeData upgradeData;
    public SkillUpgradeType _UpgradeType => upgradeData.upgradeType;
}
[Serializable]
public class UpgradeData
{
    [Title("升级类型")]
    public SkillUpgradeType upgradeType;
    [Title("冷却时间")]
    public float cooldown;
    public DamageScaleData damageScale;
}