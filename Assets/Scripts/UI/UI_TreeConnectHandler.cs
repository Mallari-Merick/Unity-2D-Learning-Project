using System;
using UnityEngine;

[Serializable]
public class UI_TreeConnectDetails
{
    public UI_TreeConnectHandler childNode;
    public NodeDirectionType direction;
    [Range(100f,350f)] public float length;
}
public class UI_TreeConnectHandler : MonoBehaviour
{
    RectTransform rect => GetComponent<RectTransform>();
    [SerializeField] UI_TreeConnectDetails[] connectionDetails;
    [SerializeField] UI_TreeConnection[] connections;

    void OnValidate()
    {
        if(connectionDetails.Length <= 0) return;
        if(connectionDetails.Length != connections.Length)
        {
            Debug.Log("Amount of details should be same as the amount of connections." + gameObject.name);
            return;
        }

        UpdateConnections();
    }

    void UpdateConnections()
    {
        for(int i = 0; i<connectionDetails.Length; i++)
        {
            var detail = connectionDetails[i];
            var connection = connections[i];
            Vector2 targetPosition = connection.GetConnectionPoint(rect);

            connection.DirectConnection(detail.direction, detail.length);
            detail.childNode?.SetPosition(targetPosition);
        }
    }

    public void SetPosition(Vector2 position) => rect.anchoredPosition = position;
}
