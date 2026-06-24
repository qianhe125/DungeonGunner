using Sirenix.OdinInspector;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    public UI_SkillTooltip skillTooltip;
    public UI_ItemTooltip itemTooltip;
    public UI_StatTooltip statTooltip;
    public UI_SkillTree skillTree;
    public UI_Inventory inventory;
    public UI_Storage storageUI;
    public UI_Craft craftTable;
    public Inventory_Player inventoryPlayer;
    public Inventory_Storage inventoryStorage;
    [ShowInInspector] private bool skillTreeEnabled;
    [ShowInInspector] private bool inventoryEnabled;

    private void Awake()
    {
        skillTooltip = GetComponentInChildren<UI_SkillTooltip>();
        itemTooltip = GetComponentInChildren<UI_ItemTooltip>();
        statTooltip = GetComponentInChildren<UI_StatTooltip>();
        skillTree = GetComponentInChildren<UI_SkillTree>(true);//即使已失活的也包括
        inventory = GetComponentInChildren<UI_Inventory>(true);
        storageUI = GetComponentInChildren<UI_Storage>(true);
        craftTable = GetComponentInChildren<UI_Craft>(true);
        inventoryPlayer = FindFirstObjectByType<Inventory_Player>();
        inventoryStorage = FindFirstObjectByType<Inventory_Storage>();
        skillTreeEnabled = inventory.gameObject.activeSelf;
        inventoryEnabled = skillTree.gameObject.activeSelf;
    }

    public void SwitchCraft()
    {
        storageUI.gameObject.SetActive(false);
        craftTable.gameObject.SetActive(true);
        craftTable.SetupCraftUI(inventoryStorage);
        inventoryPlayer.TriggerUpdateUI();
    }

    public void SwitchStorage()
    {
        storageUI.gameObject.SetActive(true);
        craftTable.gameObject.SetActive(false);
        storageUI.SetupStorage(inventoryStorage);
        inventoryPlayer.TriggerUpdateUI();
    }

    public void SwitchOffAllTooltip()
    {
        itemTooltip.ShowTooltip(false, null);
        skillTooltip.ShowTooltip(false, null);
        statTooltip.ShowTooltip(false, null);
    }

    public void ToggleSkillTreeUI()
    {
        skillTreeEnabled = !skillTreeEnabled;
        skillTree.gameObject.SetActive(skillTreeEnabled);
        skillTooltip.ShowTooltip(false, null);
    }

    public void ToggleInventoryPanelUI()
    {
        inventoryEnabled = !inventoryEnabled;
        inventory.gameObject.SetActive(inventoryEnabled);
        itemTooltip.ShowTooltip(false, null);
    }
}