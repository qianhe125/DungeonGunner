using UnityEngine;
using UnityEngine.UI;

public class UI_CraftListButton : MonoBehaviour
{
    [SerializeField] private ItemListDataSO craftData;
    [SerializeField] private Button craftListBnt;
    [SerializeField] private Image iconImage;
    public UI_CraftSlot[] craftSlots;

    private void Start()
    {
        SubscribeButton();
    }

    public void SetupFirstPanel()
    {
        Debug.Log(111111111);
        UpdateCraftSlots();
        craftSlots[0].SetupFirstPanel();
    }

    public void SubscribeButton()
    {
        craftListBnt.onClick.AddListener(UpdateCraftSlots);
        iconImage.sprite = craftData.itemList[0].itemSprite;
    }

    public void SetCraftSlots(UI_CraftSlot[] craftSlots)
    {
        this.craftSlots = craftSlots;
    }

    public void UpdateCraftSlots()
    {
        if (craftData == null)
        {
            return;
        }
        for (int i = 0; i < craftSlots.Length; i++)
        {
            if (i < craftData.itemList.Length)
            {
                craftSlots[i].gameObject.SetActive(true);
                craftSlots[i].SetupButton(craftData.itemList[i]);
            }
            else
            {
                craftSlots[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnValidate()
    {
        if (craftData == null)
        {
            Debug.Log(gameObject.name + "未设置制作信息");
            return;
        }
        craftListBnt ??= GetComponent<Button>();
    }
}