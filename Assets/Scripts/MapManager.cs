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

                MapNode malkuth   = new MapNode { nodeName = "10. Malkuth", type = NodeType.Malkhut, sephiraNumber = 10, isUnlocked = true, uiPosition = new Vector2(0, -360) };
        MapNode yesod     = new MapNode { nodeName = "9. Yesod",    type = NodeType.Yesod,   sephiraNumber = 9,  isUnlocked = false, uiPosition = new Vector2(0, -280) };
        MapNode hod       = new MapNode { nodeName = "8. Hod",      type = NodeType.HodNezach, sephiraNumber = 8, uiPosition = new Vector2(-140, -180) };
        MapNode netzach   = new MapNode { nodeName = "7. Netzach",  type = NodeType.HodNezach, sephiraNumber = 7, uiPosition = new Vector2(140, -180) };
        MapNode tiphareth = new MapNode { nodeName = "6. Tiphareth", type = NodeType.Tiferet, sephiraNumber = 6, uiPosition = new Vector2(0, -80) };
        MapNode geburah   = new MapNode { nodeName = "5. Geburah",  type = NodeType.GevurahHesed, sephiraNumber = 5, uiPosition = new Vector2(-140, 20) };
        MapNode chesed    = new MapNode { nodeName = "4. Chesed",   type = NodeType.GevurahHesed, sephiraNumber = 4, uiPosition = new Vector2(140, 20) };
        
                MapNode daat      = new MapNode { nodeName = "11. Da'at (Abyss)", type = NodeType.DaatSecret, sephiraNumber = 0, uiPosition = new Vector2(0, 120) };
        
        MapNode binah     = new MapNode { nodeName = "3. Binah",    type = NodeType.BinahHochmah, sephiraNumber = 3, uiPosition = new Vector2(-140, 220) };
        MapNode chokhmah  = new MapNode { nodeName = "2. Chokhmah", type = NodeType.BinahHochmah, sephiraNumber = 2, uiPosition = new Vector2(140, 220) };
        MapNode kether    = new MapNode { nodeName = "1. Kether",   type = NodeType.Keter,   sephiraNumber = 1, uiPosition = new Vector2(0, 320) };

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
            Debug.Log("DEBUG: All nodes forced unlocked during map generation.");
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
                if (!nextNode.isCompleted)                 {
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