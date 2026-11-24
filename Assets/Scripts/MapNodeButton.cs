using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MapNodeButton : MonoBehaviour
{
    public MapNode assignedNode;
    public TextMeshProUGUI nodeNameText;
    public Button buttonComponent;
    public Image nodeImage;

    public void SetupButton(MapNode node)
    {
        assignedNode = node;
        
        if (nodeNameText != null) 
            nodeNameText.text = node.nodeName;

        bool isCurrent = (node == MapManager.Instance.currentNode);
        
                bool isSelectable = node.isUnlocked && !isCurrent;
        if (node.isCompleted)
        {
            nodeImage.color = Color.blue;
            buttonComponent.interactable = MapManager.debugUnlockAllPending;         }

        if (buttonComponent != null)
        {
            buttonComponent.interactable = isSelectable;
            buttonComponent.onClick.RemoveAllListeners();
            buttonComponent.onClick.AddListener(OnNodeClicked);
        }

        if (nodeImage != null)
        {
            if (isCurrent) 
                nodeImage.color = Color.yellow;             else if (node.isCompleted)
                nodeImage.color = Color.blue;               else if (node.isUnlocked) 
                nodeImage.color = Color.green;              else 
                nodeImage.color = Color.gray;           }
        
    }

    private void OnNodeClicked()
    {
        if (assignedNode != null && MapManager.Instance != null)
        {
            MapManager.Instance.SelectNode(assignedNode);
        }
    }
}