using System;
using UnityEngine;

[Serializable]
public class Stat_OffenseGroup
{
    public Stats attackSpeed;

    public Stats damage;//攻击力
    public Stats critPower;//暴击伤害
    public Stats critChance;//暴击率
    public Stats armorReduction;//护甲穿透

    public Stats fireDamage;
    public Stats iceDamage;
    public Stats lightningDamage;
}