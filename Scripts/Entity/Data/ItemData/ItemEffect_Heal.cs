using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item Effect/Heal", fileName = "Item Effect - Heal")]
public class ItemEffect_Heal : ItemEffectDataSO
{
    [SerializeField, PropertyRange(0, 1)] private float healPercent;

    public override void ExecuteEffect()
    {
        float healAmount = Player.Instance.stats.GetMaxHealth() * healPercent;
        Player.Instance.health.IncreaseHealth(healAmount);
    }
}