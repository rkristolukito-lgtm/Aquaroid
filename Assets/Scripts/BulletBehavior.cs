using System.Collections;
using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public BulletType type;
    public int damage = 1;
    public float bulletLifetime = 3f;
    public float explosionRadius = 2f;
    public LayerMask enemyLayer;

    [Header("Explosion Visual")]
    [SerializeField] private float indicatorDuration = 0.25f;
    [SerializeField] private Color explosionIndicatorColor = new Color(1f, 0f, 0f, 0.5f);
    [SerializeField] private int sortingOrder = 5;

    private static Sprite cachedCircleSprite;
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

        float splitAngle = 20f;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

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
                childBehavior.type = BulletType.Standard;
                childBehavior.damage = damage;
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
        SpawnExplosionRadiusIndicator(position, explosionRadius);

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

    private void SpawnExplosionRadiusIndicator(Vector2 center, float radius)
    {
        GameObject indicatorObj = new GameObject("ExplosionRadiusIndicator");
        indicatorObj.transform.position = new Vector3(center.x, center.y, transform.position.z);

        SpriteRenderer sr = indicatorObj.AddComponent<SpriteRenderer>();
        sr.sprite = GetOrCreateCircleSprite();
        sr.color = explosionIndicatorColor;
        sr.sortingOrder = sortingOrder;

        // Cached circle sprite spans 1 world unit in diameter at scale (1, 1, 1).
        float diameter = radius * 2f;
        indicatorObj.transform.localScale = new Vector3(diameter, diameter, 1f);

        var runner = indicatorObj.AddComponent<ExplosionIndicatorFade>();
        runner.RunFade(sr, explosionIndicatorColor, indicatorDuration);
    }

    private static Sprite GetOrCreateCircleSprite()
    {
        if (cachedCircleSprite != null) return cachedCircleSprite;

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        float half = (size - 1) * 0.5f;
        float maxRadius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - half;
                float dy = y - half;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = dist <= maxRadius ? 1f : 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        cachedCircleSprite = Sprite.Create(
            tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size
        );
        return cachedCircleSprite;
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

    private sealed class ExplosionIndicatorFade : MonoBehaviour
    {
        public void RunFade(SpriteRenderer sr, Color baseColor, float duration)
        {
            StartCoroutine(FadeAndDestroy(sr, baseColor, duration));
        }

        private IEnumerator FadeAndDestroy(SpriteRenderer sr, Color baseColor, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration && sr != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, duration));
                Color c = baseColor;
                c.a = Mathf.Lerp(baseColor.a, 0f, t);
                sr.color = c;
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}