using Sirenix.OdinInspector;
using System;
using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    [Title("技能类型"), BoxGroup("技能信息")] public SkillType skillType;
    [Title("升级类型"), BoxGroup("技能信息")] public SkillUpgradeType upgradeType;
    [Title("冷却时间"), BoxGroup("技能信息")] public float cooldown;

    [ShowInInspector, BoxGroup("技能信息")] private float lastTimeUsed;
    [ShowInInspector, BoxGroup("技能信息")] public DamageScaleData damageScale { get; private set; } = new DamageScaleData();
    public Player player { get; private set; }
    public Entity_Health health { get; private set; }
    public Player_SkillManager skillManager { get; private set; }

    protected virtual void Awake()
    {
        player = GetComponentInParent<Player>();
        health = GetComponentInParent<Entity_Health>();
        skillManager = GetComponentInParent<Player_SkillManager>();
        lastTimeUsed = lastTimeUsed - cooldown;
    }

    private void Update()
    {
    }

    public void SetSkillUpgradeType(UpgradeData upgradeData)
    {
        this.upgradeType = upgradeData.upgradeType;
        cooldown = upgradeData.cooldown;
        this.damageScale = upgradeData.damageScale;
        ResetCooldown();
    }

    public virtual void TryUseSkill()
    {
    }

    public virtual bool CanUseThisSkill()
    {
        if (upgradeType == SkillUpgradeType.None)
        {
            return false;
        }

        if (OnCoolDown())
        {
            Debug.Log("冷却中");
            return false;
        }

        return true;
    }

    protected bool Unlocked(SkillUpgradeType upgradeToCheck) => upgradeType == upgradeToCheck;

    protected bool OnCoolDown() => Time.time < lastTimeUsed + cooldown;

    public void SetSkillOnCooldown() => lastTimeUsed = Time.time;

    public void ReduceCooldownBy(float cooldownReduction) => lastTimeUsed += cooldownReduction;

    public void ResetCooldown() => lastTimeUsed = Time.time - cooldown;
}