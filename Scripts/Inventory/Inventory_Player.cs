using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_Player : Inventory_Base
{
    private Entity_Stats playerStats;
    private Player player => Player.Instance;
    public List<Inventory_EquipmentSlot> equipmentList = new();
    public Inventory_Storage inventoryStorage;

    protected override void Awake()
    {
        base.Awake();
        playerStats = GetComponent<Entity_Stats>();
        inventoryStorage = FindFirstObjectByType<Inventory_Storage>();
    }

    public void TryEquipItem(Inventory_Item item)
    {
        var inventoryItem = FindItem(item);
        var matchingSlots = equipmentList.FindAll(slot => slot.slotType == item.itemData.itemType);
        if (matchingSlots.Count <= 0)
        {
            Debug.LogError(item.itemData.itemType + " - 在装备栏中不存在");
        }
        foreach (var slot in matchingSlots)
        {
            if (slot.HasItem() == false)
            {
                EquipItem(inventoryItem, slot);
                return;
            }
            else
            {
                Debug.Log("换上另一件装备");
            }
        }
        if (matchingSlots.Count == 0)
        {
            Debug.Log("未找到该装备");
            return;
        }
        //让饰品栏的第一位与物品进行交换,matchingSlots默认存在一位
        var slotToReplace = matchingSlots[0];//一定存在
        var itemToUnequip = slotToReplace.equipmentItem;
        UnequipItem(itemToUnequip, true);
        EquipItem(inventoryItem, slotToReplace);
    }

    private void EquipItem(Inventory_Item itemToEquip, Inventory_EquipmentSlot slot)
    {
        slot.equipmentItem = itemToEquip;
        slot.equipmentItem.AddModifiers(playerStats);
        itemToEquip.AddItemEffect(player);
        player.health.UpdateHealthBar();
        RemoveOneItem(itemToEquip);
    }

    public void UnequipItem(Inventory_Item itemToUnequip, bool replaceEquip = false)
    {
        if (CanAddToStack(itemToUnequip) == false && replaceEquip == false)//如果存在交换就特例可以进入背包
        {
            Debug.Log("背包没有空间");
            return;
        }
        foreach (var slot in equipmentList)
        {
            if (slot.equipmentItem == itemToUnequip)
            {
                itemToUnequip.RemoveModifiers(playerStats);
                slot.equipmentItem = null;
                break;
            }
        }
        itemToUnequip.RemoveItemEffect();
        player.health.UpdateHealthBar();
        AddOneItem(itemToUnequip);
    }
}