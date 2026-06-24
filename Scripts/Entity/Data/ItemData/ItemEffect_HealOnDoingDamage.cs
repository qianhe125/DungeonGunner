using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item Effect/Heal dn doing damage", fileName = "Item Effect - Heal dn doing damage")]
public class ItemEffect_HealOnDoingDamage : ItemEffectDataSO
{
    [Title("伤害的百分比")]
    [SerializeField] private float percentHealedOnAttack = .2f;

    public override void Subscribe(Player player)
    {
        base.Subscribe(player);
        player.playerCombat.OnDoingPhysicalDamage += HealOnDongDamage;
    }

    public override void Unsubscribe()
    {
        player.playerCombat.OnDoingPhysicalDamage -= HealOnDongDamage; ;
    }

    private void HealOnDongDamage(float damage)
    {
        player.health.IncreaseHealth(damage * percentHealedOnAttack);
    }
}