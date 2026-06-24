using Sirenix.OdinInspector;
using System.Net.NetworkInformation;
using UnityEngine;

public class Object_NPC : MonoBehaviour
{
    protected Transform player;
    protected UI ui;
    private bool faceRight = true;
    protected Inventory_Storage storage;

    [SerializeField] private Transform npc;
    [SerializeField] private GameObject interactTooltip;

    [Title("交互UI浮动")]
    [SerializeField] private float floatSpeed = 8f;

    [SerializeField] private float floatRange = .1f;
    private Vector3 startPos;

    protected virtual void Awake()
    {
        startPos = interactTooltip.transform.position;
        interactTooltip.SetActive(false);
        storage = FindFirstObjectByType<Inventory_Storage>();
    }

    private void Update()
    {
        HandleNpcFlip();
        HandleTooltipFloat();
    }

    private void HandleNpcFlip()
    {
        if (player == null || npc == null) return;

        if (npc.position.x > player.position.x && faceRight)
        {
            npc.Rotate(0, 180, 0);
            faceRight = false;
        }
        else if (npc.position.x < player.position.x && faceRight == false)
        {
            npc.Rotate(0, 180, 0);
            faceRight = true;
        }
    }

    private void HandleTooltipFloat()
    {
        if (interactTooltip.activeSelf)
        {
            float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange;
            interactTooltip.transform.position = startPos + new Vector3(0, yOffset, 0);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        player = Player.Instance.transform;
        ui = Player.Instance.ui;
        interactTooltip.SetActive(true);
    }

    protected virtual void OnTriggerExit2D(Collider2D collision)
    {
        player = null;
        interactTooltip.SetActive(false);
    }
}