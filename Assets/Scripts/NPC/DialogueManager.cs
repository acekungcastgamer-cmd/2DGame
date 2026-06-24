using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("Box Settings")]
    public bool showBackground = true;
    private Player playerRef;
    [Range(400f, 1200f)] public float boxWidth = 900f;
    [Range(100f, 400f)] public float boxHeight = 220f;
    [Range(0f, 1f)] public float boxAlpha = 0.85f;
    public Color boxBorderColor = new Color(1f, 1f, 1f, 0.3f);
    [Range(0f, 300f)] public float boxOffsetFromBottom = 50f;

    [Header("Name Settings")]
    public Color nameColor = Color.yellow;
    [Range(12, 48)] public int nameFontSize = 22;

    [Header("Dialogue Text Settings")]
    public Color textColor = Color.white;
    [Range(12, 48)] public int textFontSize = 18;

    [Header("Hint Text Settings")]
    public Color hintColor = new Color(0.8f, 0.8f, 0.8f, 1f);
    [Range(12, 36)] public int hintFontSize = 16;
    public string hintText = "กด E เพื่อไปต่อ / ออกจากบทสนทนา";
    
    [Header("Player Control")]
    public MonoBehaviour playerMovementScript; // ลาก script movement ใส่ตรงนี้

    // ── Runtime ──────────────────────────────────
    private bool isOpen = false;
    private string npcName = "";
    private string[] lines = null;
    private int currentIndex = 0;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // ── เพิ่มตรงนี้ ──
        var playerObj = GameObject.FindGameObjectWithTag("Player")
                     ?? GameObject.Find("Player");
        if (playerObj != null)
            playerRef = playerObj.GetComponent<Player>();
        // ─────────────────
    }

    public bool IsOpen() => isOpen;

    public void StartDialogue(string newNpcName, string[] newLines)
    {
        if (newLines == null || newLines.Length == 0) return;
        npcName = newNpcName;
        lines = newLines;
        currentIndex = 0;
        isOpen = true;

        // ── เพิ่มตรงนี้ ──
        if (playerRef != null) playerRef.canMove = false;
        // ─────────────────
    }

    public void NextLine()
    {
        if (!isOpen || lines == null) return;
        currentIndex++;
        if (currentIndex >= lines.Length) EndDialogue();
    }

    public void EndDialogue()
    {
        isOpen = false;
        npcName = "";
        lines = null;
        currentIndex = 0;

        // ── เพิ่มตรงนี้ ──
        if (playerRef != null) playerRef.canMove = true;
        // ─────────────────
    }

    void OnGUI()
    {
        if (!isOpen || lines == null) return;

        float x = (Screen.width - boxWidth) * 0.5f;
        float y = Screen.height - boxHeight - boxOffsetFromBottom;

        if (showBackground)
        {
            GUI.color = new Color(0f, 0f, 0f, boxAlpha);
            GUI.DrawTexture(new Rect(x, y, boxWidth, boxHeight), Texture2D.whiteTexture);

            GUI.color = boxBorderColor;
            GUI.DrawTexture(new Rect(x, y, boxWidth, 3f), Texture2D.whiteTexture);
        }

        // ชื่อ NPC
        GUI.color = nameColor;
        var nameStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = nameFontSize,
            fontStyle = FontStyle.Bold
        };
        GUI.Label(new Rect(x + 30f, y + 15f, boxWidth - 80f, 35f), npcName, nameStyle);

        // ข้อความ
        GUI.color = textColor;
        var textStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = textFontSize,
            wordWrap = true
        };
        GUI.Label(new Rect(x + 30f, y + 60f, boxWidth - 60f, boxHeight - 100f), lines[currentIndex], textStyle);

        // Hint
        GUI.color = hintColor;
        var hintStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = hintFontSize,
            alignment = TextAnchor.MiddleRight
        };
        GUI.Label(new Rect(x + 30f, y + boxHeight - 50f, boxWidth - 60f, 30f), hintText, hintStyle);

        GUI.color = Color.white;
    }
}