using DG.Tweening;
using Sirenix.OdinInspector;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class UI_SkillTooltip : UI_Tooltip
{
    [SerializeField, Required] private TextMeshProUGUI skillName;
    [SerializeField, Required] private TextMeshProUGUI skillDescription;
    [SerializeField, Required] private TextMeshProUGUI skillCoolDown;
    [SerializeField, Required] private TextMeshProUGUI skillRequirements;

    [Space]
    [SerializeField] private string metConditionHex;

    [SerializeField] private string notMetConditionHex;
    [SerializeField] private string importantInfoHex;
    [SerializeField] private string isUnlockedHex;
    [SerializeField] private string lockedText = "你选择了另一条分支,该技能已锁住";
    [SerializeField] private string unLockedText = "已解锁";
    [SerializeField] private Color exampleColor;

    private UI_SkillTree skillTree;
    private UI ui;
    private Sequence blinkSequence;

    //private Coroutine textEffectCo;
    protected override void Start()
    {
        base.Start();
        ui = GetComponentInParent<UI>();
        skillTree = ui.skillTree;
    }

    public override void ShowTooltip(bool show, RectTransform targetRect)
    {
        base.ShowTooltip(show, targetRect);
    }

    public void ShowToolTip(bool show, RectTransform targetRect, UI_TreeNode node)
    {
        base.ShowTooltip(show, targetRect);
        if (show == false) return;
        if (node == null)
        {
            Debug.Log("这里为空");
            return;
        }
        skillDescription.text = node.skillData.description;
        skillCoolDown.text = "冷却时间:" + node.skillData.upgradeData.cooldown + "s";
        skillName.text = node.skillData.displayName;
        if (node.IsUnlock == true)
        {
            string skillUnlockedText = $"<size=300%><color={isUnlockedHex}> {unLockedText}</color></size>";
            skillRequirements.text = skillUnlockedText;
            return;
        }
        string skillLockedText = $"<size=150%><color={importantInfoHex}> {lockedText}</color></size>";
        skillRequirements.text = node.IsLock ? skillLockedText : GetRequirements(node.skillPoint, node.neededNodes, node.conflictNodes);
    }

    public string GetRequirements(int skillNode, UI_TreeNode[] neededNodes, UI_TreeNode[] conflictNode)
    {
        StringBuilder sb = new StringBuilder();
        string costColor = skillTree.EnoughSkillPoints(skillNode) ? metConditionHex : notMetConditionHex;
        sb.AppendLine(GetColorText("需求 :", costColor));
        string costText = $" - 花费{skillNode}个技能点";
        sb.AppendLine(GetColorText(costText, costColor));

        foreach (var node in neededNodes)
        {
            string nodeColor = node.IsUnlock ? metConditionHex : notMetConditionHex;
            string nodeText = $" - {node.skillData.displayName}";
            sb.AppendLine(GetColorText(nodeText, nodeColor));
        }

        if (conflictNode.Length == 0)
        {
            return sb.ToString();
        }

        sb.AppendLine(GetColorText("锁定 :", importantInfoHex));

        foreach (var node in conflictNode)
        {
            string nodeText = $" - {node.skillData.displayName}";
            sb.AppendLine(GetColorText(nodeText, importantInfoHex));
        }
        return sb.ToString();
    }

    #region 文字闪烁效果

    //public void TextBlinkEffect()
    //{
    //    if (textEffectCo != null)
    //    {
    //        StopCoroutine(textEffectCo);
    //    }
    //    textEffectCo = StartCoroutine(TextBlinkEffectCo(skillRequirements, 0.15f, 3));
    //}
    //private IEnumerator TextBlinkEffectCo(TextMeshProUGUI text, float blinkInterval, int blinkCount)
    //{
    //    for (int i = 0; i < blinkCount; i++)
    //    {
    //        text.text = GetColorText(notMetConditionHex, lockedText);
    //        yield return new WaitForSeconds(blinkInterval);
    //        text.text = GetColorText(importantInfoHex, lockedText);
    //        yield return new WaitForSeconds(blinkInterval);
    //    }
    //}

    #endregion 文字闪烁效果

    public void TextBlinkEffect(float blinkInterval, int blinkCount)
    {
        if (blinkSequence != null && blinkSequence.IsPlaying())
        {
            blinkSequence.Kill();
        }
        blinkSequence = DOTween.Sequence();
        //修改颜色锁定
        string skillLockedText = $"<size=150%> {lockedText}</size>";
        skillRequirements.text = skillLockedText;
        //颜色转化
        ColorUtility.TryParseHtmlString(notMetConditionHex, out var color1);
        blinkSequence.Append(skillRequirements.DOColor(color1, blinkInterval));
        ColorUtility.TryParseHtmlString(importantInfoHex, out var color2);
        blinkSequence.Append(skillRequirements.DOColor(color2, blinkInterval));
        //循环次数
        blinkSequence.SetLoops(blinkCount, LoopType.Restart);
        blinkSequence.Play();
    }
}