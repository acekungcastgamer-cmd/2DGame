using UnityEngine;

/// <summary>
/// Simple boss projectile that flies in a direction and damages PlayerHealth on hit.
/// </summary>
public class BossEnergyBall : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float playerHitRadius = 0.25f;
    [SerializeField] private bool useProximityHitCheck = true;
    [SerializeField] private bool useSpriteFlip = true;
    [SerializeField] private bool spriteFacesRightByDefault = true;
    [SerializeField] private Transform visualRoot;

    private Vector2 direction = Vector2.right;
    private Collider2D ownerCollider;
    private Collider2D[] ownerColliders;
    private Rigidbody2D rb;
    private Collider2D ownCollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool exploded;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ownCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (visualRoot == null)
        {
            visualRoot = transform;
        }
    }

    private void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (animator != null)
        {
            animator.Play("Moving", 0, 0f);
        }

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (exploded)
        {
            return;
        }

        if (rb == null)
        {
            transform.position += (Vector3)(direction * speed * Time.deltaTime);
        }

        if (useProximityHitCheck)
        {
            TryHitPlayerByDistance();
        }
    }

    private void TryHitPlayerByDistance()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth == null)
            {
                return;
            }
        }

        float sqrDistance = (playerHealth.transform.position - transform.position).sqrMagnitude;
        float sqrRadius = playerHitRadius * playerHitRadius;
        if (sqrDistance > sqrRadius)
        {
            return;
        }

        playerHealth.TakeDamage(damage);
        Explode();
    }

    public void Initialize(Vector2 travelDirection, int projectileDamage, float projectileSpeed, float projectileLifetime, Collider2D ignoreCollider)
    {
        direction = travelDirection.sqrMagnitude > 0.0001f ? travelDirection.normalized : Vector2.right;
        ApplyFacing();

        damage = Mathf.Max(0, projectileDamage);
        speed = Mathf.Max(0.1f, projectileSpeed);
        lifetime = Mathf.Max(0.1f, projectileLifetime);
        ownerCollider = ignoreCollider;
        ownerColliders = ownerCollider != null ? ownerCollider.transform.root.GetComponentsInChildren<Collider2D>(true) : null;

        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }

        if (ownerColliders != null && ownCollider != null)
        {
            for (int i = 0; i < ownerColliders.Length; i++)
            {
                if (ownerColliders[i] != null)
                {
                    Physics2D.IgnoreCollision(ownCollider, ownerColliders[i], true);
                }
            }
        }
    }

    private void ApplyFacing()
    {
        if (Mathf.Approximately(direction.x, 0f))
        {
            return;
        }

        bool shouldFaceRight = direction.x > 0f;

        if (useSpriteFlip && spriteRenderer != null)
        {
            spriteRenderer.flipX = spriteFacesRightByDefault ? !shouldFaceRight : shouldFaceRight;
            return;
        }

        if (visualRoot != null)
        {
            Vector3 scale = visualRoot.localScale;
            float absX = Mathf.Abs(scale.x);
            bool currentlyFacingRight = scale.x >= 0f;

            if (currentlyFacingRight != shouldFaceRight)
            {
                scale.x = -Mathf.Max(0.0001f, absX);
            }
            else
            {
                scale.x = Mathf.Max(0.0001f, absX);
            }

            if (!spriteFacesRightByDefault)
            {
                scale.x = -scale.x;
            }

            visualRoot.localScale = scale;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHit(other.gameObject, other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHit(collision.gameObject, collision.collider);
    }

    private void TryHit(GameObject target, Collider2D hitCollider)
    {
        if (exploded)
        {
            return;
        }

        if (target == null)
        {
            return;
        }

        if (ownerColliders != null)
        {
            for (int i = 0; i < ownerColliders.Length; i++)
            {
                if (ownerColliders[i] == hitCollider)
                {
                    return;
                }
            }
        }

        PlayerHealth targetHealth = target.GetComponent<PlayerHealth>();
        if (targetHealth == null)
        {
            targetHealth = target.GetComponentInParent<PlayerHealth>();
        }
        if (targetHealth == null)
        {
            targetHealth = target.GetComponentInChildren<PlayerHealth>();
        }

        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
            Explode();
            return;
        }

        if (hitCollider != null && hitCollider.isTrigger)
        {
            return;
        }

        Explode();
    }

    private void Explode()
    {
        exploded = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (ownCollider != null)
        {
            ownCollider.enabled = false;
        }

        if (animator != null)
        {
            animator.Play("Explode", 0, 0f);
            Destroy(gameObject, 0.25f);
            return;
        }

        Destroy(gameObject);
    }
}
