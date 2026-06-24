using System;
using System.Text;
using UnityEngine;

[Serializable]
public class Inventory_Item
{
    public ItemDataSO itemData;
    private string itemID;
    public int stackSize = 1;
    public ItemEffectDataSO itemEffect;

    public ItemModifier[] modifiers { get; private set; }

    public void InitSize() => stackSize = 1;

    public Inventory_Item(ItemDataSO itemData)
    {
        this.itemData = itemData;
        itemEffect = itemData.itemEffect;
        itemID = itemData.name + " - " + Guid.NewGuid();
        modifiers = EquipmentData()?.modifiers;
    }

    public string GetItemID() => itemID;

    //为玩家添加物品效果
    public void AddItemEffect(Player player) => itemEffect?.Subscribe(player);

    //为玩家移除物品效果
    public void RemoveItemEffect() => itemEffect?.Unsubscribe();

    public void AddModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            Stats statToModify = playerStats.GetStatsBtType(mod.statType);
            statToModify.AddModifier(mod.value, itemID);
        }
    }

    public void RemoveModifiers(Entity_Stats playerStats)
    {
        foreach (var mod in modifiers)
        {
            Stats statToModify = playerStats.GetStatsBtType(mod.statType);
            statToModify.RemoveModifier(itemID);
        }
    }

    private EquipmentDataSO EquipmentData()
    {
        //if(itemData is EquipmentDataSO)
        //{
        //    return itemData as EquipmentDataSO;
        //}
        if (itemData is EquipmentDataSO equipment)//如果判断通过,item会自动转化为后面的代号
        {
            return equipment;
        }
        return null;
    }

    public string GetItemInfo()
    {
        if (itemData.itemType == ItemType.Material)
        {
            return "用于制造";
        }
        if (itemData.itemType == ItemType.Consumable)
        {
            return itemData.itemEffect.effectDescription;
        }
        StringBuilder sb = new StringBuilder();
        foreach (var mod in modifiers)
        {
            string modType = UtilityHelper.GetStatNameByType(mod.statType);
            string modValue = UtilityHelper.IsPercentageStat(mod.statType) ? mod.value + "%" : mod.value.ToString();
            sb.AppendLine("+ " + modValue + " - " + modType);
        }
        if (itemEffect != null)
        {
            sb.AppendLine();
            sb.AppendLine("Unique effect");
            sb.AppendLine(itemEffect.effectDescription);
        }
        return sb.ToString();
    }

    public bool CanAddStack() => stackSize < itemData.maxSize;

    public void AddStack() => stackSize++;

    public void RemoveStack() => stackSize--;

    public void RemoveStack(int amount)
    {
        stackSize -= amount;
        if (stackSize <= 0)
        {
            Debug.Log("出现小于0的物品" + itemData.itemName);
        }
    }
}