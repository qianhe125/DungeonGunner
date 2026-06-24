using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftPreview : MonoBehaviour
{
    private Inventory_Item itemToCraft;
    private Inventory_Storage storage;
    private UI_CraftPreviewMaterialSlot[] craftPreviewSlots;
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemInfo;
    [SerializeField] private Button confirmBnt;

    public void SetupCraftPreview(Inventory_Storage storage)
    {
        this.storage = storage;
        craftPreviewSlots = GetComponentsInChildren<UI_CraftPreviewMaterialSlot>();
        foreach (var slot in craftPreviewSlots)
            slot.gameObject.SetActive(false);
        confirmBnt.onClick.AddListener(ConfirmToCraft);
        storage.OnInventoryChange += UpdateCraftMaterialSlots;
    }

    public void ConfirmToCraft()
    {
        if (itemToCraft == null)
        {
            Debug.Log("请点击一个物品");
            return;
        }
        if (storage.HasEnoughMaterials(itemToCraft) && storage.playerInventory.CanAddToStack(itemToCraft))
        {
            storage.ConsumedMaterial(itemToCraft);
            storage.playerInventory.AddOneItem(itemToCraft);
        }
        else
        {
            Debug.Log("材料不足或背包空间不足");
        }
    }

    public void UpdateCraftPreview(ItemDataSO itemData)
    {
        //左半边
        itemToCraft = new Inventory_Item(itemData);

        itemIcon.sprite = itemData.itemSprite;
        itemName.text = itemData.itemName;
        itemInfo.text = itemToCraft.GetItemInfo();
        UpdateCraftMaterialSlots();
    }

    private void UpdateCraftMaterialSlots()
    {
        //右半边
        foreach (var slot in craftPreviewSlots)
            slot.gameObject.SetActive(false);

        for (int i = 0; i < itemToCraft.itemData.craftRecipe.Count; i++)
        {
            Inventory_Item requiredItem = itemToCraft.itemData.craftRecipe[i];
            int avaliableAmount = storage.GetAvailableAmountOf(requiredItem.itemData);//已经存在的
            int requiredAmount = requiredItem.stackSize;//所需要的
            ItemDataSO recipeItemData = itemToCraft.itemData.craftRecipe[i].itemData;
            craftPreviewSlots[i].gameObject.SetActive(true);
            craftPreviewSlots[i].SetupMaterialSlot(recipeItemData, avaliableAmount, requiredAmount);
        }
    }
}