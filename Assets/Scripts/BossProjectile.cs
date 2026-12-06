using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float lifetime = 0.25f;

    private Rigidbody2D rb;
    private Vector2 lastVelocity;
    private bool launched;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);

        if (!launched)
        {
            Launch(transform.up);
        }
    }

    public void Launch(Vector2 direction)
    {
        launched = true;
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        Vector2 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : (Vector2)transform.up;
        if (rb != null)
        {
            rb.linearVelocity = dir * speed;
            lastVelocity = rb.linearVelocity;
        }
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            lastVelocity = rb.linearVelocity;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.layer == LayerMask.NameToLayer("Walls"))
        {
            Vector2 normal = collision.contacts[0].normal;
            Vector2 reflected = Vector2.Reflect(lastVelocity, normal);
            if (rb != null)
            {
                rb.linearVelocity = reflected;
            }
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}