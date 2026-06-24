using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WarpManager : MonoBehaviour
{
    public static WarpManager Instance { get; private set; }

    [Header("Warp Settings")]
    public float warpCooldown = 1f; // วินาทีก่อนจะวาร์ปได้อีก

    public string LastWarpID { get; private set; } = "";

    private Dictionary<string, WarpPoint> warpPoints = new();
    private bool onCooldown = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Register WarpPoint ทั้งหมดในฉาก
        foreach (var wp in FindObjectsByType<WarpPoint>(FindObjectsSortMode.None))
        {
            RegisterWarpPoint(wp);
        }
    }

    public void RegisterWarpPoint(WarpPoint wp)
    {
        if (!warpPoints.ContainsKey(wp.warpID))
        {
            warpPoints[wp.warpID] = wp;
            Debug.Log($"✅ Registered WarpPoint: {wp.warpID}");
        }
    }

    public WarpPoint GetWarpPoint(string id)
    {
        warpPoints.TryGetValue(id, out var wp);
        return wp;
    }

    public void WarpPlayer(Vector3 targetPos, string fromWarpID)
    {
        if (onCooldown) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("❌ ไม่พบ Player");
            return;
        }

        StartCoroutine(DoWarp(player, targetPos, fromWarpID));
    }

    IEnumerator DoWarp(GameObject player, Vector3 targetPos, string fromWarpID)
    {
        onCooldown = true;
        LastWarpID = fromWarpID;

        // ปิด Input ชั่วคราว (ถ้ามี PlayerController)
        var controller = player.GetComponent<MonoBehaviour>();

        // ย้าย Player
        player.transform.position = targetPos;
        Debug.Log($"🌀 Warped to {targetPos} from {fromWarpID}");

        yield return new WaitForSeconds(warpCooldown);
        onCooldown = false;
    }

}