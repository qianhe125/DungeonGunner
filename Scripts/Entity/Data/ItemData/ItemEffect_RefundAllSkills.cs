using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item Effect/Refund all skills", fileName = "Item Effect - Refund all skills")]
public class ItemEffect_RefundAllSkills : ItemEffectDataSO
{
    private UI_SkillTree skillTree;

    public override void ExecuteEffect()
    {
        skillTree ??= FindFirstObjectByType<UI>().skillTree;
        if (skillTree == null)
        {
            Debug.Log("skillTree未找到");
            return;
        }

        skillTree.RefundAllSkills();
    }
}