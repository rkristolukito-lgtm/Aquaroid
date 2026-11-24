using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public BulletType type;
    public int damage = 1;
    public float bulletLifetime = 3f;
    public float explosionRadius = 2f;
    public LayerMask enemyLayer;

    private bool hasSplit = false; 
    void Awake()
    {
        Destroy(gameObject, bulletLifetime);
    }

    public void OnImpact(Vector2 hitPosition)
    {
        switch (type)
        {
            case BulletType.Splitter:
                SplitBullet();
                break;
            case BulletType.Shockwave:
                TriggerShockwave(hitPosition);
                break;
            case BulletType.Explosive:
                TriggerExplosion(hitPosition);
                break;
        }
        Destroy(gameObject);
    }

    private void ApplyDirectDamage(Collider2D target)
    {
        if (target == null) return;

        SnakeSegment snakeSegment = target.GetComponent<SnakeSegment>() ?? target.GetComponentInParent<SnakeSegment>();
        if (snakeSegment != null)
        {
            snakeSegment.TakeDamage(damage);
            return;
        }

        MidTierEnemy midTier = target.GetComponent<MidTierEnemy>() ?? target.GetComponentInParent<MidTierEnemy>();
        if (midTier != null)
        {
            midTier.TakeDamage(damage);
            return;
        }

        Enemy basicEnemy = target.GetComponent<Enemy>() ?? target.GetComponentInParent<Enemy>();
        if (basicEnemy != null)
        {
            basicEnemy.TakeDamage(damage);
            return;
        }

        EliteEnemy elite = target.GetComponent<EliteEnemy>() ?? target.GetComponentInParent<EliteEnemy>();
        if (elite != null)
        {
            elite.Die();
        }
    }

    void SplitBullet()
    {
        if (hasSplit) return;
        hasSplit = true;

        float splitAngle = 20f;         Rigidbody2D rb = GetComponent<Rigidbody2D>();

                Vector2 currentVelocity = rb != null && rb.linearVelocity != Vector2.zero ? rb.linearVelocity : transform.up * 10f;
        float currentSpeed = currentVelocity.magnitude;

                float baseAngle = Mathf.Atan2(currentVelocity.y, currentVelocity.x) * Mathf.Rad2Deg;

                for (int i = -1; i <= 1; i += 2)
        {
                        float skewedAngle = baseAngle + (i * splitAngle);
            Quaternion rotation = Quaternion.Euler(0, 0, skewedAngle - 90f); 
            GameObject splitObj = Instantiate(gameObject, transform.position, rotation);

                        splitObj.transform.localScale = transform.localScale * 0.7f;

                        BulletBehavior childBehavior = splitObj.GetComponent<BulletBehavior>();
            if (childBehavior != null)
            {
                childBehavior.type = BulletType.Standard;                 childBehavior.damage = damage;
                childBehavior.hasSplit = true;
            }

                        Rigidbody2D childRb = splitObj.GetComponent<Rigidbody2D>();
            if (childRb != null)
            {
                Vector2 skewedDirection = new Vector2(Mathf.Cos(skewedAngle * Mathf.Deg2Rad), Mathf.Sin(skewedAngle * Mathf.Deg2Rad));
                childRb.linearVelocity = skewedDirection * currentSpeed;
            }
        }
    }

    void TriggerShockwave(Vector2 position)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, explosionRadius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Projectile"))
            {
                Destroy(hit.gameObject);
            }

            EliteShield shield = hit.GetComponent<EliteShield>();
            if (shield != null)
            {
                EliteEnemy elite = shield.GetComponentInParent<EliteEnemy>();
                if (elite != null) elite.BreakShield();
            }

            EliteEnemy directElite = hit.GetComponent<EliteEnemy>();
            if (directElite != null)
            {
                directElite.BreakShield();
            }
        }
    }

    void TriggerExplosion(Vector2 position)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, explosionRadius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Shield")) continue;

            if (hit.CompareTag("Enemy"))
            {
                Enemy basicEnemy = hit.GetComponent<Enemy>() ?? hit.GetComponentInParent<Enemy>();
                if (basicEnemy != null)
                {
                    basicEnemy.TakeDamage(1);
                    continue;
                }

                MidTierEnemy midTier = hit.GetComponent<MidTierEnemy>() ?? hit.GetComponentInParent<MidTierEnemy>();
                if (midTier != null)
                {
                    midTier.TakeDamage(1);
                    continue;
                }

                SnakeSegment snakeSegment = hit.GetComponent<SnakeSegment>() ?? hit.GetComponentInParent<SnakeSegment>();
                if (snakeSegment != null)
                {
                    snakeSegment.TakeDamage(1);
                    continue;
                }

                EliteEnemy elite = hit.GetComponent<EliteEnemy>() ?? hit.GetComponentInParent<EliteEnemy>();
                if (elite != null)
                {
                    elite.Die();
                    continue;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
                if (collision.CompareTag("Shield")) return;

        if (collision.CompareTag("Enemy"))
        {
            ApplyDirectDamage(collision);
            OnImpact(transform.position);
        }
        else if (type == BulletType.Shockwave && collision.CompareTag("Projectile"))
        {
            Destroy(collision.gameObject);
        }
    }
}