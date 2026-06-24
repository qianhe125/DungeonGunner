using System.Text;
using TMPro;
using UnityEngine;

public class UI_ItemTooltip : UI_Tooltip
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemType;
    [SerializeField] private TextMeshProUGUI itemInfo;

    public void ShowTooltip(bool show, RectTransform targetRect, Inventory_Item itemToShow)
    {
        base.ShowTooltip(show, targetRect);
        if (itemToShow.itemData == null)
        {
            Debug.Log("物品信息为空");
            return;
        }
        itemName.text = itemToShow.itemData.itemName;
        itemType.text = itemToShow.itemData.itemType.ToString();
        itemInfo.text = itemToShow.GetItemInfo();
    }
}