using System;
using UnityEngine;

public class UI_Storage : MonoBehaviour
{
    private Inventory_Player inventoryPlayer;
    private Inventory_Storage inventoryStorage;

    [SerializeField] private UI_ItemSlotParent inventoryParent;
    [SerializeField] private UI_ItemSlotParent storageParent;
    [SerializeField] private UI_ItemSlotParent materialStashParent;

    public void SetupStorage(Inventory_Storage storage)
    {
        this.inventoryPlayer = storage.playerInventory;
        this.inventoryStorage = storage;
        storage.SetInventory(inventoryPlayer);
        storage.OnInventoryChange += UpdateUI;
        UpdateUI();
        UI_StorageSlot[] storageSlots = GetComponentsInChildren<UI_StorageSlot>();
        foreach (UI_StorageSlot slot in storageSlots)
        {
            slot.SetStorage(storage);
        }
    }

    public void OpenUI()
    {
        gameObject.SetActive(true);
    }

    private void UpdateUI()
    {
        inventoryParent.UpdateSlots(inventoryPlayer.itemList);
        storageParent.UpdateSlots(inventoryStorage.itemList);
        materialStashParent.UpdateSlots(inventoryStorage.materialStash);
    }
}