using UnityEngine;

/// <summary>
/// Starts the assigned boss fight when the player enters a trigger zone.
/// </summary>
public class BossFightTrigger : MonoBehaviour
{
    [SerializeField] private BossController boss;
    [SerializeField] private bool disableAfterTrigger = true;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (boss == null)
        {
            boss = FindFirstObjectByType<BossController>();
        }

        if (boss == null)
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = other.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            return;
        }

        boss.StartBossFight();

        if (disableAfterTrigger)
        {
            gameObject.SetActive(false);
        }
    }
}
