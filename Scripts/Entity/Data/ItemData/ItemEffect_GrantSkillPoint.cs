using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item Effect/GrantSkillPoint", fileName = "Item Effect - GrantSkillPoint - ")]
public class ItemEffect_GrantSkillPoint : ItemEffectDataSO
{
    [SerializeField] private int pointsToAdd;
    private UI_SkillTree skillTree;

    public override void ExecuteEffect()
    {
        skillTree ??= Player.Instance.ui.skillTree;
        skillTree.AddSkillPoint(pointsToAdd);
    }
}