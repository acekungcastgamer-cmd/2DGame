using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }
    
    [Header("Loading Settings")]
    public bool showLoadingScreen = false;
    public float minimumLoadTime = 0.5f;
    
    private bool isLoading = false;
    
    void Awake()
    {
        // Singleton Pattern
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null); // Ensure this is a root GameObject
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// วาร์ป Player ไปอีก Scene โดยไม่รีเซ็ตสถานะแมพ (โหลดแบบ Additive)
    /// </summary>
    public void WarpToScenePreserveState(string sceneName, string spawnPointName, GameObject playerObject)
    {
        if (isLoading)
        {
            Debug.LogWarning("⚠️ Already loading a scene!");
            return;
        }

        StartCoroutine(WarpToScenePreserveStateAsync(sceneName, spawnPointName, playerObject));
    }

    IEnumerator WarpToScenePreserveStateAsync(string sceneName, string spawnPointName, GameObject playerObject)
    {
        isLoading = true;
        float startTime = Time.realtimeSinceStartup;

        Scene targetScene = SceneManager.GetSceneByName(sceneName);
        if (!targetScene.IsValid() || !targetScene.isLoaded)
        {
            Debug.Log($"📂 Additive loading scene: {sceneName}");
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            targetScene = SceneManager.GetSceneByName(sceneName);
        }

        if (!targetScene.IsValid() || !targetScene.isLoaded)
        {
            Debug.LogError($"❌ Cannot warp: scene '{sceneName}' failed to load.");
            isLoading = false;
            yield break;
        }

        if (playerObject == null)
        {
            playerObject = GameObject.FindGameObjectWithTag("Player");
        }

        CleanupDuplicatePlayersInScene(targetScene, playerObject);

        Transform spawnTransform = FindSpawnPointInScene(targetScene, spawnPointName);
        if (spawnTransform == null)
        {
            Debug.LogWarning($"⚠️ Spawn point '{spawnPointName}' not found in scene '{sceneName}', using current position.");
        }

        if (playerObject != null)
        {
            if (playerObject.scene != targetScene)
            {
                SceneManager.MoveGameObjectToScene(playerObject, targetScene);
            }

            if (spawnTransform != null)
            {
                playerObject.transform.position = spawnTransform.position;
            }
        }
        else
        {
            Debug.LogWarning("⚠️ Player not found for warp.");
        }

        SceneManager.SetActiveScene(targetScene);

        float elapsedTime = Time.realtimeSinceStartup - startTime;
        if (elapsedTime < minimumLoadTime)
        {
            yield return new WaitForSeconds(minimumLoadTime - elapsedTime);
        }

        Debug.Log($"✅ Warped to scene '{sceneName}' (preserve state)");
        isLoading = false;
    }

    Transform FindSpawnPointInScene(Scene targetScene, string spawnPointName)
    {
        GameObject[] roots = targetScene.GetRootGameObjects();

        SpawnPoint fallbackDefault = null;
        foreach (GameObject root in roots)
        {
            SpawnPoint[] spawnPoints = root.GetComponentsInChildren<SpawnPoint>(true);
            foreach (SpawnPoint sp in spawnPoints)
            {
                if (!string.IsNullOrEmpty(spawnPointName) && sp.spawnPointName == spawnPointName)
                {
                    return sp.transform;
                }

                if (fallbackDefault == null && sp.isDefaultSpawn)
                {
                    fallbackDefault = sp;
                }
            }
        }

        return fallbackDefault != null ? fallbackDefault.transform : null;
    }

    void CleanupDuplicatePlayersInScene(Scene targetScene, GameObject keepPlayer)
    {
        GameObject[] roots = targetScene.GetRootGameObjects();
        foreach (GameObject root in roots)
        {
            Player[] players = root.GetComponentsInChildren<Player>(true);
            foreach (Player duplicate in players)
            {
                if (keepPlayer != null && duplicate.gameObject == keepPlayer)
                    continue;

                Destroy(duplicate.gameObject);
            }
        }
    }

    /// <summary>
    /// โหลด Scene ตามชื่อ
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (isLoading)
        {
            Debug.LogWarning("⚠️ Already loading a scene!");
            return;
        }
        
        StartCoroutine(LoadSceneAsync(sceneName));
    }
    
    /// <summary>
    /// โหลด Scene แบบ Async
    /// </summary>
    IEnumerator LoadSceneAsync(string sceneName)
    {
        isLoading = true;
        
        Debug.Log($"📂 Loading scene: {sceneName}");
        
        // รอเวลาขั้นต่ำ (ทำให้ดูธรรมชาติ)
        float startTime = Time.realtimeSinceStartup;
        
        // เริ่มโหลด Scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        
        // รอจนโหลดเสร็จ
        while (!asyncLoad.isDone)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            Debug.Log($"Loading progress: {progress * 100}%");
            yield return null;
        }
        
        // รอให้ครบเวลาขั้นต่ำ
        float elapsedTime = Time.realtimeSinceStartup - startTime;
        if (elapsedTime < minimumLoadTime)
        {
            yield return new WaitForSeconds(minimumLoadTime - elapsedTime);
        }
        
        Debug.Log($"✅ Scene '{sceneName}' loaded!");
        isLoading = false;
    }
    
    /// <summary>
    /// โหลด Scene หลักของเกม
    /// </summary>
    public void LoadGameScene()
    {
        CursorVisibilityManager.ForceGameplayCursorHidden();
        LoadScene("Damo");
    }
    
    /// <summary>
    /// กลับไปหน้า Main Menu
    /// </summary>
    public void LoadMainMenu()
    {
        CursorVisibilityManager.ForceMenuCursorVisible();

        // บันทึกเกมก่อนออก (ถ้าต้องการ)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveGame();
        }
        
        LoadScene("MainMenu");
    }
    
    /// <summary>
    /// Restart Scene ปัจจุบัน
    /// </summary>
    public void RestartCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        LoadScene(currentScene);
    }
}
