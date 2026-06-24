using UnityEngine;

/// <summary>
/// Position a UI icon inside minimap area based on player world position.
/// Attach to the PlayerIcon UI object (under minimap panel).
/// </summary>
public class MiniMapPlayerIcon : MonoBehaviour
{
    [Header("References")]
    public Transform playerTarget;
    public RectTransform mapArea;

    [Header("World Bounds")]
    public Vector2 worldMin = new Vector2(-50f, -20f);
    public Vector2 worldMax = new Vector2(50f, 20f);

    [Header("Rotation")]
    public bool rotateWithPlayer = false;
    public float angleOffset = 0f;

    private RectTransform iconRect;

    void Awake()
    {
        iconRect = transform as RectTransform;
    }

    void LateUpdate()
    {
        if (iconRect == null || mapArea == null)
            return;

        if (playerTarget == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTarget = player.transform;
            }
            else
            {
                return;
            }
        }

        float width = mapArea.rect.width;
        float height = mapArea.rect.height;
        if (width <= 0.01f || height <= 0.01f)
            return;

        float rangeX = Mathf.Max(0.001f, worldMax.x - worldMin.x);
        float rangeY = Mathf.Max(0.001f, worldMax.y - worldMin.y);

        Vector3 p = playerTarget.position;
        float nx = Mathf.Clamp01((p.x - worldMin.x) / rangeX);
        float ny = Mathf.Clamp01((p.y - worldMin.y) / rangeY);

        float uiX = (nx - 0.5f) * width;
        float uiY = (ny - 0.5f) * height;
        iconRect.anchoredPosition = new Vector2(uiX, uiY);

        if (rotateWithPlayer)
        {
            iconRect.localEulerAngles = new Vector3(0f, 0f, -(playerTarget.eulerAngles.z + angleOffset));
        }
    }
}
