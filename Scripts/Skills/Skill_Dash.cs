using UnityEngine;

public class Skill_Dash : Skill_Base
{
    public override void TryUseSkill()
    {
        if (upgradeType == SkillUpgradeType.None)
        {
            return;
        }
    }

    public void OnStartEffect()
    {
        if (upgradeType == SkillUpgradeType.Dash_CloneOnStart || upgradeType == SkillUpgradeType.Dash_CloneOnStartAndArrival)
        {
            CreateClone();
        }
        if (upgradeType == SkillUpgradeType.Dash_ShardOnStart || upgradeType == SkillUpgradeType.Dash_ShardOnStartAndArrival)
        {
            CreateShard();
        }
    }

    public void OnEndEffect()
    {
        if (upgradeType == SkillUpgradeType.Dash_CloneOnStartAndArrival)
        {
            CreateClone();
        }
        if (upgradeType == SkillUpgradeType.Dash_ShardOnStartAndArrival)
        {
            CreateShard();
        }
    }

    public void CreateShard()
    {
        skillManager.shard.CreateRawShard();
    }

    public void CreateClone()
    {
        skillManager.timeEcho.CreateTimeEcho();
    }
}