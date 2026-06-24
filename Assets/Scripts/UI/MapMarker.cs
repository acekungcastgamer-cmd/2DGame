using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ระบบบอกตำแหน่งจุดสำคัญบนแผนที่
/// Portal, Shop, Checkpoint, Boss, etc.
/// </summary>
public class MapMarker : MonoBehaviour
{
    public enum MarkerType
    {
        Portal,
        Shop,
        Checkpoint,
        Boss,
        Treasure,
        NPC
    }

    [Header("Marker Settings")]
    public MarkerType markerType = MarkerType.Checkpoint;
    public Color markerColor = Color.white;
    public Sprite markerIcon;
    [TextArea]
    public string markerName = "Location";

    void OnDrawGizmos()
    {
        // วาด gizmo ในฉาก editor เพื่อให้เห็นตำแหน่ง
        if (markerColor == Color.white)
        {
            Gizmos.color = GetColorForType(markerType);
        }
        else
        {
            Gizmos.color = markerColor;
        }
        
        Gizmos.DrawSphere(transform.position, 0.5f);
    }

    public Color GetColor()
    {
        return markerColor != Color.white ? markerColor : GetColorForType(markerType);
    }

    static Color GetColorForType(MarkerType type)
    {
        return type switch
        {
            MarkerType.Portal => new Color(0.2f, 0.8f, 1f),      // สีฟ้า
            MarkerType.Shop => new Color(1f, 0.84f, 0f),          // สีทอง
            MarkerType.Checkpoint => new Color(0f, 1f, 0f),       // สีเขียว
            MarkerType.Boss => new Color(1f, 0f, 0f),             // สีแดง
            MarkerType.Treasure => new Color(1f, 0.84f, 0.2f),    // สีส้ม
            MarkerType.NPC => new Color(0.8f, 0.5f, 1f),          // สีม่วง
            _ => Color.white
        };
    }
}

/// <summary>
/// ตัวจัดการ markers บนแผนที่
/// </summary>
public class MapMarkerManager : MonoBehaviour
{
    public static MapMarkerManager Instance { get; private set; }

    private List<MapMarker> allMarkers = new List<MapMarker>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        RefreshMarkers();
    }

    public void RefreshMarkers()
    {
        allMarkers.Clear();
        MapMarker[] markers = FindObjectsByType<MapMarker>(FindObjectsSortMode.None);
        allMarkers.AddRange(markers);
        Debug.Log($"🗺️ Found {allMarkers.Count} map markers");
    }

    public List<MapMarker> GetAllMarkers()
    {
        return allMarkers;
    }

    public List<MapMarker> GetMarkersOfType(MapMarker.MarkerType type)
    {
        List<MapMarker> result = new List<MapMarker>();
        foreach (MapMarker marker in allMarkers)
        {
            if (marker.markerType == type)
            {
                result.Add(marker);
            }
        }
        return result;
    }
}
