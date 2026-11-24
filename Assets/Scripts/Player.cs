using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement & Ship Stats")]
    public float acceleration = 10f;
    public float maxSpeed = 10f;
    public float rotationSpeed = 10f;
    public float bulletSpeed = 8f;

    [Header("References")]
    public Transform BulletSpawn;
    public Rigidbody2D bulletPrefab;
    public ParticleSystem destroyedParticles;

    [Header("Invulnerability Blink")]
    [SerializeField] private float blinkInterval = 0.08f;

    [Header("Firing Cooldown")]
    private float fireCooldown = 0.35f;
    private float lastFireTime = 0f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Coroutine blinkCoroutine;
    private InputSystem_Actions inputActions; 
    private bool alive = true;
    private Vector2 moveInput;

    private float lastDamageTime = 0f;
    private float damageCooldown = 0.5f;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();     }

    void OnDisable()
    {
        inputActions.Player.Disable();
        StopBlink(true);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    void Update()
    {
        if (!alive) return;

                moveInput = inputActions.Player.Move.ReadValue<Vector2>();

                if (inputActions.Player.Attack.IsPressed())
        {
            HandleShooting();
        }
    }

    void FixedUpdate()
    {
        if (!alive) return;

        if (moveInput.sqrMagnitude > 0.01f)
        {
                        Vector2 movement = new Vector2(moveInput.x, moveInput.y);
            rb.AddForce(movement * acceleration);
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxSpeed);

                        float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    void HandleShooting()
    {
                if (Time.time < lastFireTime + fireCooldown) return;

                BulletData nextBulletData;
        if (BulletInventory.Instance != null && BulletInventory.Instance.GetNextBullet(out nextBulletData))
        {
            lastFireTime = Time.time; 
                        GameObject prefabToSpawn = nextBulletData.bulletPrefab != null ? nextBulletData.bulletPrefab : bulletPrefab.gameObject;
            
            Rigidbody2D bullet = Instantiate(prefabToSpawn.GetComponent<Rigidbody2D>(), BulletSpawn.position, Quaternion.identity);
            Vector2 shipVelocity = rb.linearVelocity;
            Vector2 shipDirection = transform.up;
            float shipSpeed = Mathf.Max(0, Vector2.Dot(shipVelocity, shipDirection));
            
            bullet.linearVelocity = shipDirection * shipSpeed;
            bullet.AddForce(bulletSpeed * transform.up, ForceMode2D.Impulse);

                        BulletBehavior behavior = bullet.GetComponent<BulletBehavior>();
            if (behavior != null)
            {
                behavior.type = nextBulletData.type;
            }
        }
    }

    private IEnumerator BlinkDuringInvulnerability(float duration)
    {
        if (spriteRenderer == null) yield break;

        float elapsed = 0f;
        float interval = Mathf.Max(0.02f, blinkInterval);

        while (elapsed < duration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(interval);
            elapsed += interval;
        }

        spriteRenderer.enabled = true;
        blinkCoroutine = null;
    }

    private void StopBlink(bool restoreVisible)
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }

        if (restoreVisible && spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Asteroid") || collision.CompareTag("Projectile") || collision.CompareTag("Enemy"))
        {
                        if (Time.time < lastDamageTime + damageCooldown) return;

            GameManager gameManager = FindAnyObjectByType<GameManager>();
            if (gameManager != null)
            {
                lastDamageTime = Time.time;
                gameManager.LoseLife();

                                if (destroyedParticles != null)
                {
                    Instantiate(destroyedParticles, transform.position, Quaternion.identity);
                }

                                if (gameManager.playerLives <= 0)
                {
                    alive = false;
                    StopBlink(false);
                    Destroy(gameObject);
                }
                else
                {
                    StopBlink(true);
                    blinkCoroutine = StartCoroutine(BlinkDuringInvulnerability(damageCooldown));
                }
            }
        }
    }
}