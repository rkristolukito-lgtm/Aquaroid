using UnityEngine;
using UnityEngine.InputSystem;

public class DebugEnemyKiller : MonoBehaviour
{
    [Header("Hotkey")]
    [SerializeField] private bool enableHotkey = true;
    [SerializeField] private float debugDamage = 5f;

    [Header("Targeting")]
    [SerializeField] private string enemyTag = "Enemy";
    [SerializeField] private bool onlyOnScreen = true;
    [SerializeField] private Camera targetCamera;

    [Header("Debug Safety")]
    [SerializeField] private bool onlyInEditorOrDevBuild = true;

    private void Awake()
    {
        if (onlyInEditorOrDevBuild)
        {
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
            enableHotkey = false;
            enabled = false;
#endif
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (!enableHotkey) return;

        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            DamageAllEnemiesOnScreen();
        }
    }

    [ContextMenu("Debug: Deal 5 Damage To On-Screen Enemies")]
    public void DamageAllEnemiesOnScreen()
    {
        if (targetCamera == null) targetCamera = Camera.main;

        int hitCount = 0;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        foreach (GameObject enemyObj in enemies)
        {
            if (enemyObj == null || !enemyObj.activeInHierarchy) continue;

            if (onlyOnScreen && targetCamera != null && !IsOnScreen(enemyObj.transform.position))
            {
                continue;
            }

            ApplyDamage(enemyObj, debugDamage);
            hitCount++;
        }

        Debug.Log($"[Debug] Dealt {debugDamage} damage to {hitCount} enemies (K).");
    }

    private bool IsOnScreen(Vector3 worldPos)
    {
        Vector3 viewportPos = targetCamera.WorldToViewportPoint(worldPos);
        return viewportPos.z > 0f
            && viewportPos.x >= 0f && viewportPos.x <= 1f
            && viewportPos.y >= 0f && viewportPos.y <= 1f;
    }

    private void ApplyDamage(GameObject enemyObj, float amount)
    {
                                                
                enemyObj.SendMessage("TakeDamage", amount, SendMessageOptions.DontRequireReceiver);
    }
}