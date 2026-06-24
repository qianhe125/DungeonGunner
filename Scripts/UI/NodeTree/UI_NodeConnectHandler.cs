using Sirenix.OdinInspector;
using System;
using UnityEngine;
using UnityEngine.UI;
[Serializable]
public class UI_NodeConnectDetails
{
    public UI_NodeConnectHandler childNode;
    public NodeConnectionDirectionType direction = NodeConnectionDirectionType.None;
    [PropertyRange(0, 350f)] public float length;
    [PropertyRange(-25f, 25f)] public float rotation;

}

public class UI_NodeConnectHandler : MonoBehaviour
{
    [SerializeField] private UI_NodeConnection[] connections;
    [SerializeField] private UI_NodeConnectDetails[] details;
    [SerializeField] RectTransform rect;

    [SerializeField] Image connectionImage;
    private Color originalColor;

    public UI_NodeConnectDetails[] Details => details;
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        if(connectionImage!=null )
        {
            originalColor=connectionImage.color;
        }
    }
    
    private void OnValidate()
    {
        if (rect != null)
        {
            rect = GetComponent<RectTransform>();
        }
        if (connections.Length != details.Length||connections.Length==0)
        {
            Debug.Log("连接点与连接的信息应该保持一致"+gameObject.name);
            return;
        }
        for (int i = 0; i < connections.Length; i++)
        {
            if (connections[i] == null || details[i] == null)
            {
                return;
            }
        }
        UpdateAllConnections();
    }
    private void UpdateConnections()
    {
        for (int i = 0; i < details.Length; i++)
        {
            var connection = connections[i];
            var detail = details[i];
            connection.DirectConnection(detail.direction, detail.length,detail.rotation);
            Vector2 childPosition = connection.GetConnectPoint(rect);
            var parentImage=connection.GetConnectionImage();
            if (detail.childNode == null)
                continue;
            detail.childNode.SetPosition(childPosition);
            detail.childNode.SetConnectionImage(parentImage);
            detail.childNode.transform.SetAsLastSibling();//将子节点的UI置于父节点之上
        }
    }
    public void UpdateAllConnections()
    {
        UpdateConnections();
        foreach (var detail in details)
        {
            if (detail.childNode == null)
                continue;
            detail.childNode.UpdateAllConnections();
        }
    }
    
    //anchoredPosition是相对于父对象的坐标
    public void UnlockedConnectionImage(bool unLocked)
    {
        if (connectionImage == null)
            return;
        connectionImage.color=unLocked?Color.white:originalColor;
    }
    public void SetConnectionImage(Image img)=>connectionImage=img;
    private void SetPosition(Vector2 position) => rect.anchoredPosition = position;
}
