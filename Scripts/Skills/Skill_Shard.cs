using Sirenix.OdinInspector;
using System;
using System.Collections;
using UnityEngine;

public class Skill_Shard : Skill_Base
{
    [Title("爆开时间")] public float detonateTime = 1.25f;
    [Required, Title("碎片预制体")] public GameObject shardPrefab;

    [SerializeField, Title("移动速度"), BoxGroup("升级信息")] private float moveSpeed = 5f;

    [ReadOnly] public bool isRecharging;
    [Title("当前的充电值"), SerializeField] private int currentCharges = 3;
    [Title("最大的充电值"), SerializeField] private int maxCharges = 3;

    [Header("Teleport Shard Upgrade")]
    [SerializeField] private float shardExistDuration = 10f;

    [Header("Health Rewind Shard Upgrade")]
    [SerializeField] private float saveHealthPercent;

    private SkillObject_Shard currentShard;

    protected override void Awake()
    {
        base.Awake();
        currentCharges = maxCharges;
    }

    public override void TryUseSkill()
    {
        if (upgradeType == SkillUpgradeType.None)
        {
            return;
        }
        if (CanUseThisSkill() == false && upgradeType != SkillUpgradeType.Shard_MultiCast)
        {
            return;
        }
        if (upgradeType == SkillUpgradeType.Shard)
        {
            HandleShardNormal();
        }
        if (upgradeType == SkillUpgradeType.Shard_MoveToEnemy)
        {
            HandleShardMove();
        }
        if (upgradeType == SkillUpgradeType.Shard_MultiCast)
        {
            HandleShardMulticast();
        }
        if (upgradeType == SkillUpgradeType.Shard_Teleport)
        {
            HandleShardTeleport();
        }
        if (upgradeType == SkillUpgradeType.Shard_TeleportHpRewind)
        {
            HandleTeleportHpRewind();
        }
    }

    private void HandleShardMulticast()
    {
        if (currentCharges <= 0)
            return;
        HandleShardNormal();
        currentShard.MoveToClosestTarget(moveSpeed);
        currentCharges--;
        if (isRecharging == false)
        {
            StartCoroutine(ShardRechargeCo());
        }
    }

    private void HandleTeleportHpRewind()
    {
        if (currentShard == null)
        {
            CreateShard();
            saveHealthPercent = health.GetPercentHealth();
        }
        else
        {
            SwapPlayerAndShard();
            SetSkillOnCooldown();
            health.SetPercentHealth(saveHealthPercent);
        }
    }

    private void HandleShardTeleport()
    {
        if (currentShard == null)
        {
            CreateShard();
        }
        else
        {
            SwapPlayerAndShard();
            SetSkillOnCooldown();
        }
    }

    private void SwapPlayerAndShard()
    {
        Vector3 playerPos = player.transform.position;
        Vector3 shardPos = currentShard.transform.position;

        player.TeleportPlayer(shardPos);
        currentShard.transform.position = playerPos;
        currentShard.Explosion();
    }

    private IEnumerator ShardRechargeCo()
    {
        isRecharging = true;
        while (currentCharges < maxCharges)
        {
            yield return new WaitForSeconds(cooldown);
            currentCharges++;
        }
        isRecharging = false;
    }

    private void HandleShardMove()
    {
        HandleShardNormal();
        currentShard.MoveToClosestTarget(moveSpeed);
    }

    private void HandleShardNormal()
    {
        SetSkillOnCooldown();
        CreateShard();
    }

    public void CreateShard()
    {
        float detonateTime = GetDetonateTime();

        currentShard = Instantiate(shardPrefab, transform.position, transform.rotation).GetComponent<SkillObject_Shard>();
        currentShard.SetupShard(this);

        if (Unlocked(SkillUpgradeType.Shard_Teleport) || Unlocked(SkillUpgradeType.Shard_TeleportHpRewind))
        {
            currentShard.OnExplosion += ForceCooldown;
        }
    }

    public void CreateRawShard(Transform target = null, bool shardsCanMove = false)
    {
        bool canMove = false;
        if (shardsCanMove)
        {
            canMove = true;
        }
        else
        {
            canMove = Unlocked(SkillUpgradeType.Shard_MoveToEnemy) || Unlocked(SkillUpgradeType.Shard_MultiCast);
        }
        var shard = Instantiate(shardPrefab, transform.position, transform.rotation).GetComponent<SkillObject_Shard>();
        shard.SetupShard(this, detonateTime, canMove, moveSpeed);
    }

    public float GetDetonateTime()
    {
        if (Unlocked(SkillUpgradeType.Shard_Teleport) || Unlocked(SkillUpgradeType.Shard_TeleportHpRewind))
        {
            return shardExistDuration;
        }
        return detonateTime;
    }

    private void ForceCooldown()
    {
        SetSkillOnCooldown();
        currentShard.OnExplosion -= ForceCooldown;
    }
}