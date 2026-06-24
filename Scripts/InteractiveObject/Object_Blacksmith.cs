using UnityEngine;

public class Object_Blacksmith : Object_NPC, IInteractable
{
    public void Interact()
    {
        ui.storageUI.OpenUI();
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        ui.storageUI.SetupStorage(storage);
    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        ui.SwitchOffAllTooltip();
        ui.storageUI.gameObject.SetActive(false);
    }
}