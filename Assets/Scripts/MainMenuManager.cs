using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartNewRun()
    {
                if (BulletInventory.Instance != null)
        {
            BulletInventory.Instance.ResetChamberToDefault();
        }

                EnsureMapManagerExists();
        if (MapManager.Instance != null)
        {
            MapManager.Instance.ResetRunPath();
        }

                SceneManager.LoadScene("KabbalahMapScene"); 
    }

        public void StartDebugFullMap()
    {
        if (BulletInventory.Instance != null)
        {
            BulletInventory.Instance.ResetChamberToDefault();
        }

                MapManager.debugUnlockAllPending = true;

        EnsureMapManagerExists();
        if (MapManager.Instance != null)
        {
            MapManager.Instance.UnlockAllNodesForTesting();
        }

        SceneManager.LoadScene("KabbalahMapScene");
    }

        private void EnsureMapManagerExists()
    {
        if (MapManager.Instance == null)
        {
            GameObject managerObj = new GameObject("MapManager_AutoSpawned");
            managerObj.AddComponent<MapManager>();
            Debug.Log("MapManager was missing from Main Menu. Auto-spawned a fresh instance.");
        }
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit");
    }
}