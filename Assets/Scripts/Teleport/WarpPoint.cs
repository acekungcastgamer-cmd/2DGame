using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WarpPoint : MonoBehaviour
{
    [Header("Warp Settings")]
    public string warpID = "Warp_A";
    public string linkedWarpID = "Warp_B";
    public bool canWarpBack = true;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;

    [Header("Visual - Sprite")]
    public Color normalColor = Color.white;
    public Color nearbyColor = Color.cyan;

    [Header("Prompt - Position")]
    public Vector2 promptOffset = new Vector2(0f, 1.5f); // ระยะห่างจากจุดศูนย์กลาง

    [Header("Prompt - Active (ผู้เล่นอยู่ใกล้)")]
    public Sprite activeSprite;           // รูปตอน Active
    public string activeText = "กด [E] วาร์ป"; // ข้อความตอน Active
    public Color activeTextColor = Color.yellow;

    [Header("Prompt - Inactive (ผู้เล่นไม่อยู่ใกล้)")]
    public Sprite inactiveSprite;         // รูปตอน Inactive (ใส่ได้ หรือปล่อยว่าง)
    public string inactiveText = "";      // ข้อความตอน Inactive (ปล่อยว่าง = ไม่แสดง)
    public Color inactiveTextColor = Color.gray;

    [Header("Prompt - Size")]
    public float spriteSize = 0.5f;
    public float fontSize = 24f;

    // Private
    private SpriteRenderer sr;
    private bool playerNearby = false;
    private bool isTransitioning = false;

    // Prompt Objects (สร้างอัตโนมัติ)
    private GameObject promptRoot;
    private SpriteRenderer promptSR;
    private TextMeshPro promptTMP;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr) sr.color = normalColor;

        CreatePrompt();
        UpdatePrompt(false); // เริ่มต้นแสดงแบบ Inactive
    }

    void Update()
    {
        if (playerNearby && !isTransitioning && Input.GetKeyDown(interactKey))
        {
            TryWarp();
        }
    }

    // ── สร้าง Prompt อัตโนมัติ ──────────────────────────
    void CreatePrompt()
    {
        // Root
        promptRoot = new GameObject("PromptRoot");
        promptRoot.transform.SetParent(transform);
        promptRoot.transform.localPosition = new Vector3(promptOffset.x, promptOffset.y, 0f);

        // Sprite
        GameObject spriteObj = new GameObject("PromptSprite");
        spriteObj.transform.SetParent(promptRoot.transform);
        spriteObj.transform.localPosition = Vector3.zero;
        promptSR = spriteObj.AddComponent<SpriteRenderer>();
        promptSR.transform.localScale = Vector3.one * spriteSize;
        promptSR.sortingOrder = 10;

        // Text (TextMeshPro)
        GameObject textObj = new GameObject("PromptText");
        textObj.transform.SetParent(promptRoot.transform);
        textObj.transform.localPosition = new Vector3(0f, -0.4f, 0f); // ข้อความอยู่ใต้รูป
        promptTMP = textObj.AddComponent<TextMeshPro>();
        promptTMP.alignment = TextAlignmentOptions.Center;
        promptTMP.fontSize = fontSize;
        promptTMP.sortingOrder = 10;
    }

    // ── อัพเดทแสดงผล ────────────────────────────────────
    void UpdatePrompt(bool isActive)
    {
        if (promptRoot == null) return;

        // อัพเดท Offset (ถ้าปรับใน Inspector ระหว่าง Runtime)
        promptRoot.transform.localPosition = new Vector3(promptOffset.x, promptOffset.y, 0f);

        if (isActive)
        {
            // แสดงแบบ Active
            promptSR.sprite = activeSprite;
            promptSR.gameObject.SetActive(activeSprite != null);

            promptTMP.text = activeText;
            promptTMP.color = activeTextColor;
            promptTMP.gameObject.SetActive(!string.IsNullOrEmpty(activeText));
        }
        else
        {
            // แสดงแบบ Inactive
            promptSR.sprite = inactiveSprite;
            promptSR.gameObject.SetActive(inactiveSprite != null);

            promptTMP.text = inactiveText;
            promptTMP.color = inactiveTextColor;
            promptTMP.gameObject.SetActive(!string.IsNullOrEmpty(inactiveText));
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            isTransitioning = false;
            if (sr) sr.color = nearbyColor;
            UpdatePrompt(true); // เปลี่ยนเป็น Active
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            if (sr) sr.color = normalColor;
            UpdatePrompt(false); // เปลี่ยนเป็น Inactive
        }
    }

    void TryWarp()
    {
        WarpPoint target = WarpManager.Instance.GetWarpPoint(linkedWarpID);

        if (target == null)
        {
            Debug.LogWarning($"❌ ไม่พบ WarpPoint ID: {linkedWarpID}");
            return;
        }

        if (!canWarpBack && WarpManager.Instance.LastWarpID == warpID)
        {
            Debug.Log("🚫 ไม่สามารถวาร์ปกลับได้");
            return;
        }

        isTransitioning = true;
        WarpManager.Instance.WarpPlayer(target.transform.position, warpID);
    }

    // ── Preview ใน Editor ───────────────────────────────
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + new Vector3(promptOffset.x, promptOffset.y, 0), 0.2f);
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(promptOffset.x, promptOffset.y, 0));
    }
}