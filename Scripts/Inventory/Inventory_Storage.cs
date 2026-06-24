using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_Storage : Inventory_Base
{
    public Inventory_Player playerInventory { get; private set; }
    public List<Inventory_Item> materialStash { get; private set; } = new List<Inventory_Item>();

    protected override void Awake()
    {
        playerInventory = FindFirstObjectByType<Inventory_Player>();
    }

    //是否有充足的材料消耗
    public bool HasEnoughMaterials(Inventory_Item itemToCraft)
    {
        foreach (var requiredMaterial in itemToCraft.itemData.craftRecipe)
        {
            if (GetAvailableAmountOf(requiredMaterial.itemData) < requiredMaterial.stackSize)
                return false;
        }
        return true;
    }

    //进行材料的消耗
    public void ConsumedMaterial(Inventory_Item itemToCraft)
    {
        foreach (var requiredItem in itemToCraft.itemData.craftRecipe)
        {
            int amountToConsume = requiredItem.stackSize;
            int count = requiredItem.stackSize;
            amountToConsume -= ConsumedMaterialsAmount(playerInventory.itemList, requiredItem);
            if (amountToConsume == 0)
            {
                continue;
            }
            if (requiredItem.itemData.itemType == ItemType.Material)
            {
                amountToConsume -= ConsumedMaterialsAmount(materialStash, requiredItem);
            }
            else
            {
                amountToConsume -= ConsumedMaterialsAmount(itemList, requiredItem);
            }
            TriggerUpdateUI();
            if (amountToConsume != 0)
            {
                Debug.Log("出现问题");
            }
        }
    }

    private int ConsumedMaterialsAmount(List<Inventory_Item> itemList, Inventory_Item needItem)
    {
        int amountNeed = needItem.stackSize;
        int consumedAmount = 0;

        foreach (var item in itemList)
        {
            if (amountNeed == 0)
                break;
            if (item.itemData != needItem.itemData)
                continue;
            int removeAmount = Mathf.Min(amountNeed, item.stackSize);
            consumedAmount += removeAmount;
            amountNeed -= removeAmount;
            item.RemoveStack(removeAmount);
            if (item.stackSize <= 0)
                itemList.Remove(item);
        }
        return consumedAmount;
    }

    public int GetAvailableAmountOf(ItemDataSO requiredItem)
    {
        int amount = 0;
        foreach (var item in materialStash)
        {
            if (item.itemData == requiredItem)
            {
                amount += item.stackSize;
            }
        }
        foreach (var item in itemList)
        {
            if (item.itemData == requiredItem)
            {
                amount += item.stackSize;
            }
        }
        foreach (var item in playerInventory.itemList)
        {
            if (item.itemData == requiredItem)
            {
                amount += item.stackSize;
            }
        }
        return amount;
    }

    public void AddMaterialToStash(Inventory_Item itemToAdd)
    {
        var stackableItem = FindFirstUnfilledItemInStash(itemToAdd);
        if (stackableItem != null)
        {
            stackableItem.AddStack();
        }
        else
        {
            materialStash.Add(itemToAdd);
        }
    }

    public Inventory_Item FindFirstUnfilledItemInStash(Inventory_Item itemToAdd)
    {
        return materialStash.Find(item => item.itemData == itemToAdd.itemData && item.CanAddStack());
    }

    public void SetInventory(Inventory_Player inventory)
    {
        this.playerInventory = inventory;
    }

    public void FromPlayerToStorage(Inventory_Item item, bool transferFullStack)
    {
        int transferAmount = transferFullStack ? item.stackSize : 1;

        for (int i = 0; i < transferAmount; i++)
        {
            if (CanAddToStack(item))
            {
                var itemToAdd = new Inventory_Item(item.itemData);
                playerInventory.RemoveOneItem(item);
                AddOneItem(itemToAdd);
            }
        }
        TriggerUpdateUI();
    }

    public void FromStorageToPlayer(Inventory_Item item, bool transferFullStack)
    {
        int transferAmount = transferFullStack ? item.stackSize : 1;
        for (int i = 0; i < transferAmount; i++)
        {
            if (playerInventory.CanAddToStack(item))
            {
                var itemToRemove = new Inventory_Item(item.itemData);
                RemoveOneItem(item);
                playerInventory.AddOneItem(itemToRemove);
            }
        }
        TriggerUpdateUI();
    }
}