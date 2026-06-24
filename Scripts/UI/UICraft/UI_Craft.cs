using UnityEngine;

public class UI_Craft : MonoBehaviour
{
    [SerializeField] private UI_ItemSlotParent inventoryParent;
    [SerializeField] private UI_CraftPreview craftPreviewUI;
    private UI_CraftSlot[] craftSlots;
    private UI_CraftListButton[] craftListButtons;
    private Inventory_Player inventoryPlayer;

    public void SetupCraftUI(Inventory_Storage storage)
    {
        inventoryPlayer = storage.playerInventory;
        inventoryPlayer.OnInventoryChange += UpdateUI;
        UpdateUI();
        craftPreviewUI.SetupCraftPreview(storage);
        SetupCraftListButtons();
        craftListButtons[0].SetupFirstPanel();
    }

    private void SetupCraftListButtons()
    {
        craftSlots = GetComponentsInChildren<UI_CraftSlot>();
        craftListButtons = GetComponentsInChildren<UI_CraftListButton>();

        foreach (var slot in craftSlots)
        {
            slot.gameObject.SetActive(false);
        }
        foreach (var button in craftListButtons)
        {
            button.SetCraftSlots(craftSlots);
        }
    }

    private void UpdateUI() => inventoryParent.UpdateSlots(inventoryPlayer.itemList);
}