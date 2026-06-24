using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BreakableDropEntry
{
    public Item item;
    public int amount = 1;
}

public class BreakableObject : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private string uniqueId = "";

    [Header("Durability")]
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private bool breakOnAnyHit = true;

    [Header("Rewards")]
    [SerializeField] private bool dropItemsOnBreak = false;
    [SerializeField] private GameObject itemDropPrefab;
    [SerializeField] private List<BreakableDropEntry> drops = new List<BreakableDropEntry>();
    [SerializeField] private Vector2 dropOffset = Vector2.zero;
    [SerializeField] private float dropSpreadRadius = 0.3f;

    [Header("EnemyDrop Integration")]
    [SerializeField] private bool useEnemyDropComponent = true;
    [SerializeField] private bool fallbackToLocalDrops = true;

    [Header("Effects")]
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private AudioClip hitSfx;
    [SerializeField] private GameObject breakEffectPrefab;
    [SerializeField] private AudioClip breakSfx;

    [Header("Hit Feedback")]
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.4f, 0.4f, 1f);
    [SerializeField] private float hitFlashDuration = 0.06f;
    [SerializeField] private int hitFlashCount = 2;

    private int currentHealth;
    private bool isBroken;
    private EnemyDrop enemyDrop;
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private Coroutine hitFlashRoutine;

    void Awake()
    {
        if (string.IsNullOrEmpty(uniqueId))
        {
            uniqueId = Guid.NewGuid().ToString("N");
        }

        currentHealth = Mathf.Max(1, maxHealth);
        enemyDrop = GetComponent<EnemyDrop>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        RefreshDestroyedState();
    }

    public void RefreshDestroyedState()
    {
        if (isBroken)
            return;

        if (DestroyedObjectsRegistry.IsDestroyed(uniqueId))
        {
            isBroken = true;
            gameObject.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isBroken)
            return;

        int appliedDamage = breakOnAnyHit ? Mathf.Max(1, maxHealth) : Mathf.Max(1, damage);
        currentHealth -= appliedDamage;

        if (currentHealth <= 0)
        {
            BreakNow();
            return;
        }

        PlayHitFeedback();
    }

    public void BreakNow()
    {
        if (isBroken)
            return;

        isBroken = true;
        DestroyedObjectsRegistry.MarkDestroyed(uniqueId);

        if (breakEffectPrefab != null)
        {
            Instantiate(breakEffectPrefab, transform.position, Quaternion.identity);
        }

        if (breakSfx != null)
        {
            AudioSource.PlayClipAtPoint(breakSfx, transform.position);
        }

        TrySpawnRewards();

        gameObject.SetActive(false);
    }

    private void PlayHitFeedback()
    {
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }

        if (hitSfx != null)
        {
            AudioSource.PlayClipAtPoint(hitSfx, transform.position);
        }

        if (spriteRenderer != null)
        {
            if (hitFlashRoutine != null)
            {
                StopCoroutine(hitFlashRoutine);
            }

            hitFlashRoutine = StartCoroutine(HitFlashRoutine());
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        int flashes = Mathf.Max(1, hitFlashCount);
        float duration = Mathf.Max(0.01f, hitFlashDuration);

        for (int i = 0; i < flashes; i++)
        {
            spriteRenderer.color = hitFlashColor;
            yield return new WaitForSeconds(duration);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(duration);
        }

        hitFlashRoutine = null;
    }

    private void OnDisable()
    {
        if (hitFlashRoutine != null)
        {
            StopCoroutine(hitFlashRoutine);
            hitFlashRoutine = null;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void TrySpawnRewards()
    {
        bool droppedFromEnemyDrop = false;

        if (useEnemyDropComponent && enemyDrop != null)
        {
            enemyDrop.DropRewards();
            droppedFromEnemyDrop = true;
        }

        if (!droppedFromEnemyDrop && dropItemsOnBreak)
        {
            SpawnDrops();
        }
        else if (droppedFromEnemyDrop && fallbackToLocalDrops && dropItemsOnBreak)
        {
            SpawnDrops();
        }
    }

    private void SpawnDrops()
    {
        if (itemDropPrefab == null || drops == null)
            return;

        for (int i = 0; i < drops.Count; i++)
        {
            BreakableDropEntry entry = drops[i];
            if (entry == null || entry.item == null || entry.amount <= 0)
                continue;

            Vector3 basePosition = transform.position + (Vector3)dropOffset;
            Vector2 random = UnityEngine.Random.insideUnitCircle * dropSpreadRadius;
            Vector3 spawnPosition = basePosition + (Vector3)random;

            GameObject itemDrop = Instantiate(itemDropPrefab, spawnPosition, Quaternion.identity);
            ItemPickup pickup = itemDrop.GetComponent<ItemPickup>();
            if (pickup != null)
            {
                pickup.item = entry.item;
                pickup.amount = entry.amount;
            }
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (string.IsNullOrEmpty(uniqueId))
        {
            uniqueId = Guid.NewGuid().ToString("N");
        }

        if (maxHealth < 1)
        {
            maxHealth = 1;
        }

        if (hitFlashDuration < 0.01f)
        {
            hitFlashDuration = 0.01f;
        }

        if (hitFlashCount < 1)
        {
            hitFlashCount = 1;
        }
    }
#endif
}
