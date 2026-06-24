using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Material item", fileName = "Material Data - ")]
public class ItemDataSO : ScriptableObject
{
    public string itemName;
    public Sprite itemSprite;
    public ItemType itemType;
    public int maxSize = 1;

    public ItemEffectDataSO itemEffect;

    public List<Inventory_Item> craftRecipe = new List<Inventory_Item>();
}