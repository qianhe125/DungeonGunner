using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item Effect/IceBlastOnTakingDamage", fileName = "Item Effect - IceBlastOnTakingDamage")]
public class ItemEffect_IceBlastOnTakingDamage : ItemEffectDataSO
{
    [SerializeField] private ElementalEffectData effectData;
    [SerializeField] private float iceDamage;
    [SerializeField] private LayerMask whatIsEnemy;
    [SerializeField] private float healthPercentTrigger = .25f;
    [SerializeField] private float cooldown;
    private float lastTimeUsed = -999;
    [SerializeField] private GameObject iceBlastVfx;
    [SerializeField] private GameObject onHitVfx;

    public override void ExecuteEffect()
    {
        bool noCooldown = Time.time >= lastTimeUsed + cooldown;
        bool reachedThreshold = player.health.GetPercentHealth() <= healthPercentTrigger;//是否达到限制条件
        if (noCooldown && reachedThreshold)//达到条件再释放
        {
            player.vfx.CreateEffectOf(iceBlastVfx, player.transform);
            lastTimeUsed = Time.time;
            DamageEnemiesWithIce();
        }
    }

    private void DamageEnemiesWithIce()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(player.transform.position, 1.5f, whatIsEnemy);
        foreach (var target in enemies)
        {
            IDamagable damagable = target.GetComponent<IDamagable>();

            if (damagable == null)
                continue;
            bool isHit = damagable.TakeDamage(0, iceDamage, ElementType.Ice, player.transform);

            target.GetComponent<Entity_StatusHandler>()?.ApplyStatusElement(ElementType.Ice, effectData);

            if (isHit)
            {
                player.vfx.CreateEffectOf(onHitVfx, target.transform);
            }
        }
    }

    public override void Subscribe(Player player)
    {
        base.Subscribe(player);
        lastTimeUsed = -999f;
        player.health.OnTakingDamage += ExecuteEffect;
        Debug.Log("已添加");
    }

    public override void Unsubscribe()
    {
        base.Unsubscribe();
        Debug.Log("已移除");
        player.health.OnTakingDamage -= ExecuteEffect;
    }
}