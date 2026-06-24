using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [ShowInInspector] public Inventory_Item itemInSlot { get; private set; }
    [SerializeField] protected Image itemIcon;
    [SerializeField] protected TextMeshProUGUI itemStackSize;
    protected UI ui;
    protected RectTransform rect;

    protected Inventory_Player inventory;
    public bool allowToClicked = true;

    protected virtual void Awake()
    {
        ui = GetComponentInParent<UI>();
        inventory = FindAnyObjectByType<Inventory_Player>();
        rect = GetComponent<RectTransform>();
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null || allowToClicked == false)
        {
            return;
        }
        if (itemInSlot.itemEffect != null)
        {
            if (itemInSlot.itemEffect.CanBeUsed() == false)
            {
                return;
            }
        }
        switch (itemInSlot.itemData.itemType)
        {
            case ItemType.Material:
                break;

            case ItemType.Weapon:
            case ItemType.Armor:
            case ItemType.Trinket:
                inventory.TryEquipItem(itemInSlot);
                break;

            case ItemType.Consumable:
                inventory.TryUseItem(itemInSlot);
                break;

            default:
                Debug.Log("未知标签");
                break;
        }

        ui.itemTooltip.ShowTooltip(false, null);
    }

    public void UpdateSlot(Inventory_Item item)
    {
        itemInSlot = item;
        if (item == null)
        {
            itemStackSize.text = "";
            itemIcon.color = Color.clear;
            return;
        }
        Color color = new Color(1, 1, 1, 0.9f);
        itemIcon.color = color;
        itemIcon.sprite = itemInSlot.itemData.itemSprite;
        itemStackSize.text = itemInSlot.stackSize > 1 ? itemInSlot.stackSize.ToString() : "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemInSlot == null || itemInSlot.itemData == null)
        {
            return;
        }
        ui.itemTooltip.ShowTooltip(true, rect, itemInSlot);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.itemTooltip.ShowTooltip(false, null);
    }
}