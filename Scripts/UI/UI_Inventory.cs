using NUnit.Framework;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class UI_Inventory : MonoBehaviour
{
    [SerializeField] private bool containInventory = true;
    [SerializeField, ShowIf("@containInventory")] private UI_ItemSlotParent inventorySlotsParent;
    [SerializeField] private bool containEquipInventory = true;
    [SerializeField, ShowIf("@containEquipInventory")] private Transform uiEquipSlotParent;
    private UI_EquipSlot[] uiEquipSlots;
    private Inventory_Player inventory;

    private void Awake()
    {
        if (containEquipInventory)
        {
            uiEquipSlots = uiEquipSlotParent.GetComponentsInChildren<UI_EquipSlot>();
        }
        inventory = FindFirstObjectByType<Inventory_Player>();
        inventory.OnInventoryChange += UpdateInventoryUI;//在每次发生物品数量改变时执行
        UpdateInventoryUI();
    }

    private void UpdateInventoryUI()
    {
        if (containInventory)
        {
            inventorySlotsParent.UpdateSlots(inventory.itemList);
        }
        if (containEquipInventory)
        {
            UpdateEquipmentSlots();
        }
    }

    private void UpdateEquipmentSlots()
    {
        List<Inventory_EquipmentSlot> equipmentSlotLIst = inventory.equipmentList;
        for (int i = 0; i < equipmentSlotLIst.Count; i++)
        {
            var playerEquipSlot = equipmentSlotLIst[i];
            if (playerEquipSlot.HasItem())
            {
                uiEquipSlots[i].UpdateSlot(playerEquipSlot.equipmentItem);
            }
            else
            {
                uiEquipSlots[i].UpdateSlot(null);
            }
        }
    }
}