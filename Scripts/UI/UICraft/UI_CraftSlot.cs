using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftSlot : MonoBehaviour
{
    private ItemDataSO itemToCraft;

    [SerializeField] private Image craftItemIcon;
    [SerializeField] private TextMeshProUGUI craftItemName;

    [SerializeField] private UI_CraftPreview craftPreview;
    [SerializeField] private Button craftSlotBnt;

    private void Start()
    {
        SubscribeButton();
    }

    public void SetupFirstPanel() => UpdateCraftPreview();

    public void SubscribeButton() => craftSlotBnt.onClick.AddListener(UpdateCraftPreview);

    public void UpdateCraftPreview() => craftPreview.UpdateCraftPreview(itemToCraft);

    public void SetupButton(ItemDataSO craftData)
    {
        this.itemToCraft = craftData;
        craftItemIcon.sprite = craftData.itemSprite;
        craftItemName.text = craftData.itemName;
    }

    private void OnValidate()
    {
        if (craftPreview == null)
        {
            Debug.Log("未关联");
            return;
        }
        craftSlotBnt = GetComponent<Button>();
    }
}