using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Fog of War system - ติดตามพื้นที่ที่เปิดเผย
/// ผู้เล่นเดินผ่านพื้นที่ = พื้นที่นั้นจะเปิดเผยบนแผนที่
/// </summary>
public class FogOfWar : MonoBehaviour
{
    public static FogOfWar Instance { get; private set; }

    [Header("Fog of War Settings")]
    public float revealRadius = 5f;
    public Texture2D fogTexture;
    
    [Header("World Bounds")]
    public Vector2 worldMin = new Vector2(-50f, -20f);
    public Vector2 worldMax = new Vector2(50f, 20f);
    
    private int textureWidth = 512;
    private int textureHeight = 512;
    private Texture2D revealedTexture;
    private Color[] revealedPixels;
    private Transform playerTransform;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        InitializeFogTexture();
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void InitializeFogTexture()
    {
        revealedTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.ARGB32, false);
        revealedPixels = new Color[textureWidth * textureHeight];
        
        // เริ่มต้นเป็นดำ (ไม่เปิดเผย)
        for (int i = 0; i < revealedPixels.Length; i++)
        {
            revealedPixels[i] = Color.black;
        }
        revealedTexture.SetPixels(revealedPixels);
        revealedTexture.Apply();
    }

    void Update()
    {
        if (playerTransform == null)
            return;

        RevealAroundPlayer();
    }

    void RevealAroundPlayer()
    {
        Vector3 playerPos = playerTransform.position;
        float rangeX = worldMax.x - worldMin.x;
        float rangeY = worldMax.y - worldMin.y;

        // แปลง world position เป็น texture coordinates
        float normalizedX = Mathf.Clamp01((playerPos.x - worldMin.x) / rangeX);
        float normalizedY = Mathf.Clamp01((playerPos.y - worldMin.y) / rangeY);

        int texX = Mathf.RoundToInt(normalizedX * (textureWidth - 1));
        int texY = Mathf.RoundToInt(normalizedY * (textureHeight - 1));

        int radiusPixels = Mathf.RoundToInt((revealRadius / Mathf.Max(rangeX, rangeY)) * textureWidth);

        // เปิดเผยพื้นที่รอบผู้เล่น
        for (int x = texX - radiusPixels; x <= texX + radiusPixels; x++)
        {
            for (int y = texY - radiusPixels; y <= texY + radiusPixels; y++)
            {
                if (x >= 0 && x < textureWidth && y >= 0 && y < textureHeight)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(texX, texY));
                    if (dist <= radiusPixels)
                    {
                        int index = y * textureWidth + x;
                        revealedPixels[index] = Color.white; // สีขาว = เปิดเผย
                    }
                }
            }
        }

        revealedTexture.SetPixels(revealedPixels);
        revealedTexture.Apply();
    }

    public Texture2D GetRevealedTexture()
    {
        return revealedTexture;
    }

    public void SetWorldBounds(Vector2 min, Vector2 max)
    {
        worldMin = min;
        worldMax = max;
        InitializeFogTexture();
    }
}
