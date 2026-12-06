using System.Collections.Generic;
using UnityEngine;

public enum NodeType { Malkhut, Yesod, HodNezach, Tiferet, GevurahHesed, BinahHochmah, DaatSecret, Keter }

[System.Serializable]
public class MapNode
{
    public string nodeName;
    public NodeType type;
    public int sephiraNumber;
    [System.NonSerialized]
    public List<MapNode> connectedNextNodes = new List<MapNode>();

    public bool isCompleted;
    public bool isUnlocked;
    public Vector2 uiPosition;
}

public class MapManager : MonoBehaviour
{
    public static MapManager Instance;

    [System.NonSerialized]
    public List<MapNode> allNodes = new List<MapNode>();
    [Header("Map Layout Spacing")]
    public Vector2 nodePositionScale = new Vector2(1.25f, 1.25f);

    [System.NonSerialized]
    public MapNode currentNode;

    public List<int> visitedPath = new List<int>();

    public bool daatUnlocked = false;

    public static bool debugUnlockAllPending = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        GenerateKabbalahMap();
    }

    public void GenerateKabbalahMap()
    {
        allNodes.Clear();
        visitedPath.Clear();

        MapNode malkuth   = new MapNode { nodeName = "Malkuth", type = NodeType.Malkhut, sephiraNumber = 10, isUnlocked = true, uiPosition = Vector2.Scale(new Vector2(0, -400), nodePositionScale) };
MapNode yesod     = new MapNode { nodeName = "Yesod",    type = NodeType.Yesod,   sephiraNumber = 9,  isUnlocked = false, uiPosition = Vector2.Scale(new Vector2(0, -240), nodePositionScale) };
        MapNode hod = new MapNode { nodeName = "Hod", type = NodeType.HodNezach, sephiraNumber = 8, uiPosition = Vector2.Scale(new Vector2(-140, -140), nodePositionScale) };
        MapNode netzach = new MapNode { nodeName = "Netzach", type = NodeType.HodNezach, sephiraNumber = 7, uiPosition = Vector2.Scale(new Vector2(140, -140), nodePositionScale) };
        MapNode tiphareth = new MapNode { nodeName = "Tiphareth", type = NodeType.Tiferet, sephiraNumber = 6, uiPosition = Vector2.Scale(new Vector2(0, -40), nodePositionScale) };
        MapNode geburah = new MapNode { nodeName = "Geburah", type = NodeType.GevurahHesed, sephiraNumber = 5, uiPosition = Vector2.Scale(new Vector2(-140, 80), nodePositionScale) };
        MapNode chesed = new MapNode { nodeName = "Chesed", type = NodeType.GevurahHesed, sephiraNumber = 4, uiPosition = Vector2.Scale(new Vector2(140, 80), nodePositionScale) };

        MapNode daat = new MapNode { nodeName = "Da'at", type = NodeType.DaatSecret, sephiraNumber = 0, uiPosition = Vector2.Scale(new Vector2(0, 180), nodePositionScale) };

        MapNode binah = new MapNode { nodeName = "Binah", type = NodeType.BinahHochmah, sephiraNumber = 3, uiPosition = Vector2.Scale(new Vector2(-140, 300), nodePositionScale) };
        MapNode chokhmah = new MapNode { nodeName = "Chokhmah", type = NodeType.BinahHochmah, sephiraNumber = 2, uiPosition = Vector2.Scale(new Vector2(140, 300), nodePositionScale) };
        MapNode kether = new MapNode { nodeName = "Kether", type = NodeType.Keter, sephiraNumber = 1, uiPosition = Vector2.Scale(new Vector2(0, 400), nodePositionScale) };
        
        malkuth.connectedNextNodes.Add(yesod);

        yesod.connectedNextNodes.Add(hod);
        yesod.connectedNextNodes.Add(netzach);

        hod.connectedNextNodes.Add(netzach);
        hod.connectedNextNodes.Add(tiphareth);

        netzach.connectedNextNodes.Add(tiphareth);

        tiphareth.connectedNextNodes.Add(geburah);
        tiphareth.connectedNextNodes.Add(chesed);

        geburah.connectedNextNodes.Add(chesed);
        geburah.connectedNextNodes.Add(binah);

        chesed.connectedNextNodes.Add(binah);
        chesed.connectedNextNodes.Add(chokhmah);

        binah.connectedNextNodes.Add(chokhmah);
        binah.connectedNextNodes.Add(kether);

        chokhmah.connectedNextNodes.Add(kether);

        if (daatUnlocked || debugUnlockAllPending)
        {
            if (!kether.connectedNextNodes.Contains(daat))
            {
                kether.connectedNextNodes.Add(daat);
            }
        }

        allNodes.AddRange(new MapNode[] { malkuth, yesod, hod, netzach, tiphareth, geburah, chesed, daat, binah, chokhmah, kether });

        if (debugUnlockAllPending)
        {
            daatUnlocked = true;
            foreach (var node in allNodes)
            {
                node.isUnlocked = true;
            }
            currentNode = null;
            
        }
        else
        {
            currentNode = null;
        }
    }

    public void SelectNode(MapNode nextNode)
    {
        if (nextNode.isCompleted && !debugUnlockAllPending)
        {
            return;
        }

        if (debugUnlockAllPending || (currentNode == null && nextNode.isUnlocked))
        {
            currentNode = nextNode;
            visitedPath.Add(nextNode.sephiraNumber);
            LoadSceneForNodeType(nextNode.type);
            return;
        }

        if (currentNode != null && (currentNode.connectedNextNodes.Contains(nextNode) || nextNode.isUnlocked))
        {
            currentNode = nextNode;
            visitedPath.Add(nextNode.sephiraNumber);
            LoadSceneForNodeType(nextNode.type);
        }
    }

    public void CompleteCurrentNode()
    {
        if (currentNode != null)
        {
            currentNode.isCompleted = true;
            currentNode.isUnlocked = false;
            foreach (var nextNode in currentNode.connectedNextNodes)
            {
                if (!nextNode.isCompleted)
                {
                    nextNode.isUnlocked = true;
                }
            }

            if (currentNode.type == NodeType.Keter || currentNode.sephiraNumber == 1)
            {
                if (CheckLightningPathCondition())
                {
                    UnlockDaatNode();
                }
            }
        }
    }

    private void UnlockDaatNode()
    {
        daatUnlocked = true;

        MapNode kether = allNodes.Find(n => n.type == NodeType.Keter || n.sephiraNumber == 1);
        MapNode daat = allNodes.Find(n => n.type == NodeType.DaatSecret);

        if (daat != null && !daat.isCompleted)
        {
            daat.isUnlocked = true;
        }

        if (kether != null && daat != null && !kether.connectedNextNodes.Contains(daat))
        {
            kether.connectedNextNodes.Add(daat);
        }
    }

    public bool CheckLightningPathCondition()
    {
        int[] lightningPath = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 };

        if (visitedPath.Count < lightningPath.Length) return false;

        for (int i = 0; i < lightningPath.Length; i++)
        {
            if (visitedPath[i] != lightningPath[i]) return false;
        }

        daatUnlocked = true;
        return true;
    }

    void LoadSceneForNodeType(NodeType type)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("CombatRoomScene");
    }

    public void ResetRunPath()
    {
        debugUnlockAllPending = false;
        visitedPath.Clear();
        daatUnlocked = false;
        GenerateKabbalahMap();
    }

    public void UnlockAllNodesForTesting()
    {
        debugUnlockAllPending = true;
        GenerateKabbalahMap();
    }
}