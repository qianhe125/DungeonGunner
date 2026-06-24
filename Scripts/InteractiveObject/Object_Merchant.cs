using UnityEngine;

public class Object_Merchant : Object_NPC, IInteractable
{
    public void Interact()
    {
        Debug.Log("Merchant正在进行交互");
        ui.craftTable.gameObject.SetActive(true);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        ui.craftTable.SetupCraftUI(storage);
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        ui.craftTable.gameObject.SetActive(false);
        ui.SwitchOffAllTooltip();
    }
}