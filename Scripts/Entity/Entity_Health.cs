using Sirenix.OdinInspector;
using System;
using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour, IDamagable
{
    [Title("角色当期的生命")]
    [SerializeField, ReadOnly] private float currentHP = 0f;

    [Title("角色的是否死亡"), ShowInInspector]
    public bool isDead { get; private set; } = false;

    protected bool canTakeDamage = true;

    [Title("恢复间隔")]
    [SerializeField] private float regenInterval = 1f;

    [Title("是否有间断恢复HP")]
    [SerializeField] private bool canRegenerateHealth = true;

    [Title("轻攻击击退的时间")]
    [SerializeField] private float knockbackDuration = .2f;

    [Title("轻攻击击退的力度")]
    [SerializeField] private Vector2 onDamageKnockBack = new Vector2(1.5f, 2.5f);

    [PropertyRange(0f, 1f), Title("重攻击的阈值")]
    [SerializeField] private float heavyKnockThreshold = .3f;

    [Title("重攻击击退的时间")]
    [SerializeField] private float heavyKnockDuration = .5f;

    [Title("重攻击击退的力度")]
    [SerializeField] private Vector2 onHeavyDamageKnockback = new Vector2(7f, 7f);

    private Entity_VFX entity_vfx;
    private Entity entity;
    private Slider healthBar;
    private Entity_Stats stats;
    public float lastDamageTaken { get; private set; }

    //收到伤害时的订阅
    public Action OnTakingDamage;

    public virtual void Start()
    {
        entity_vfx = GetComponent<Entity_VFX>();
        entity = GetComponent<Entity>();
        healthBar = GetComponentInChildren<Slider>();
        stats = GetComponent<Entity_Stats>();

        SetupHealthData();
    }

    private void SetupHealthData()
    {
        if (stats == null)
        {
            Debug.Log("未找到");
            return;
        }
        currentHP = stats.GetMaxHealth();
        UpdateHealthBar();
        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }

    private void RegenerateHealth()
    {
        if (canRegenerateHealth == false)
        {
            return;
        }
        float regenHealth = stats.ResourceGroup.healthRegen.GetValue();
        IncreaseHealth(regenHealth);
    }

    [Button("增加血量", buttonSize: 20, Style = ButtonStyle.FoldoutButton)]
    public void IncreaseHealth(float healHealth)
    {
        if (isDead)
            return;
        if (healHealth <= 0)
        {
            return;
        }
        float newHealth = currentHP + healHealth;
        float maxHealth = stats.GetMaxHealth();
        currentHP = Mathf.Min(newHealth, maxHealth);
        UpdateHealthBar();
    }

    public virtual bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        if (isDead)
        {
            Debug.Log("已死");
            return false;
        }
        if (AttackEvaded())
        {
            Debug.Log($"{gameObject.name} evaded this attack");
            return false;
        }
        //计算敌人护甲穿透
        Entity_Stats enemyStats = damageDealer.GetComponent<Entity_Stats>();
        float armorReduction = enemyStats != null ? enemyStats.GetArmorReduction() : 0;
        //计算自己的减伤
        float mitigation = stats != null ? stats.GetArmorMitigation(armorReduction) : 0f;
        // Debug.Log($"{gameObject.name}......当前减伤率{stats.GetArmorMitigation(armorReduction)}");
        float finalDamage = damage * (1 - mitigation);

        float resistance = stats != null ? stats.GetElementalResistance(element) : 0f;
        //Debug.Log($"{gameObject.name}......{element}元素抵抗{stats.GetElementalResistance(element)}");
        float elementalFinalDamage = elementalDamage * (1 - resistance);
        //Debug.Log($"{gameObject.name}受到的物理伤害:{finalDamage}------受到的元素伤害:{elementalFinalDamage}");
        ReduceHP(finalDamage + elementalFinalDamage);
        if (stats != null)
        {
            entity.ReceiveKnockBack(CalculateKnockBack(finalDamage, damageDealer), CalculateDuration(finalDamage));
        }
        OnTakingDamage?.Invoke();

        lastDamageTaken = finalDamage + elementalFinalDamage;
        return true;
    }

    public void SetCanTakeDamage(bool canTakeDamage) => this.canTakeDamage = canTakeDamage;

    public bool AttackEvaded()
    {
        if (stats == null) return false;
        //Debug.Log($"{gameObject.name}......当前闪避率{stats.GetEvasion()}");
        return UnityEngine.Random.Range(0, 100) / 100f < stats.GetEvasion();
    }

    [Button("减少血量", buttonSize: 20, Style = ButtonStyle.FoldoutButton)]
    public void ReduceHP(float damage)
    {
        entity_vfx?.PlayOnDamageVfx();
        currentHP -= damage;
        UpdateHealthBar();
        if (currentHP <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        isDead = true;
        entity.EntityDeath();
    }

    public float GetPercentHealth()
    {
        return currentHP / stats.GetMaxHealth();
    }

    public void SetPercentHealth(float percent)
    {
        currentHP = stats.GetMaxHealth() * Mathf.Clamp01(percent);
        UpdateHealthBar();
    }

    public void UpdateHealthBar()
    {
        if (healthBar == null || stats == null)
            return;
        healthBar.value = currentHP / stats.GetMaxHealth();
    }

    private Vector2 CalculateKnockBack(float damage, Transform damageDealer)
    {
        Vector2 knockback = IsHeavyDamage(damage) ? onHeavyDamageKnockback : onDamageKnockBack;
        return knockback * (damageDealer.position.x > transform.position.x ? -1 : 1);
    }

    private float CalculateDuration(float damage)
    {
        return IsHeavyDamage(damage) ? knockbackDuration : heavyKnockDuration;
    }

    private bool IsHeavyDamage(float damage)
    {
        if (stats == null)
            return false;
        return damage / stats.GetMaxHealth() > heavyKnockThreshold;
    }
}