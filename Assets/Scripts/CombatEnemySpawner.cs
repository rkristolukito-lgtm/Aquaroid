using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class CombatEnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs by Tier")]
    public GameObject[] basicEnemies;
    public GameObject[] midTierEnemies;
    public GameObject[] eliteEnemies;
    public GameObject bossPrefab;         
    [Header("Spawn Settings")]
    public int targetEnemyCount = 6;
    public float minDistanceFromPlayer = 3.5f; 
    void Start()
    {
        StartCoroutine(SpawnWaveRoutine());
    }

    IEnumerator SpawnWaveRoutine()
    {
        if (MapManager.Instance == null)
        {
            Debug.LogWarning("No MapManager found. Creating a temporary default MapManager for standalone testing.");
            GameObject tempManager = new GameObject("MapManager_AutoCreated");
            tempManager.AddComponent<MapManager>();
        }

        int sephira = MapManager.Instance.currentNode != null ? MapManager.Instance.currentNode.sephiraNumber : 10;
        NodeType type = MapManager.Instance.currentNode != null ? MapManager.Instance.currentNode.type : NodeType.Malkhut;

       
        if (type == NodeType.Keter || sephira == 1)
        {
            targetEnemyCount = 1;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetEnemyCount(1);
            }

            if (bossPrefab != null)
            {
                Instantiate(bossPrefab, transform.position, Quaternion.identity);
            }
            else
            {
                Debug.LogError("Kether Boss Prefab is missing!");
            }

            Debug.Log("Kether Boss Stage: Enemy count set to 1.");

            yield break;
        }

        List<GameObject> enemiesToSpawn = new List<GameObject>();

                if (type == NodeType.DaatSecret)
        {
                        if (bossPrefab != null)
            {
                enemiesToSpawn.Add(bossPrefab);
            }

                        AddRandomEnemies(basicEnemies, 1, enemiesToSpawn);
            AddRandomEnemies(midTierEnemies, 1, enemiesToSpawn);
            AddRandomEnemies(eliteEnemies, 1, enemiesToSpawn);
        }
        else
        {
            switch (sephira)
            {
                case 10:                     AddRandomEnemies(basicEnemies, 4, enemiesToSpawn);
                    break;
                case 9:                     AddRandomEnemies(basicEnemies, 6, enemiesToSpawn);
                    break;
                case 8:                     AddRandomEnemies(basicEnemies, 4, enemiesToSpawn);
                    AddRandomEnemies(midTierEnemies, 2, enemiesToSpawn);
                    break;
                case 7:                     AddRandomEnemies(basicEnemies, 2, enemiesToSpawn);
                    AddRandomEnemies(midTierEnemies, 4, enemiesToSpawn);
                    break;
                case 6:                     AddRandomEnemies(midTierEnemies, 6, enemiesToSpawn);
                    break;
                case 5:                     AddRandomEnemies(basicEnemies, 4, enemiesToSpawn);
                    AddRandomEnemies(eliteEnemies, 2, enemiesToSpawn);
                    break;
                case 4:                     AddRandomEnemies(midTierEnemies, 3, enemiesToSpawn);
                    AddRandomEnemies(eliteEnemies, 3, enemiesToSpawn);
                    break;
                case 3:                     AddRandomEnemies(basicEnemies, 1, enemiesToSpawn);
                    AddRandomEnemies(midTierEnemies, 1, enemiesToSpawn);
                    AddRandomEnemies(eliteEnemies, 4, enemiesToSpawn);
                    break;
                case 2:                     AddRandomEnemies(eliteEnemies, 6, enemiesToSpawn);
                    break;
                default:
                    AddRandomEnemies(basicEnemies, 6, enemiesToSpawn);
                    break;
            }
        }

        if (enemiesToSpawn.Count == 0)
        {
            Debug.LogError("Enemy spawn list is empty! Check pool assignments in the Inspector.");
            yield break;
        }

                targetEnemyCount = enemiesToSpawn.Count;

                if (GameManager.Instance != null)
        {
            GameManager.Instance.SetEnemyCount(targetEnemyCount);
        }

        Debug.Log($"Total enemies to defeat: {targetEnemyCount}");

                int spawnedCount = 0;
        int initialSpawnCount = Mathf.Min(2, enemiesToSpawn.Count);

        for (int i = 0; i < initialSpawnCount; i++)
        {
            SpawnEnemyPrefab(enemiesToSpawn[spawnedCount]);
            spawnedCount++;
        }

        while (spawnedCount < enemiesToSpawn.Count)
        {
            yield return new WaitForSeconds(1f);
            SpawnEnemyPrefab(enemiesToSpawn[spawnedCount]);
            spawnedCount++;
        }
    }

    void AddRandomEnemies(GameObject[] sourcePool, int count, List<GameObject> targetList)
    {
        if (sourcePool == null || sourcePool.Length == 0) return;
        for (int i = 0; i < count; i++)
        {
            targetList.Add(sourcePool[Random.Range(0, sourcePool.Length)]);
        }
    }

    void SpawnEnemyPrefab(GameObject prefab)
    {
        Vector3 spawnPos = GetValidSpawnPosition();
        GameObject spawnedEnemy = Instantiate(prefab, spawnPos, Quaternion.identity);

        Enemy enemyScript = spawnedEnemy.GetComponent<Enemy>();
        if (enemyScript != null && GameManager.Instance != null)
        {
            enemyScript.gameManager = GameManager.Instance;
        }
    }

    Vector3 GetValidSpawnPosition()
    {
        Vector3 spawnPos = Vector3.zero;
        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;

        int safetyAttempts = 0;
        bool positionFound = false;

                float minX = -7.5f;
        float maxX = 7.5f;
        float minY = -4.0f;
        float maxY = 4.0f;

        while (!positionFound && safetyAttempts < 15)
        {
            safetyAttempts++;

                        float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            spawnPos = new Vector3(randomX, randomY, 0f);

                        if (player != null)
            {
                float distanceToPlayer = Vector2.Distance(spawnPos, player.position);
                if (distanceToPlayer >= minDistanceFromPlayer)
                {
                    positionFound = true;
                }
            }
            else
            {
                positionFound = true;             }
        }

        return spawnPos;
    }
}