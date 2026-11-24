using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Enemy Tracking")]
    public int enemyCount = 0;
    public int totalEnemiesToSpawn = 6;
    private bool levelFinished = false;

    [Header("Player Lives")]
    public int playerLives = 10;
    public int maxLives = 10;

    [Header("References")]
    public BulletRewardManager rewardManager;
    public GameObject gameOverPanel;

    [Header("Da'at & Victory Panels")]
    public GameObject ketherVictoryPanel;
    public GameObject daatVictoryPanel;
    public GameObject daatGameOverPanel;

    [Header("Da'at Detection")]
    public bool forceDaatMode = false;
    [SerializeField] private bool treatActiveSceneAsDaatIfNamedDaat = true;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        SetAllEndPanelsActive(false);

        levelFinished = false;
        playerLives = maxLives;

        if (IsInDaat())
        {
            DisableRewardManager();
        }

        CombatEnemySpawner spawner = FindFirstObjectByType<CombatEnemySpawner>();
        if (spawner != null)
        {
            enemyCount = spawner.targetEnemyCount;
        }
        else
        {
            enemyCount = 6;
        }

        Debug.Log($"GameManager initialized. Enemy target set to: {enemyCount}. Lives reset to: {playerLives} (IsInDaat={IsInDaat()})");
    }

    public void NotifyEnemyDefeated()
    {
        if (levelFinished) return;

        enemyCount = Mathf.Max(0, enemyCount - 1);

        Debug.Log($"Enemy defeated! Remaining: {enemyCount}");

        if (enemyCount > 0)
            return;

        levelFinished = true;

        if (MapManager.Instance != null)
        {
            MapManager.Instance.CompleteCurrentNode();
        }

        if (IsInDaat())
        {
            DisableRewardManager();

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            ShowDaatVictory();
            return;
        }

        Debug.Log("Room cleared! Opening reward screen.");

        
        if (IsInKether())
        {
            DisableRewardManager();
            if (ketherVictoryPanel != null)
                ketherVictoryPanel.SetActive(true);

            Debug.Log("Kether defeated! Showing Kether victory screen.");
            return;
        }

        Debug.Log("Room cleared! Opening reward screen.");

        BulletRewardManager activeRewardManager =
            rewardManager != null
                ? rewardManager
                : FindFirstObjectByType<BulletRewardManager>();

        if (activeRewardManager != null)
        {
            activeRewardManager.OpenRewardScreen();
        }
        else
        {
            SceneManager.LoadScene("KabbalahMapScene");
        }
    }
    public void SetEnemyCount(int count)
    {
        enemyCount = count;

        Debug.Log($"Enemy count initialized: {enemyCount}");
    }

    public void LoseLife()
    {
        if (levelFinished) return;

        playerLives--;
        Debug.Log($"Player took damage! Health remaining: {playerLives} / {maxLives}");

        if (playerLives <= 0)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        StartCoroutine(HandlePlayerDeath());
    }

    private IEnumerator HandlePlayerDeath()
    {
        levelFinished = true;

        if (IsInDaat())
        {
            DisableRewardManager();

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }

            Debug.Log("Player Died in Da'at - Showing Da'at Game Over Screen");
            if (daatGameOverPanel != null)
            {
                daatGameOverPanel.SetActive(true);
            }
            else
            {
                RestartGame();
            }
        }
        else
        {
            if (daatGameOverPanel != null)
            {
                daatGameOverPanel.SetActive(false);
            }

            Debug.Log("Player Died - Showing Game Over Screen");
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
            else
            {
                RestartGame();
            }
        }

        yield return null;
    }

    private void DisableRewardManager()
    {
        if (rewardManager != null)
        {
            rewardManager.gameObject.SetActive(false);
        }

        BulletRewardManager foundRewardManager = FindFirstObjectByType<BulletRewardManager>();
        if (foundRewardManager != null)
        {
            foundRewardManager.gameObject.SetActive(false);
        }
    }

    public void ShowKetherVictory()
    {
        levelFinished = true;
        SetAllEndPanelsActive(false);

        if (ketherVictoryPanel != null)
        {
            ketherVictoryPanel.SetActive(true);
        }
    }

    public void ShowDaatVictory()
    {
        levelFinished = true;
        SetAllEndPanelsActive(false);

        if (IsInDaat())
        {
            DisableRewardManager();
        }

        if (daatVictoryPanel != null)
        {
            daatVictoryPanel.SetActive(true);
        }
        else if (ketherVictoryPanel != null)
        {
            ketherVictoryPanel.SetActive(true);
        }
    }

    private void SetAllEndPanelsActive(bool active)
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(active);
        if (ketherVictoryPanel != null) ketherVictoryPanel.SetActive(active);
        if (daatVictoryPanel != null) daatVictoryPanel.SetActive(active);
        if (daatGameOverPanel != null) daatGameOverPanel.SetActive(active);
    }

    private bool IsInDaat()
    {
        if (forceDaatMode)
        {
            return true;
        }

        if (MapManager.Instance != null &&
            MapManager.Instance.currentNode != null)
        {
            MapNode selectedNode = MapManager.Instance.currentNode;

            bool isDaat =
                selectedNode.type == NodeType.DaatSecret ||
                selectedNode.sephiraNumber == 0;

            Debug.Log(
                $"Current Sephirot: {selectedNode.nodeName} | Is Da'at: {isDaat}"
            );

            return isDaat;
        }

        Debug.LogWarning(
            "GameManager: No current Sephirot node found in MapManager!"
        );

        if (treatActiveSceneAsDaatIfNamedDaat)
        {
            string sceneName =
                SceneManager.GetActiveScene().name.ToLowerInvariant();

            return sceneName.Contains("daat") ||
                   sceneName.Contains("da'at");
        }

        return false;
    }

    private bool IsInKether()
    {
        if (MapManager.Instance != null &&
            MapManager.Instance.currentNode != null)
        {
            MapNode selectedNode = MapManager.Instance.currentNode;

            bool isKether =
                selectedNode.type == NodeType.Keter ||
                selectedNode.sephiraNumber == 1;

            Debug.Log(
                $"Current Sephirot: {selectedNode.nodeName} | Is Kether: {isKether}"
            );

            return isKether;
        }

        Debug.LogWarning(
            "GameManager: No current Sephirot node found in MapManager!"
        );

        return false;
    }

    public void RetryGame()
    {
        if (BulletInventory.Instance != null)
        {
            BulletInventory.Instance.ResetChamberToDefault();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void RestartGame()
    {
        if (BulletInventory.Instance != null)
        {
            BulletInventory.Instance.ResetChamberToDefault();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}