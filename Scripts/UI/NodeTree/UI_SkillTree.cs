using UnityEngine;

public class UI_SkillTree : MonoBehaviour
{
    public int skillPoints;
    [SerializeField] private UI_NodeConnectHandler[] parentNodes;
    public Player_SkillManager skillManager {  get; private set; }

    private void Awake()
    {
        skillManager = FindAnyObjectByType<Player_SkillManager>();
    }

    private void Start()
    {
        UpdateAllConnections();
    }
    public bool EnoughSkillPoints(int cost)=>skillPoints>=cost;
    public void ReduceSkillPoint(int cost)=>skillPoints-=cost;

    public void AddSkillPoint(int point)=>skillPoints+=point;

    [ContextMenu("重置技能树")]
    public void RefundAllSkills()
    {
        UI_TreeNode[] treeNodes = GetComponentsInChildren<UI_TreeNode>();
        foreach (UI_TreeNode node in treeNodes)
        {
            node.Refund();
        }
    }
    [ContextMenu("更新子节点")]
    public void UpdateAllConnections()
    {
        foreach(var node in parentNodes)
        {
            node.UpdateAllConnections();
        }
    }
}
