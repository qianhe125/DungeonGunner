using UnityEngine;
using UnityEngine.UI;

public class UI_NodeConnection : MonoBehaviour
{
    [SerializeField] RectTransform connectCenter;
    [SerializeField] RectTransform connectLength;
    [SerializeField] RectTransform childNodeConnectionPoint;

    private void OnValidate()
    {
        if(connectCenter == null||connectLength==null||childNodeConnectionPoint==null)
        {
            connectCenter = GetComponent<RectTransform>();
            connectLength = GetComponentInChildren<RectTransform>();
            childNodeConnectionPoint=connectLength.GetComponentInChildren<RectTransform>();
        }
    }
    //得到连接线的Image
    public Image GetConnectionImage() => connectLength.GetComponent<Image>();

    public void DirectConnection(NodeConnectionDirectionType direction,float length,float rotation)
    {
        bool shouldConnect=direction!=NodeConnectionDirectionType.None;
        float finalDirection = shouldConnect ? length : 0;
        float angle=GetDirectionAngle(direction);

        connectCenter.transform.rotation= Quaternion.Euler(new Vector3(0, 0, angle+rotation));
        connectLength.sizeDelta=new Vector2(length,connectLength.sizeDelta.y);
    }
    public Vector2 GetConnectPoint(RectTransform rect)
    {
        //Canvas选择overlay下,rectTransform即是屏幕坐标
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect.parent as RectTransform,//将子坐标转化在父坐标下
            childNodeConnectionPoint.position,
            null,//overlay模式用null
            out var localPosition
            );
        return localPosition;
    }
    private float GetDirectionAngle(NodeConnectionDirectionType direction )
    {
        return direction switch
        {
            NodeConnectionDirectionType.Up => 90f,
            NodeConnectionDirectionType.UpLeft => 135f,
            NodeConnectionDirectionType.UpRight => 45f,
            NodeConnectionDirectionType.Down => -90f,
            NodeConnectionDirectionType.DownLeft => -135f,
            NodeConnectionDirectionType.DownRight => -45f,
            NodeConnectionDirectionType.Left => 180f,
            NodeConnectionDirectionType.Right => 0,
            NodeConnectionDirectionType.None => 0,
            _ =>0 ,
        };
    }
}

public enum NodeConnectionDirectionType
{
    Up,
    UpLeft,
    UpRight,
    Down,
    DownLeft,
    DownRight,
    Left,
    Right,
    None
}
