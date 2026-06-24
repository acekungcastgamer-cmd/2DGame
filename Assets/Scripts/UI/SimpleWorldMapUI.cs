using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Minimal world map controller.
/// - M = open/close map, Esc = close
/// - Optional pause while map is open
/// - Optional player marker mapping from world space to map UI space
/// </summary>
public class SimpleWorldMapUI : MonoBehaviour
{
    public static bool IsMapOpen = false;

    [Header("Input")]
    public KeyCode toggleKey = KeyCode.M;
    public KeyCode closeKey = KeyCode.Escape;

    [Header("UI")]
    public GameObject mapPanel;
    public RectTransform mapArea;
    public RectTransform playerMarker;
    public Transform playerTarget;

    [Header("Map Space")]
    public Vector2 worldMin = new Vector2(-50f, -20f);
    public Vector2 worldMax = new Vector2(50f, 20f);

    [Header("Behavior")]
    public bool pauseGameWhenOpen = true;

    private bool isOpen = false;
    private float previousTimeScale = 1f;
    private bool changedTimeScaleByMap = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticState()
    {
        IsMapOpen = false;
    }

    void Awake()
    {
        IsMapOpen = false;
        DisableLegacyWorldMapControllers();
        ResolveReferences();

        if (mapPanel == null)
        {
            BuildFallbackMapUI();
            ResolveReferences();
        }

        if (mapPanel != null)
        {
            mapPanel.SetActive(false);
        }
    }

    void Start()
    {
        if (playerTarget == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTarget = player.transform;
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleMap();
        }

        if (isOpen && Input.GetKeyDown(closeKey))
        {
            CloseMap();
        }

        if (isOpen)
        {
            UpdatePlayerMarker();
        }
    }

    public void ToggleMap()
    {
        SetMapOpen(!isOpen);
    }

    public void OpenMap()
    {
        SetMapOpen(true);
    }

    public void CloseMap()
    {
        SetMapOpen(false);
    }

    void SetMapOpen(bool open)
    {
        isOpen = open;
        IsMapOpen = open;

        if (open && mapPanel != null)
        {
            EnsureParentsActive(mapPanel.transform);
        }

        if (mapPanel != null)
        {
            mapPanel.SetActive(open);
        }

        if (open)
        {
            if (pauseGameWhenOpen && Time.timeScale > 0f)
            {
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                changedTimeScaleByMap = true;
            }

            CursorVisibilityManager.RequestShowCursor();
            UpdatePlayerMarker();
            Debug.Log("Map opened");
        }
        else
        {
            if (changedTimeScaleByMap)
            {
                Time.timeScale = previousTimeScale;
                changedTimeScaleByMap = false;
            }

            CursorVisibilityManager.ReleaseShowCursor();
            Debug.Log("Map closed");
        }
    }

    void ResolveReferences()
    {
        if (mapPanel == null)
        {
            GameObject existingPanel = GameObject.Find("MapPanel");
            if (existingPanel == null)
            {
                existingPanel = GameObject.Find("SimpleMapPanelRuntime");
            }

            if (existingPanel != null)
            {
                mapPanel = existingPanel;
            }
        }

        if (mapArea == null && mapPanel != null)
        {
            RawImage raw = mapPanel.GetComponentInChildren<RawImage>(true);
            if (raw != null)
            {
                mapArea = raw.rectTransform;
            }
        }

        if (playerMarker == null && mapPanel != null)
        {
            Transform marker = mapPanel.transform.Find("PlayerMarker");
            if (marker == null)
            {
                marker = mapPanel.transform.Find("Frame/Viewport/MapContent/PlayerMarker");
            }

            if (marker != null)
            {
                playerMarker = marker as RectTransform;
            }
        }
    }

    void BuildFallbackMapUI()
    {
        GameObject canvasObj = GameObject.Find("SimpleMapCanvasRuntime");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("SimpleMapCanvasRuntime");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 220;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        GameObject root = new GameObject("SimpleMapPanelRuntime");
        root.transform.SetParent(canvasObj.transform, false);
        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        Image dim = root.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.58f);

        GameObject mapObj = new GameObject("MapArea");
        mapObj.transform.SetParent(root.transform, false);
        RectTransform mapRect = mapObj.AddComponent<RectTransform>();
        mapRect.anchorMin = new Vector2(0.5f, 0.5f);
        mapRect.anchorMax = new Vector2(0.5f, 0.5f);
        mapRect.pivot = new Vector2(0.5f, 0.5f);
        mapRect.sizeDelta = new Vector2(860f, 500f);
        Image mapBg = mapObj.AddComponent<Image>();
        mapBg.color = new Color(0.16f, 0.2f, 0.28f, 0.98f);

        GameObject markerObj = new GameObject("PlayerMarker");
        markerObj.transform.SetParent(mapObj.transform, false);
        RectTransform markerRect = markerObj.AddComponent<RectTransform>();
        markerRect.sizeDelta = new Vector2(14f, 14f);
        Image markerImg = markerObj.AddComponent<Image>();
        markerImg.color = new Color(0.95f, 0.2f, 0.16f, 1f);

        mapPanel = root;
        mapArea = mapRect;
        playerMarker = markerRect;
    }

    void EnsureParentsActive(Transform target)
    {
        Transform current = target;
        while (current != null)
        {
            if (!current.gameObject.activeSelf)
            {
                current.gameObject.SetActive(true);
            }

            current = current.parent;
        }
    }

    void DisableLegacyWorldMapControllers()
    {
        WorldMapUI[] legacy = FindObjectsByType<WorldMapUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < legacy.Length; i++)
        {
            if (legacy[i] != null)
            {
                legacy[i].enabled = false;
            }
        }
    }

    void UpdatePlayerMarker()
    {
        if (playerMarker == null || mapArea == null)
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
        float rangeX = Mathf.Max(0.001f, worldMax.x - worldMin.x);
        float rangeY = Mathf.Max(0.001f, worldMax.y - worldMin.y);

        Vector3 p = playerTarget.position;
        float nx = Mathf.Clamp01((p.x - worldMin.x) / rangeX);
        float ny = Mathf.Clamp01((p.y - worldMin.y) / rangeY);
        float uiX = (nx - 0.5f) * width;
        float uiY = (ny - 0.5f) * height;
        playerMarker.anchoredPosition = new Vector2(uiX, uiY);
    }

    void OnDisable()
    {
        IsMapOpen = false;
        if (isOpen)
        {
            SetMapOpen(false);
        }
    }
}
