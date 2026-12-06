using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PolygonCollider2D))]
public class SnakeSegment : MonoBehaviour
{
    [Header("Segment Stats")]
    public int health = 3;
    public int segmentIndex = 0;
    public SnakeBossController bossController;

    [Header("Damage Rules")]
    [SerializeField] private bool onlyHeadTakesDamage = true;

    [Header("Attack")]
    public GameObject bossProjectilePrefab;
    public float fireRate = 2f;

    [Header("Visuals")]
    [SerializeField] private Sprite bodySprite;
    [SerializeField] private Sprite headSprite;
    [SerializeField] private float headAngleOffset = -90f;
    [SerializeField] private int headSortingOrder = 2;
    [SerializeField] private int bodySortingOrder = 0;

    [Header("Optional Collider Override for Head")]
    [SerializeField] private bool overrideColliderOnLead = false;
    [SerializeField] private Vector2 headColliderScale = Vector2.one;
    [SerializeField] private Vector2 headColliderOffset = Vector2.zero;

    [Header("Damage Feedback")]
    [SerializeField] private Color hitFlashColor = Color.red;
    [SerializeField] private float hitFlashDuration = 0.1f;

    private Coroutine hitFlashCoroutine;
    private Color baseColor = Color.white;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private PolygonCollider2D polyCollider;
    
    public ParticleSystem destroyedParticles;

    private Vector2[][] defaultPaths;
    private Vector2 defaultColliderOffset;
    private Vector3 lastPosition;
    private float fireTimer;
    private bool isLeadSegment;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        polyCollider = GetComponent<PolygonCollider2D>();

        if (spriteRenderer != null)
        {
            baseColor = spriteRenderer.color;
            if (bodySprite == null)
            {
                bodySprite = spriteRenderer.sprite;
            }
        }

        if (polyCollider != null)
        {
            defaultColliderOffset = polyCollider.offset;
            CacheDefaultPaths();
        }
    }

    private void Start()
    {
        lastPosition = transform.position;
        fireTimer = fireRate;
        RefreshLeadState();
    }

    private void OnDisable()
    {
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
            hitFlashCoroutine = null;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = baseColor;
        }
    }

    private void Update()
    {
        HandleFiring();
    }

    private void LateUpdate()
    {
        RefreshLeadState();

        if (isLeadSegment)
        {
            RotateHeadTowardMovement();
        }

        lastPosition = transform.position;
    }

    public void SetSegmentIndex(int newIndex)
    {
        segmentIndex = newIndex;
        RefreshLeadState();
    }

    public void RefreshLeadState()
    {
        bool shouldBeLead = segmentIndex == 0;
        if (shouldBeLead == isLeadSegment && spriteRenderer.sprite != null)
        {
            return;
        }

        isLeadSegment = shouldBeLead;

        if (spriteRenderer != null)
        {
            if (isLeadSegment && headSprite != null)
            {
                spriteRenderer.sprite = headSprite;
                spriteRenderer.sortingOrder = headSortingOrder;
            }
            else if (bodySprite != null)
            {
                spriteRenderer.sprite = bodySprite;
                spriteRenderer.sortingOrder = bodySortingOrder;
            }
        }

        if (polyCollider != null && overrideColliderOnLead)
        {
            if (isLeadSegment)
            {
                polyCollider.offset = headColliderOffset;
                ApplyScaledPaths(headColliderScale);
            }
            else
            {
                polyCollider.offset = defaultColliderOffset;
                RestoreDefaultPaths();
            }
        }
    }

    private void CacheDefaultPaths()
    {
        if (polyCollider == null) return;

        defaultPaths = new Vector2[polyCollider.pathCount][];
        for (int i = 0; i < polyCollider.pathCount; i++)
        {
            Vector2[] path = polyCollider.GetPath(i);
            defaultPaths[i] = new Vector2[path.Length];
            for (int j = 0; j < path.Length; j++)
            {
                defaultPaths[i][j] = path[j];
            }
        }
    }

    private void RestoreDefaultPaths()
    {
        if (polyCollider == null || defaultPaths == null) return;

        polyCollider.pathCount = defaultPaths.Length;
        for (int i = 0; i < defaultPaths.Length; i++)
        {
            polyCollider.SetPath(i, defaultPaths[i]);
        }
    }

    private void ApplyScaledPaths(Vector2 scale)
    {
        if (polyCollider == null || defaultPaths == null) return;

        polyCollider.pathCount = defaultPaths.Length;
        for (int i = 0; i < defaultPaths.Length; i++)
        {
            Vector2[] source = defaultPaths[i];
            Vector2[] scaled = new Vector2[source.Length];
            for (int j = 0; j < source.Length; j++)
            {
                scaled[j] = new Vector2(source[j].x * scale.x, source[j].y * scale.y);
            }
            polyCollider.SetPath(i, scaled);
        }
    }

    private void RotateHeadTowardMovement()
    {
        Vector2 moveDir = rb != null && rb.linearVelocity.sqrMagnitude > 0.001f
            ? rb.linearVelocity
            : (Vector2)(transform.position - lastPosition);

        if (moveDir.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg + headAngleOffset;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void HandleFiring()
    {
        if (bossProjectilePrefab == null || fireRate <= 0f)
        {
            return;
        }

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            fireTimer = fireRate;

            Vector2 forwardDir = GetMovementDirection();
            Vector2 leftDir = new Vector2(-forwardDir.y, forwardDir.x).normalized;
            Vector2 rightDir = new Vector2(forwardDir.y, -forwardDir.x).normalized;

            SpawnBroadsideProjectile(leftDir);
            SpawnBroadsideProjectile(rightDir);
        }
    }

    private Vector2 GetMovementDirection()
    {
        if (rb != null && rb.linearVelocity.sqrMagnitude > 0.001f)
        {
            return rb.linearVelocity.normalized;
        }

        Vector2 delta = transform.position - lastPosition;
        if (delta.sqrMagnitude > 0.000001f)
        {
            return delta.normalized;
        }

        return transform.up.normalized;
    }

    private void SpawnBroadsideProjectile(Vector2 sideDir)
    {
        float angle = Mathf.Atan2(sideDir.y, sideDir.x) * Mathf.Rad2Deg - 90f;
        Vector3 spawnPos = transform.position + (Vector3)(sideDir * 0.65f);

        GameObject spawned = Instantiate(bossProjectilePrefab, spawnPos, Quaternion.Euler(0f, 0f, angle));
        if (spawned.TryGetComponent(out BossProjectile proj))
        {
            proj.Launch(sideDir);
        }
        else if (spawned.TryGetComponent(out Rigidbody2D projRb))
        {
            projRb.linearVelocity = sideDir * 8f;
        }
    }

    public void TakeDamage(int damage)
    {
        if (onlyHeadTakesDamage && segmentIndex != 0)
        {
            return;
        }

        health -= damage;
        Debug.Log($"[SnakeSegment #{segmentIndex}] Took {damage} damage | Remaining HP: {health}", this);

        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (hitFlashCoroutine != null)
            {
                StopCoroutine(hitFlashCoroutine);
            }
            hitFlashCoroutine = StartCoroutine(HitFlashRoutine());
        }

        if (health <= 0)
        {
            Die();
        }
    }

    private System.Collections.IEnumerator HitFlashRoutine()
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashDuration);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = baseColor;
        }
        hitFlashCoroutine = null;
    }

    private void Die()
    {
        if (bossController != null)
        {
            bossController.SendMessage("OnSegmentDestroyed", this, SendMessageOptions.DontRequireReceiver);
        }
        if (destroyedParticles != null)
        {
            Instantiate(destroyedParticles, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}