using UnityEngine;

public class UI_Tooltip : MonoBehaviour
{
    private RectTransform rect;
    [SerializeField] private Vector2 offset = new Vector2(200, 20);

    protected virtual void Awake()
    {
    }

    protected virtual void Start()
    {
        rect = GetComponent<RectTransform>();
        rect.position = new Vector2(9999, 9999);
    }

    public virtual void ShowTooltip(bool show, RectTransform targetRect)
    {
        if (targetRect == null)
        {
            return;
        }

        if (show == false)
        {
            rect.position = new Vector2(9999, 9999);
            return;
        }
        if (targetRect == null)
            return;
        UpdatePosition(targetRect);
    }

    public void UpdatePosition(RectTransform targetRect)
    {
        float screenCenterX = Screen.width / 2;
        float screenTop = Screen.height;
        float screenBottom = 0f;

        Vector2 targetPosition = targetRect.position;

        targetPosition.x = targetRect.position.x > screenCenterX ? targetPosition.x - offset.x : targetPosition.x + offset.x;

        float verticalHalfHeight = rect.sizeDelta.y / 2;
        float topPosY = targetPosition.y + verticalHalfHeight;
        float bottomPosY = targetPosition.y - verticalHalfHeight;

        if (topPosY > screenTop)
        {
            targetPosition.y = screenTop - verticalHalfHeight - offset.y;
        }
        else if (bottomPosY < screenBottom)
        {
            targetPosition.y = screenBottom + verticalHalfHeight + offset.y;
        }
        rect.position = targetPosition;
    }

    protected string GetColorText(string text, string color)
    {
        return $"<color={color}>{text}</color>";
    }
}