using UnityEngine;

public class Player_SkillManager : MonoBehaviour
{
    public Skill_Dash dash { get; private set; }
    public Skill_Shard shard { get; private set; }
    public Skill_ThrowSword throwShard { get; private set; }
    public Skill_TimeEcho timeEcho { get; private set; }
    public Skill_DomainExpansion domainExpansion { get; private set; }
    private Skill_Base[] allSkills;

    private void Awake()
    {
        dash = GetComponentInChildren<Skill_Dash>();
        shard = GetComponentInChildren<Skill_Shard>();
        throwShard = GetComponentInChildren<Skill_ThrowSword>();
        timeEcho = GetComponentInChildren<Skill_TimeEcho>();
        domainExpansion = GetComponentInChildren<Skill_DomainExpansion>();

        allSkills = GetComponentsInChildren<Skill_Base>();
    }

    public void ReduceAllSkillCooldownBy(float amount)
    {
        if (amount <= 0)
            return;
        foreach (var skill in allSkills)
        {
            skill.ReduceCooldownBy(amount);
        }
        Debug.Log("已执行--2");
    }

    public Skill_Base GetSkillByType(SkillType skillType)
    {
        return skillType switch
        {
            SkillType.Dash => dash,
            SkillType.TimeEcho => timeEcho,
            SkillType.TimeShard => shard,
            SkillType.SwordThrow => throwShard,
            SkillType.DomainExpansion => domainExpansion,
            _ => null,
        };
    }
}