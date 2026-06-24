using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TreeNode : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    public Skill_DataSO skillData;
    [SerializeField, Required] private Image skillIcon;
    [SerializeField] private string skillName;
    [SerializeField] private string lockedColorHex = "#8BDAFF";
    [ReadOnly, ShowInInspector] private bool isLocked = false;//是否被锁住,选择其他分支被锁住
    [ReadOnly, ShowInInspector] private bool isUnLocked = false;//是否被解锁,已经解锁不允许再次解锁
    public UI_TreeNode[] neededNodes;
    public UI_TreeNode[] conflictNodes;
    public int skillPoint;

    private Color lastColor;
    private RectTransform rect;
    private UI ui;
    private UI_SkillTree skillTree;
    private UI_NodeConnectHandler nodeConnectHandler;

    public bool IsLock => isLocked;
    public bool IsUnlock => isUnLocked;

    public bool SkillData => skillData;

    private void Awake()
    {
        UpdateColor(GetColorByHex(lockedColorHex));
        lastColor = GetColorByHex(lockedColorHex);
        ui = GetComponentInParent<UI>();
        skillTree = GetComponentInParent<UI_SkillTree>();
        rect = GetComponentInChildren<RectTransform>();
        nodeConnectHandler = GetComponent<UI_NodeConnectHandler>();
    }

    private void Start()
    {
        if (skillData.unlockByDefault)
        {
            Debug.Log(skillData.displayName + "已被解锁");

            UnLocked();
        }
    }

    private void OnValidate()
    {
        if (skillData == null)
        {
            return;
        }
        skillName = skillData.displayName;
        skillIcon.sprite = skillData.icon;
        skillPoint = skillData.cost;
        gameObject.name = "UI_TreeNode - " + skillName;
    }

    public void UpdateColor(Color color)
    {
        if (skillIcon == null) return;
        skillIcon.color = color;
    }

    public void Refund()
    {
        if (isLocked)
        {
            isLocked = false;
            return;
        }
        if (isUnLocked == false && isLocked == false)
        {
            return;
        }
        isUnLocked = false;
        isLocked = false;
        UpdateColor(GetColorByHex(lockedColorHex));
        skillTree.AddSkillPoint(skillPoint);
        nodeConnectHandler.UnlockedConnectionImage(false);
    }

    public void UnLocked()
    {
        isUnLocked = true;
        UpdateColor(Color.white);
        skillTree.ReduceSkillPoint(skillPoint);
        LockedConflictNode();
        ui.skillTooltip.ShowToolTip(true, rect, this);
        nodeConnectHandler.UnlockedConnectionImage(true);
        //通过类型找到技能
        //在技能中设置等级
        skillTree.skillManager.GetSkillByType(skillData.skillType).SetSkillUpgradeType(skillData.upgradeData);
    }

    public void UnlockAllChildNode()
    {
        foreach (var detail in nodeConnectHandler.Details)
        {
            if (detail.childNode == null)
                return;
            var childTreeNode = detail.childNode.GetComponent<UI_TreeNode>();
            childTreeNode.LockThisNode();
            childTreeNode.UnlockAllChildNode();
        }
    }

    private void LockedConflictNode()
    {
        foreach (var node in conflictNodes)
        {
            node.LockThisNode();
        }
    }

    public void LockThisNode()
    {
        isLocked = true;
        UnlockAllChildNode();
    }

    public bool CanBeUnLocked()
    {
        if (isLocked || isUnLocked)
            return false;

        if (skillTree.EnoughSkillPoints(skillData.cost) == false)
        {
            return false;
        }
        foreach (var node in neededNodes)
        {
            if (node.isUnLocked == false)
            {
                Debug.Log("需要前置解锁");
                return false;//需要前置解锁
            }
        }
        foreach (var node in conflictNodes)
        {
            if (node.isUnLocked == true)
            {
                Debug.Log("旁边分支已解锁");
                return false;//旁边分支已解锁
            }
        }
        return true;
    }

    private void ToggleNodeHighlight(bool highlight)
    {
        Color highlightColor = Color.white * .9f;
        highlightColor.a = 1f;
        Color colorToApply = highlight ? highlightColor : lastColor;
        UpdateColor(colorToApply);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.skillTooltip.ShowToolTip(true, rect, this);
        if (isUnLocked || IsLock)
        {
            return;
        }
        ToggleNodeHighlight(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillTooltip.ShowTooltip(false, rect);
        if (isUnLocked || IsLock)
        {
            return;
        }
        ToggleNodeHighlight(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (CanBeUnLocked())
        {
            UnLocked();
        }
        else if (isLocked)
        {
            ui.skillTooltip.TextBlinkEffect(0.15f, 3);
        }
    }

    public Color GetColorByHex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out var color);
        return color;
    }
}