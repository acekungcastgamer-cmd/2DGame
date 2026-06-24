using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class NPCDialogue : MonoBehaviour
{
    [Header("NPC Info")]
    public string npcName = "NPC";
    [TextArea(2, 4)] public string[] lines;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    [Range(0.5f, 10f)] public float interactionRange = 2f;
    public bool oneTimeDialogue = false;

    [Header("Interact Hint")]
    public bool showInteractHint = true;
    public Color hintBgColor = new Color(0f, 0f, 0f, 0.7f);
    public Color hintTextColor = Color.yellow;
    [Range(12, 36)] public int hintFontSize = 18;
    [Range(0f, 300f)] public float hintOffsetFromBottom = 200f;

    // ── Runtime ──────────────────────────────────
    private bool playerInRange = false;
    private bool hasSpoken = false;
    private Transform playerTransform;

    void Start()
    {
        GetComponent<Collider2D>().isTrigger = true;

        var playerObj = GameObject.FindGameObjectWithTag("Player")
                     ?? GameObject.Find("Player");

        if (playerObj != null)
            playerTransform = playerObj.transform;
        else
            Debug.LogWarning($"[NPCDialogue:{npcName}] ไม่เจอ Player ใน Scene!");
    }

    void Update()
    {
        if (playerTransform != null)
        {
            float dist = Vector2.Distance(transform.position, playerTransform.position);
            playerInRange = dist <= interactionRange;
        }

        if (!playerInRange) return;
        if (oneTimeDialogue && hasSpoken) return;
        if (!Input.GetKeyDown(interactKey)) return;

        if (DialogueManager.Instance == null)
        {
            Debug.LogWarning("[NPCDialogue] ไม่มี DialogueManager ใน Scene!");
            return;
        }

        if (!DialogueManager.Instance.IsOpen())
        {
            hasSpoken = true;
            DialogueManager.Instance.StartDialogue(npcName, lines);
        }
        else
        {
            DialogueManager.Instance.NextLine();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }

    void OnGUI()
    {
        if (!showInteractHint || !playerInRange) return;
        if (oneTimeDialogue && hasSpoken) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen()) return;

        string msg = $"กด [{interactKey}] เพื่อคุยกับ {npcName}";
        var style = new GUIStyle(GUI.skin.label)
        {
            fontSize = hintFontSize,
            alignment = TextAnchor.MiddleCenter
        };

        // คำนวณขนาด hint box ตามความยาวข้อความ
        Vector2 size = style.CalcSize(new GUIContent(msg));
        float w = size.x + 20f;
        float h = size.y + 10f;
        float x = (Screen.width - w) * 0.5f;
        float y = Screen.height - h - hintOffsetFromBottom;

        GUI.color = hintBgColor;
        GUI.DrawTexture(new Rect(x - 5f, y - 5f, w + 10f, h + 10f), Texture2D.whiteTexture);

        GUI.color = hintTextColor;
        GUI.Label(new Rect(x, y, w, h), msg, style);

        GUI.color = Color.white;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}