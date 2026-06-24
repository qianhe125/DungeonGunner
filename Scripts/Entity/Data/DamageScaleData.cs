using System;
using UnityEngine;

[Serializable]
public class DamageScaleData
{
    [Header("Damage")]
    public float physical = 1;
    public float element = 1;

    [Header("Chill")]
    public float chillDuration=3;
    public float chillSlowMultiplier=.2f;

    [Header("Burn")]
    public float burnDuration = 3f;
    public float burnDamageScale = 1f;
    [Header("Shock")]
    public float shockDuration=3;
    public float shockDamageScale=1;
    public float shockCharge = .4f;
}
