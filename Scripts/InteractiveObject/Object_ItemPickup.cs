using UnityEngine;

public class Object_ItemPickup : MonoBehaviour
{
    private SpriteRenderer spr;

    [SerializeField] private ItemDataSO itemData;
    private Inventory_Item itemToAdd;

    private void Awake()
    {
        itemToAdd = new Inventory_Item(itemData);
    }

    private void OnValidate()
    {
        if (itemData == null)
        {
            Debug.Log("物品信息为空");
            return;
        }
        spr = GetComponent<SpriteRenderer>();
        spr.sprite = itemData.itemSprite;
        gameObject.name = "Object_ItemPickup - " + itemData.itemName;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        Inventory_Player inventory = collision.GetComponent<Inventory_Player>();
        Inventory_Storage storage = inventory.inventoryStorage;

        if (itemData.itemType == ItemType.Material)
        {
            storage.AddMaterialToStash(itemToAdd);
            Destroy(gameObject);
            return;
        }

        if (inventory != null && inventory.CanAddToStack(itemToAdd))
        {
            inventory.AddOneItem(itemToAdd);
            Destroy(gameObject);
        }
    }
}