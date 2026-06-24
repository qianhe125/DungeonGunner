using Sirenix.OdinInspector;
using UnityEngine;

public class Skill_TimeEcho : Skill_Base
{
    [SerializeField] private GameObject timeEchoPrefab;
    public float timeEchoDuration = 2f;
    public SkillObject_TimeEcho currentTimeEcho { get; private set; }

    [SerializeField, Title("最大攻击数"), PropertyRange(2, 3)] private int maxAttacks = 3;
    [SerializeField, Title("分身复制的概率")] private float duplicateChance = .3f;

    [SerializeField, Title("恢复的血量的比例")] private float damagePercentHealed = .3f;
    [SerializeField, Title("减少的冷却时间")] private float cooldownReducedInSeconds = 2f;

    public float GetPercentDamageHealed()
    {
        if (ShouldBeWisp() == false)
            return 0;
        return damagePercentHealed;
    }

    public float GetCooldownReduceInSeconds()
    {
        if (upgradeType == SkillUpgradeType.TimeEcho_CooldownWisp)
        {
            return cooldownReducedInSeconds;
        }
        else
        {
            return 0;
        }
    }

    public bool CanRemoveNegativeEffects()
    {
        return upgradeType == SkillUpgradeType.TimeEcho_CleanseWisp;
    }

    public override void TryUseSkill()
    {
        if (CanUseThisSkill() == false)
            return;
        if (skillType == SkillType.TimeEcho)
        {
            CreateTimeEcho();
        }
    }

    public bool ShouldBeWisp()
    {
        return Unlocked(SkillUpgradeType.TimeEcho_HealWisp)
            || Unlocked(SkillUpgradeType.TimeEcho_CleanseWisp)
            || Unlocked(SkillUpgradeType.TimeEcho_CooldownWisp);
    }

    public float GetDuplicateChance()
    {
        return duplicateChance;
    }

    public int GetMaxAttackCount()
    {
        if (Unlocked(SkillUpgradeType.TimeEcho_SingleAttack) || Unlocked(SkillUpgradeType.TimeEcho_ChanceToMultiply))
        {
            return 1;
        }
        else if (Unlocked(SkillUpgradeType.TimeEcho_MultiAttack))
        {
            return 3;
        }
        return 0;
    }

    public void CreateTimeEcho(Vector3? targetPos = null)
    {
        Vector3 position = targetPos ?? transform.position;

        currentTimeEcho = Instantiate(timeEchoPrefab, position, Quaternion.identity).GetComponent<SkillObject_TimeEcho>();
        currentTimeEcho.SetupThisTimeEcho(this);
    }
}