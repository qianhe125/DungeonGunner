using UnityEngine;

[CreateAssetMenu(menuName ="RPG Setup/Default Stat Setup",fileName ="Default Stat Setup")]
public class Stat_SetupSO:ScriptableObject
{
    [Header("Resources")]
    public float maxHealth=100;
    public float healthRegen;

    [Header("Offense-Physical Damage")]
    public float attackSpeed=1;
    public float damage=10;//攻击力
    public float critPower=150;//暴击伤害
    public float critChance;//暴击率
    public float armorReduction;//护甲穿透
    [Header("Offense-Elemental Damage")]
    public float fireDamage;
    public float iceDamage;
    public float lightningDamage;
    [Header("Defense-Physical Defense")]
    //物理防御
    public float armor;//护甲值
    public float evasion;//闪避值
    [Header("Defense-Elemental Defense")]
    //元素抵抗
    public float fireRes;
    public float iceRes;
    public float lightningRes;

    [Header("Major Stats")]
    public float strength;
    public float agility;//敏捷度
    public float intelligences;//智力
    public float vitality;//活力
}
