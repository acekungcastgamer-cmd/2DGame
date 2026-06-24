using System.Collections;
using UnityEngine;

/// <summary>
/// แพลตฟอร์มที่จะหายไปหลังจากผู้เล่นเหยียบ ตามเวลาที่กำหนด
/// </summary>
public class DisappearOnStepPlatform : MonoBehaviour
{
    [Header("Step Detection")]
    [Tooltip("Tag ของผู้เล่นที่ใช้ตรวจจับการเหยียบ")]
    public string playerTag = "Player";

    [Header("Disappear Settings")]
    [Tooltip("เวลาหน่วงก่อนแพลตฟอร์มหาย หลังจากผู้เล่นเหยียบ (วินาที)")]
    public float disappearDelay = 1f;

    [Tooltip("ให้พื้นกลับคืนมาอัตโนมัติหรือไม่")]
    public bool canRespawn = true;

    [Tooltip("เวลารอก่อนพื้นกลับคืนมา (วินาที)")]
    public float respawnDelay = 2f;

    [Tooltip("แสดง Log ตอนเริ่มนับเวลาและตอนหาย")]
    public bool debugLog = false;

    private bool countdownStarted = false;
    private Collider2D[] platformColliders;
    private Renderer[] platformRenderers;

    private void Awake()
    {
        platformColliders = GetComponents<Collider2D>();
        platformRenderers = GetComponentsInChildren<Renderer>(true);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryStartCountdown(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryStartCountdown(other.gameObject);
    }

    private void TryStartCountdown(GameObject other)
    {
        if (countdownStarted)
        {
            return;
        }

        if (!other.CompareTag(playerTag))
        {
            return;
        }

        countdownStarted = true;

        if (debugLog)
        {
            Debug.Log($"[DisappearOnStepPlatform] Start countdown: {disappearDelay}s on {name}");
        }

        StartCoroutine(DisappearAfterDelay());
    }

    private IEnumerator DisappearAfterDelay()
    {
        if (disappearDelay > 0f)
        {
            yield return new WaitForSeconds(disappearDelay);
        }

        for (int i = 0; i < platformColliders.Length; i++)
        {
            platformColliders[i].enabled = false;
        }

        for (int i = 0; i < platformRenderers.Length; i++)
        {
            platformRenderers[i].enabled = false;
        }

        if (debugLog)
        {
            Debug.Log($"[DisappearOnStepPlatform] Platform disappeared: {name}");
        }

        if (canRespawn)
        {
            if (respawnDelay > 0f)
            {
                yield return new WaitForSeconds(respawnDelay);
            }

            for (int i = 0; i < platformColliders.Length; i++)
            {
                platformColliders[i].enabled = true;
            }

            for (int i = 0; i < platformRenderers.Length; i++)
            {
                platformRenderers[i].enabled = true;
            }

            countdownStarted = false;

            if (debugLog)
            {
                Debug.Log($"[DisappearOnStepPlatform] Platform respawned: {name}");
            }
        }
    }
}
