using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    [Header("Damage")]
    public int damage = 10;
    public float damageInterval = 1f; // เวลาระหว่างการโดนดาเมจซ้ำ

    [Header("Targets")]
    public bool damageEnemy = true;

    [Header("Debug")]
    public bool logHits = false;

    private float nextDamageTime = 0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other.gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamage(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.gameObject);
    }

    private void TryDamage(GameObject target)
    {
        if (Time.time < nextDamageTime)
        {
            return;
        }

        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = target.GetComponentInParent<PlayerHealth>();
        }
        if (playerHealth == null)
        {
            playerHealth = target.GetComponentInChildren<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            nextDamageTime = Time.time + damageInterval;

            if (logHits)
            {
                Debug.Log($"[TrapDamage] Player hit for {damage}. Next damage at: {nextDamageTime}");
            }

            return;
        }

        if (!damageEnemy)
        {
            return;
        }

        Enemy enemy = target.GetComponent<Enemy>();
        if (enemy == null)
        {
            enemy = target.GetComponentInParent<Enemy>();
        }
        if (enemy == null)
        {
            enemy = target.GetComponentInChildren<Enemy>();
        }

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            nextDamageTime = Time.time + damageInterval;

            if (logHits)
            {
                Debug.Log($"[TrapDamage] Enemy hit for {damage}. Next damage at: {nextDamageTime}");
            }
        }
    }
}
