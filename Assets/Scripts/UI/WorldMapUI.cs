using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Full-screen world map UI.
/// - Toggle with M
/// - Optional pause while open
/// - Player marker updates from world bounds mapping
/// - Mouse wheel zoom + drag pan
/// </summary>
public class WorldMapUI : MonoBehaviour
{
    public static bool IsAnyMapOpen { get; private set; }
    private static WorldMapUI activeInstance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticState()
    {
        activeInstance = null;
        IsAnyMapOpen = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CleanupLingeringRuntimeMapObjects()
    {
        activeInstance = null;
        IsAnyMapOpen = false;

        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int i = 0; i < allObjects.Length; i++)
        {
            GameObject obj = allObjects[i];
            if (obj == null)
                continue;

            bool isRuntimeMapRoot = obj.name == "WorldMapPanelRuntime" || obj.name.StartsWith("WorldMapPanelRuntime (");
            bool isRuntimeMapCanvas = obj.name == "WorldMapRuntimeCanvas" || obj.name.StartsWith("WorldMapRuntimeCanvas (");
            if (!isRuntimeMapRoot && !isRuntimeMapCanvas)
                continue;

            if (obj.activeSelf)
            {
                obj.SetActive(false);
            }
        }
    }

    [Header("Input")]
    public KeyCode toggleKey = KeyCode.M;
    public KeyCode closeKey = KeyCode.Escape;

    [Header("UI References")]
    public GameObject mapPanel;
    public RawImage mapImage;
    public RectTransform mapViewport;
    public RectTransform mapContent;
    public RectTransform playerMarker;

    [Header("Map Data")]
    [Tooltip("Optional map texture. If empty, the panel still works with a plain background.")]
    public Texture2D mapTexture;
    [Tooltip("World-space min corner used for player marker mapping.")]
    public Vector2 worldMin = new Vector2(-50f, -20f);
    [Tooltip("World-space max corner used for player marker mapping.")]
    public Vector2 worldMax = new Vector2(50f, 20f);
    public Transform playerTarget;

    [Header("Behavior")]
    public bool pauseGameWhenOpen = true;
    public bool autoCreateUIIfMissing = false;
    public bool allowPanAndZoom = true;
    [Tooltip("อนุญาตให้สคริปต์ภายนอกเรียก OpenMap() ได้")]
    public bool allowExternalOpenCalls = false;

    [Header("Zoom/Pan")]
    public float zoomMin = 0.8f;
    public float zoomMax = 2.5f;
    public float zoomSpeed = 0.15f;
    public float panSensitivity = 1.0f;

    private bool isOpen = false;
    private bool hasInitialized = false;
    private bool changedTimeScaleByMap = false;
    private float previousTimeScale = 1f;
    private float currentZoom = 1f;
    private Vector2 currentPan = Vector2.zero;
    void Awake()
    {
        if (activeInstance != null && activeInstance != this)
        {
            Debug.LogWarning("WorldMapUI duplicate detected. Disabling duplicate instance.");

            // ปิด panel ของตัวซ้ำก่อน เพื่อกันอาการแมพค้างเปิด
            if (mapPanel != null)
            {
                mapPanel.SetActive(false);
            }

            GameObject runtimePanel = GameObject.Find("WorldMapPanelRuntime");
            if (runtimePanel != null)
            {
                runtimePanel.SetActive(false);
            }

            enabled = false;
            return;
        }

        activeInstance = this;
        isOpen = false;
        IsAnyMapOpen = false;

        if (mapPanel != null)
        {
            mapPanel.SetActive(false);
        }
    }

    void Start()
    {
        activeInstance = this;
        IsAnyMapOpen = false;

        if (playerTarget == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTarget = player.transform;
            }
        }
    }

    void InitializeMapUIOnce()
    {
        if (hasInitialized)
        {
            return;
        }

        hasInitialized = true;

        EnsureEventSystem();

        if (mapPanel == null || mapImage == null || mapViewport == null || mapContent == null || playerMarker == null)
        {
            BuildRuntimeMapUI();
        }

        if (mapPanel != null)
        {
            mapPanel.SetActive(false);
        }

        ApplyMapTexture();
        ResetPanZoom();
    }

    void Update()
    {
        if (!hasInitialized)
        {
            InitializeMapUIOnce();
        }
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleMap();
        }

        if (isOpen && Input.GetKeyDown(closeKey))
        {
            CloseMap();
        }

        if (!isOpen)
        {
            if (mapPanel != null && mapPanel.activeSelf)
            {
                mapPanel.SetActive(false);
            }

            return;
        }

        if (playerTarget == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTarget = player.transform;
            }
        }

        UpdatePlayerMarker();

        if (allowPanAndZoom)
        {
            HandleZoom();
            HandlePan();
            ClampPan();
            ApplyPanZoom();
        }
    }

    public void ToggleMap()
    {
        SetMapOpen(!isOpen, true);
    }

    public void OpenMap()
    {
        if (!allowExternalOpenCalls)
        {
            Debug.LogWarning("WorldMapUI: OpenMap() from external caller is blocked. Use M key or enable 'Allow External Open Calls'.");
            return;
        }

        if (isOpen) return;
        SetMapOpen(true, true);
    }

    public void CloseMap()
    {
        if (!isOpen) return;
        SetMapOpen(false, true);
    }

    void SetMapOpen(bool open, bool printLog)
    {
        isOpen = open;
        IsAnyMapOpen = isOpen;

        if (isOpen && mapPanel != null)
        {
            EnsureParentsActive(mapPanel.transform);
        }

        if (mapPanel != null)
        {
            mapPanel.SetActive(isOpen);
        }

        if (isOpen)
        {
            if (pauseGameWhenOpen && Time.timeScale > 0f)
            {
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                changedTimeScaleByMap = true;
            }

            CursorVisibilityManager.RequestShowCursor();
            UpdatePlayerMarker();

            if (printLog)
            {
                Debug.Log("🗺️ เปิดแผนที่");
            }
        }
        else
        {
            if (changedTimeScaleByMap)
            {
                Time.timeScale = previousTimeScale;
                changedTimeScaleByMap = false;
            }

            CursorVisibilityManager.ReleaseShowCursor();

            if (printLog)
            {
                Debug.Log("🗺️ ปิดแผนที่");
            }
        }
    }

    void ApplyMapTexture()
    {
        if (mapImage == null)
        {
            return;
        }

        mapImage.texture = mapTexture;
        mapImage.color = mapTexture != null ? Color.white : new Color(0.18f, 0.22f, 0.28f, 1f);
    }

    void UpdatePlayerMarker()
    {
        if (playerMarker == null || mapContent == null || playerTarget == null)
        {
            return;
        }

        float width = mapContent.rect.width;
        float height = mapContent.rect.height;

        if (width <= 0.1f || height <= 0.1f)
        {
            return;
        }

        float rangeX = Mathf.Max(0.001f, worldMax.x - worldMin.x);
        float rangeY = Mathf.Max(0.001f, worldMax.y - worldMin.y);

        float normalizedX = Mathf.Clamp01((playerTarget.position.x - worldMin.x) / rangeX);
        float normalizedY = Mathf.Clamp01((playerTarget.position.y - worldMin.y) / rangeY);

        float markerX = (normalizedX - 0.5f) * width;
        float markerY = (normalizedY - 0.5f) * height;

        playerMarker.anchoredPosition = new Vector2(markerX, markerY);

        // Keep marker readable while zooming map content.
        float invZoom = currentZoom > 0.001f ? 1f / currentZoom : 1f;
        playerMarker.localScale = new Vector3(invZoom, invZoom, 1f);
    }

    void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) < 0.001f)
        {
            return;
        }

        currentZoom = Mathf.Clamp(currentZoom + scroll * zoomSpeed, zoomMin, zoomMax);
    }

    void HandlePan()
    {
        if (!Input.GetMouseButton(0))
        {
            return;
        }

        Vector2 delta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
        currentPan += delta * (22f * panSensitivity);
    }

    void ClampPan()
    {
        if (mapViewport == null || mapContent == null)
        {
            return;
        }

        float halfExtraX = Mathf.Max(0f, (mapContent.rect.width * currentZoom - mapViewport.rect.width) * 0.5f);
        float halfExtraY = Mathf.Max(0f, (mapContent.rect.height * currentZoom - mapViewport.rect.height) * 0.5f);

        currentPan.x = Mathf.Clamp(currentPan.x, -halfExtraX, halfExtraX);
        currentPan.y = Mathf.Clamp(currentPan.y, -halfExtraY, halfExtraY);
    }

    void ApplyPanZoom()
    {
        if (mapContent == null)
        {
            return;
        }

        mapContent.localScale = new Vector3(currentZoom, currentZoom, 1f);
        mapContent.anchoredPosition = currentPan;
    }

    void ResetPanZoom()
    {
        currentZoom = 1f;
        currentPan = Vector2.zero;
        ApplyPanZoom();
    }

    void BuildRuntimeMapUI()
    {
        GameObject canvasObj = GameObject.Find("WorldMapRuntimeCanvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("WorldMapRuntimeCanvas");

            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 210;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();
        }

        GameObject existingRoot = GameObject.Find("WorldMapPanelRuntime");
        if (existingRoot != null)
        {
            mapPanel = existingRoot;
            mapImage = existingRoot.GetComponentInChildren<RawImage>(true);

            Transform viewportTransform = existingRoot.transform.Find("WorldMapFrame/MapViewport");
            if (viewportTransform != null)
            {
                mapViewport = viewportTransform as RectTransform;
            }

            Transform contentTransform = existingRoot.transform.Find("WorldMapFrame/MapViewport/MapContent");
            if (contentTransform != null)
            {
                mapContent = contentTransform as RectTransform;
            }

            Transform markerTransform = existingRoot.transform.Find("WorldMapFrame/MapViewport/MapContent/PlayerMarker");
            if (markerTransform != null)
            {
                playerMarker = markerTransform as RectTransform;
            }

            mapPanel.SetActive(false);
            return;
        }

        GameObject root = new GameObject("WorldMapPanelRuntime");
        root.transform.SetParent(canvasObj.transform, false);
        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        Image dim = root.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.62f);

        GameObject frame = new GameObject("WorldMapFrame");
        frame.transform.SetParent(root.transform, false);
        RectTransform frameRect = frame.AddComponent<RectTransform>();
        frameRect.anchorMin = new Vector2(0.5f, 0.5f);
        frameRect.anchorMax = new Vector2(0.5f, 0.5f);
        frameRect.pivot = new Vector2(0.5f, 0.5f);
        frameRect.sizeDelta = new Vector2(1200f, 760f);

        Image frameImage = frame.AddComponent<Image>();
        frameImage.color = new Color(0.11f, 0.15f, 0.20f, 0.98f);
        Outline frameOutline = frame.AddComponent<Outline>();
        frameOutline.effectColor = new Color(0.85f, 0.72f, 0.40f, 0.9f);
        frameOutline.effectDistance = new Vector2(3f, -3f);

        CreateLabel(frame.transform, "WORLD MAP", 46, new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(520f, 68f), Color.white);
        CreateLabel(frame.transform, "M / Esc = Close   |   Mouse Wheel = Zoom   |   Drag = Pan", 22, new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(1000f, 42f), new Color(0.85f, 0.88f, 0.93f));

        GameObject viewportObj = new GameObject("MapViewport");
        viewportObj.transform.SetParent(frame.transform, false);
        RectTransform viewportRect = viewportObj.AddComponent<RectTransform>();
        viewportRect.anchorMin = new Vector2(0.5f, 0.5f);
        viewportRect.anchorMax = new Vector2(0.5f, 0.5f);
        viewportRect.pivot = new Vector2(0.5f, 0.5f);
        viewportRect.sizeDelta = new Vector2(1020f, 560f);
        viewportRect.anchoredPosition = new Vector2(0f, -6f);

        Image viewportBg = viewportObj.AddComponent<Image>();
        viewportBg.color = new Color(0.08f, 0.10f, 0.14f, 1f);
        Mask viewportMask = viewportObj.AddComponent<Mask>();
        viewportMask.showMaskGraphic = true;

        GameObject contentObj = new GameObject("MapContent");
        contentObj.transform.SetParent(viewportObj.transform, false);
        RectTransform contentRect = contentObj.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0.5f, 0.5f);
        contentRect.anchorMax = new Vector2(0.5f, 0.5f);
        contentRect.pivot = new Vector2(0.5f, 0.5f);
        contentRect.sizeDelta = new Vector2(1020f, 560f);

        RawImage raw = contentObj.AddComponent<RawImage>();
        raw.color = new Color(0.20f, 0.24f, 0.30f, 1f);

        GameObject markerObj = new GameObject("PlayerMarker");
        markerObj.transform.SetParent(contentObj.transform, false);
        RectTransform markerRect = markerObj.AddComponent<RectTransform>();
        markerRect.sizeDelta = new Vector2(22f, 22f);

        Image marker = markerObj.AddComponent<Image>();
        marker.color = new Color(0.93f, 0.24f, 0.19f, 1f);

        mapPanel = root;
        mapImage = raw;
        mapViewport = viewportRect;
        mapContent = contentRect;
        playerMarker = markerRect;

        ApplyMapTexture();
        ResetPanZoom();

        mapPanel.SetActive(false);
    }

    void CreateLabel(Transform parent, string textValue, int fontSize, Vector2 anchor, Vector2 anchoredPos, Vector2 size, Color textColor)
    {
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(parent, false);

        RectTransform rect = labelObj.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        Text text = labelObj.AddComponent<Text>();
        text.text = textValue;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = textColor;
    }

    void EnsureEventSystem()
    {
        if (EventSystem.current != null)
        {
            return;
        }

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    void OnDisable()
    {
        if (activeInstance == this)
        {
            activeInstance = null;
        }

        if (isOpen)
        {
            SetMapOpen(false, false);
        }

        IsAnyMapOpen = false;
    }

    void OnDestroy()
    {
        if (activeInstance == this)
        {
            activeInstance = null;
        }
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
}
