using System;
using UnityEngine;

public class SkillObject_Shard : SkillObject_Base
{
    [SerializeField] private GameObject prefab;

    private Transform target;
    private float speed;
    private bool canDetected;

    public Action OnExplosion;

    private void Update()
    {
        if (canDetected && target == null)
        {
            target = GetClosestTarget();
        }

        if (target == null)
            return;
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
    }

    public void MoveToClosestTarget(float speed, Transform newTarget = null)
    {
        canDetected = true;
        target = newTarget == null ? GetClosestTarget() : newTarget;
        this.speed = speed;
    }

    public void SetupShard(Skill_Shard shardManager)
    {
        this.shardManager = shardManager;
        playerStats = shardManager.player.stats;
        damageScaleData = shardManager.damageScale;

        Invoke(nameof(Explosion), shardManager.GetDetonateTime());
    }

    public void SetupShard(Skill_Shard shardManager, float detonationTime, bool canMove, float shardSpeed, Transform target = null)
    {
        this.shardManager = shardManager;
        playerStats = shardManager.player.stats;
        damageScaleData = shardManager.damageScale;

        Invoke(nameof(Explosion), shardManager.GetDetonateTime());
        if (canMove)
        {
            MoveToClosestTarget(shardSpeed, target);
        }
    }

    public void Explosion()
    {
        DamageEnemiesInRadius(transform, checkRadius);
        var vfx = Instantiate(prefab, transform.position, Quaternion.identity);
        vfx.GetComponentInChildren<SpriteRenderer>().color = shardManager.player.vfx.GetElementColor(currentElement);
        Debug.Log(currentElement);
        OnExplosion?.Invoke();

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() == null)
        {
            return;
        }
        Explosion();
    }
}