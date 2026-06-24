using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class Skill_DomainExpansion : Skill_Base
{
    [Title("上升的速度")]
    public float riseSpeed = 25f;

    [Title("上升的距离")]
    public float riseMaxDistance = 3f;

    [Title("领域展开的大小")]
    public float maxDomainSize = 10;

    [Title("领域展开的速度")]
    public float expandSpeed = 3;

    [SerializeField] private GameObject domainPrefab;

    [Title("施法减速效果升级")]
    [SerializeField] private float slowDownPercent = 0.8f;

    [SerializeField] private float slowDownDomainDuration = 5f;

    [Title("施法持续时间升级")]
    [SerializeField] private float shardCastDomainSlow = 0.5f;

    [SerializeField] private float shardCastDomainDuration = 3f;

    [SerializeField] private int shardsToCast = 20;

    [Title("时间回声的升级")]
    [SerializeField] private float echoCastDomainSlow = 1;

    [SerializeField] private float echoCastDomainDuration = 6;
    [SerializeField] private float healthToRestoreWithEcho = .05f;

    [SerializeField] private int echoToCast = 8;

    private List<Enemy> trappedTargets = new();
    private Transform currentTarget;
    private float spellsPerSecond;
    private float spellCastingTimer;

    public void DoSpellCasting()
    {
        Debug.Log("已执行");
        spellCastingTimer -= Time.deltaTime;
        if (currentTarget == null)
        {
            currentTarget = FindTargetInDomain();
        }
        if (currentTarget != null && spellCastingTimer < 0)
        {
            //每次计时结束会对一名随机敌人发射一枚水晶或者召唤分身攻击
            CastSpell(currentTarget);
            spellCastingTimer = 1 / spellsPerSecond;
            currentTarget = null;
        }
    }

    private void CastSpell(Transform target)
    {
        if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
        {
            Vector3 offset = Random.value < .5f ? new Vector2(1, 0) : new Vector2(-1, 0);
            skillManager.timeEcho.CreateTimeEcho(target.position + offset);
        }
        else if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
        {
            skillManager.shard.CreateRawShard(target, true);
        }
    }

    private Transform FindTargetInDomain()
    {
        trappedTargets.RemoveAll(target => target == null || target.health.isDead);
        if (trappedTargets.Count > 0)
        {
            return null;
        }
        int randomIndex = Random.Range(0, trappedTargets.Count);
        return trappedTargets[randomIndex].transform;
    }

    public float GetDomainDuration()
    {
        if (upgradeType == SkillUpgradeType.Domain_SlowingDown)
        {
            return slowDownDomainDuration;
        }
        else if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
        {
            return shardCastDomainDuration;
        }
        else if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
        {
            return echoCastDomainSlow;
        }
        return 0;
    }

    public int GetSpellToCast()
    {
        if (upgradeType == SkillUpgradeType.Domain_ShardSpam)
        {
            return shardsToCast;
        }
        else if (upgradeType == SkillUpgradeType.Domain_EchoSpam)
        {
            return echoToCast;
        }
        return 0;
    }

    public float GetSlowPercent()
    {
        if (upgradeType == SkillUpgradeType.Domain_SlowingDown)
        {
            return slowDownPercent;
        }
        else
        {
            return shardCastDomainSlow;
        }
    }

    public bool InstantDomain()
    {
        return upgradeType != SkillUpgradeType.Domain_EchoSpam &&
            upgradeType != SkillUpgradeType.Domain_ShardSpam;
    }

    public void CreateDomain()
    {
        spellsPerSecond = GetSpellToCast() / GetDomainDuration();//开始计时

        GameObject domain = Instantiate(domainPrefab, transform.position, Quaternion.identity);
        domain.GetComponent<SkillObject_DomainExpansion>().SetupDomain(this);
    }

    public void AddTarget(Enemy targetToAdd)
    {
        trappedTargets.Add(targetToAdd);
    }

    public void RemoveCertainTarget(Enemy removeTarget)
    {
        trappedTargets.Remove(removeTarget);
    }
}