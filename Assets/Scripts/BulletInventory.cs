using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BulletInventory : MonoBehaviour
{
    public static BulletInventory Instance;

    [Header("The Fixed 6-Slot Chamber")]
        public BulletData[] chamberSlots = new BulletData[6]; 
    
    [Header("Reload State")]
    public bool isReloading = false;
    public float reloadDuration = 2f;
    private int currentShotIndex = 0;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        InitializeDefaultChamber();
    }
    

    void InitializeDefaultChamber()
    {
                for (int i = 0; i < chamberSlots.Length; i++)
        {
            if (chamberSlots[i].bulletPrefab == null)
            {
                chamberSlots[i] = new BulletData { bulletName = "Standard", type = BulletType.Standard };
            }
        }
    }

        public bool GetNextBullet(out BulletData firedBullet)
    {
        if (isReloading || currentShotIndex >= chamberSlots.Length)
        {
            firedBullet = default;
            if (!isReloading) StartCoroutine(ShuffleAndReloadRoutine());
            return false;
        }

        firedBullet = chamberSlots[currentShotIndex];
        currentShotIndex++;
        
                if (currentShotIndex >= chamberSlots.Length)
        {
            StartCoroutine(ShuffleAndReloadRoutine());
        }
        return true;
    }

        IEnumerator ShuffleAndReloadRoutine()
    {
        isReloading = true;
        Debug.Log("Reloading: Spinning the chamber...");
        yield return new WaitForSeconds(reloadDuration);

                for (int i = chamberSlots.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            BulletData temp = chamberSlots[i];
            chamberSlots[i] = chamberSlots[randomIndex];
            chamberSlots[randomIndex] = temp;
        }

        currentShotIndex = 0;
        isReloading = false;
        Debug.Log("Chamber spun! New bullet order locked in.");
    }

        public void SwapBulletInSlot(int slotIndex, BulletData newBullet)
    {
        if (slotIndex >= 0 && slotIndex < chamberSlots.Length)
        {
            chamberSlots[slotIndex] = newBullet;
            Debug.Log($"Replaced slot {slotIndex} with {newBullet.bulletName}. Discarded old bullet.");
        }
    }
    
    public int CurrentShotIndex
    {
        get { return currentShotIndex; }
    }
    public void ResetChamberToDefault()
    {
        isReloading = false;
        currentShotIndex = 0;
        
                chamberSlots = new BulletData[6];
        for (int i = 0; i < 6; i++)
        {
            chamberSlots[i] = new BulletData
            {
                bulletName = "Standard",
                type = BulletType.Standard,
                bulletPrefab = null
            };
        }
    }
    void OnEnable()
    {
                SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
                SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
                        currentShotIndex = 0;
        isReloading = false;
        Debug.Log("New level entered: Chamber shot index reset to 0.");
    }
}