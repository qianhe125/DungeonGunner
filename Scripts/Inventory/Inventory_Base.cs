using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_Base : MonoBehaviour
{
    public int maxInventorySize = 10;

    public List<Inventory_Item> itemList = new();

    public Action OnInventoryChange;

    protected virtual void Awake()
    {
    }

    public void TryUseItem(Inventory_Item itemToUse)
    {
        Inventory_Item consumable = FindItem(itemToUse);

        if (consumable == null)
        {
            return;
        }
        consumable.itemEffect.ExecuteEffect();
        RemoveOneItem(itemToUse);

        OnInventoryChange?.Invoke();
    }

    private bool CanAddItem() => itemList.Count < maxInventorySize;

    public bool CanAddToStack(Inventory_Item inventoryItem)
    {
        if (CanAddItem())
        {
            return true;
        }
        var itemData = inventoryItem.itemData;
        if (FindFirstUnfilledItem(itemData) == null)
        {
            return false;
        }
        return true;
    }

    //按照类型丢弃物品
    //public void RemoveItemByItemData(ItemDataSO itemData)
    //{
    //    var itemInventory = FindFirstUnfilledItem(itemData);
    //    if (itemInventory == null)
    //    {
    //        itemInventory = FindFirstFilledItem(itemData);
    //        if (itemInventory == null)
    //            return;
    //        itemInventory.RemoveStack();
    //        if (itemInventory.stackSize == 0)
    //        {
    //            itemList.Remove(itemInventory);
    //        }
    //    }
    //    else
    //    {
    //        itemList.Remove(FindFirstFilledItem(itemData));
    //    }
    //    OnInventoryChange?.Invoke();
    //}

    public void RemoveOneItem(Inventory_Item inventoryItem)
    {
        var itemInventory = FindItem(inventoryItem);
        if (itemInventory == null)
        {
            Debug.Log("找到的物品为空");
            return;
        }
        itemInventory.RemoveStack();
        if (itemInventory.stackSize <= 0)
        {
            Debug.Log("物品已从背包中取出或消耗 - " + itemInventory.stackSize);
            itemList.Remove(itemInventory);
        }
        OnInventoryChange?.Invoke();
    }

    public void AddOneItem(Inventory_Item item)
    {
        var itemInventory = FindFirstUnfilledItem(item.itemData);
        if (itemInventory != null)
        {
            itemInventory.AddStack();
        }
        else
        {
            itemList.Add(item);
            item.InitSize();
        }
        OnInventoryChange?.Invoke();
    }

    public void TriggerUpdateUI() => OnInventoryChange?.Invoke();

    protected Inventory_Item FindFirstUnfilledItem(ItemDataSO itemData)
    {
        return itemList.Find(item => item.itemData == itemData && item.CanAddStack());
    }

    protected Inventory_Item FindFirstFilledItem(ItemDataSO itemData)
    {
        return itemList.Find(item => item.itemData == itemData && !item.CanAddStack());
    }

    protected Inventory_Item FindItem(Inventory_Item inventoryItem)
    {
        return itemList.Find(item => item.itemData == inventoryItem.itemData && item.GetItemID() == inventoryItem.GetItemID());
    }
}