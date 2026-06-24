using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;

/// <summary>
/// จัดการ Save/Load และเชื่อมกับ Player, Inventory
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Auto Save")]
    public bool autoSaveEnabled = true;
    public float autoSaveInterval = 60f; // เซฟอัตโนมัติทุก 60 วินาที

    [Header("Debug Hotkeys")]
    public bool enableDebugSaveLoadHotkeys = false; // F5=Save, F9=Load (ปิดเป็นค่าเริ่มต้น)
    
    private Player player;
    private PlayerHealth playerHealth;
    private Inventory inventory;
    private PlayerSupportItemController supportItemController;
    private float autoSaveTimer = 0f;
    private float playTimeSeconds = 0f;
    
    // Checkpoint data
    private string currentCheckpointName = "";
    private Vector3 currentCheckpointPosition = Vector3.zero;
    
    // Default spawn point (ตำแหน่งเริ่มต้นของ Player)
    private Vector3 defaultSpawnPosition = Vector3.zero;
    private bool hasRecordedSpawn = false;
    
    // Key สำหรับ PlayerPrefs
    private const string LOAD_GAME_KEY = "ShouldLoadGame";
    private const string PORTAL_TRANSITION_KEY = "PortalTransitionLoad";
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null); // Ensure this is a root GameObject
            DontDestroyOnLoad(gameObject);
            
            // ฟัง event เมื่อ Scene โหลดเสร็จ
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    void OnDestroy()
    {
        // ยกเลิกฟัง event
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"🎮 Scene loaded: {scene.name}");
        
        // หา Player components ใหม่ทุกครั้งที่โหลด Scene
        FindPlayerComponents();

        // เล่น BGM ตาม Scene
        if (AudioManager.Instance != null)
        {
            if (scene.name == "MainMenu")
            {
                if (AudioManager.Instance.mainMenuBGM != null)
                    AudioManager.Instance.PlayBGM(AudioManager.Instance.mainMenuBGM);
            }
            else
            {
                if (AudioManager.Instance.gameplayBGM != null)
                    AudioManager.Instance.PlayBGM(AudioManager.Instance.gameplayBGM);
            }
        }
        
        // ถ้าไม่ใช่ MainMenu ให้ตรวจสอบว่าต้องโหลด Save หรือไม่
        if (scene.name != "MainMenu")
        {
            CheckAndLoadGame();
        }
    }
    
    void Start()
    {
        Debug.Log("🎮 GameManager.Start() called (first time only)");
        FindPlayerComponents();
        CheckAndLoadGame();
    }
    
    void CheckAndLoadGame()
    {
        // ตรวจสอบว่าควรโหลดเกมหรือไม่
        int flagValue = PlayerPrefs.GetInt("ShouldLoadGame", 0);
        bool shouldLoad = flagValue == 1;
        bool hasSave = SaveSystem.HasSaveFile();
        
        Debug.Log($"🔍 PlayerPrefs flag value: {flagValue}");
        Debug.Log($"🔍 shouldLoad: {shouldLoad}");
        Debug.Log($"🔍 HasSaveFile: {hasSave}");
        
        // ถ้ามี flag ให้โหลดเกม (จากปุ่ม Continue)
        if (shouldLoad && hasSave)
        {
            Debug.Log("✅ Conditions met! Loading saved game...");
            // รอให้ Player โหลดเสร็จก่อน
            Invoke("LoadGame", 0.2f);
            PlayerPrefs.SetInt("ShouldLoadGame", 0); // Reset flag
            PlayerPrefs.Save();
            Debug.Log("🔄 Flag reset to 0");
        }
        else
        {
            Debug.Log($"❌ Not loading - shouldLoad: {shouldLoad}, hasSave: {hasSave}");
        }
    }
    
    void Update()
    {
        // นับเวลาเล่น
        playTimeSeconds += Time.deltaTime;
        
        // Auto Save
        if (autoSaveEnabled)
        {
            autoSaveTimer += Time.deltaTime;
            if (autoSaveTimer >= autoSaveInterval)
            {
                autoSaveTimer = 0f;
                
                // ตรวจสอบว่ามี Player ก่อน Save
                if (player != null && playerHealth != null && !playerHealth.IsDead())
                {
                    SaveGame();
                    Debug.Log("💾 Auto-saved!");
                }
            }
        }
        
        // กด F5 = Save, F9 = Load (สำหรับทดสอบ)
        if (enableDebugSaveLoadHotkeys)
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                SaveGame();
            }
            
            if (Input.GetKeyDown(KeyCode.F9))
            {
                LoadGame();
            }
        }
    }
    
    void FindPlayerComponents()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.GetComponent<Player>();
            playerHealth = playerObj.GetComponent<PlayerHealth>();
            
            // บันทึกตำแหน่งเริ่มต้น (ครั้งแรกเท่านั้น)
            if (!hasRecordedSpawn)
            {
                defaultSpawnPosition = playerObj.transform.position;
                hasRecordedSpawn = true;
                Debug.Log($"📍 Default spawn point recorded: {defaultSpawnPosition}");
            }
            inventory = playerObj.GetComponent<Inventory>();
            supportItemController = playerObj.GetComponent<PlayerSupportItemController>();
        }
        else
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.name != "MainMenu")
            {
                Debug.LogWarning("⚠️ Player not found! Make sure Player has 'Player' tag.");
            }
        }
    }
    
    /// <summary>
    /// บันทึกเกม
    /// </summary>
    public void SaveGame()
    {
        if (player == null) FindPlayerComponents();
        
        // ตรวจสอบว่ามี Player และยังไม่ตาย
        if (player == null)
        {
            Debug.LogWarning("⚠️ Cannot save: Player not found!");
            return;
        }
        
        if (playerHealth != null && playerHealth.IsDead())
        {
            Debug.LogWarning("⚠️ Cannot save: Player is dead!");
            return;
        }
        
        GameData data = new GameData();
        
        // บันทึกตำแหน่ง Player
        data.playerPosition = new Vector3Data(player.transform.position);
        
        // บันทึก HP
        if (playerHealth != null)
        {
            data.playerHealth = playerHealth.GetCurrentHealth();
            data.playerMaxHealth = playerHealth.maxHealth;
        }
        
        // บันทึก Stamina
        if (player != null)
        {
            data.playerStamina = player.currentStamina;
            data.playerMaxStamina = player.maxStamina;
        }
        
        // บันทึก Inventory
        if (inventory != null)
        {
            data.inventoryItems.Clear();
            var items = inventory.GetItems();
            foreach (var slot in items)
            {
                if (slot.item != null)
                {
                    data.inventoryItems.Add(new ItemSlotData(slot.item.itemName, slot.amount));
                }
            }
        }
        
        // บันทึกเวลาเล่น
        data.playTimeSeconds = (int)playTimeSeconds;

        // บันทึกเงิน
        if (CurrencyManager.Instance != null)
        {
            data.gold = CurrencyManager.Instance.CurrentGold;
        }

        data.souls = SoulCurrencyManager.Instance != null ? SoulCurrencyManager.Instance.CurrentSouls : 0;

        supportItemController = player != null ? player.GetComponent<PlayerSupportItemController>() : null;
        data.damageBlockCharges = supportItemController != null ? supportItemController.GetDamageBlockCharges() : 0;
        data.dimensionalPouchItems.Clear();
        if (supportItemController != null)
        {
            var pouchItems = supportItemController.GetDimensionalPouchItems();
            foreach (var slot in pouchItems)
            {
                if (slot != null && slot.item != null)
                {
                    data.dimensionalPouchItems.Add(new ItemSlotData(slot.item.itemName, slot.amount));
                }
            }
        }
        
        // บันทึก Checkpoint
        data.lastCheckpointName = currentCheckpointName;
        data.lastCheckpointPosition = new Vector3Data(currentCheckpointPosition);
        data.destroyedObjectIds = DestroyedObjectsRegistry.GetDestroyedIds();
        
        SaveSystem.SaveGame(data);
    }
    
    /// <summary>
    /// โหลดเกม
    /// </summary>
    public void LoadGame()
    {
        Debug.Log("🔄 LoadGame() called");
        
        if (!SaveSystem.HasSaveFile())
        {
            Debug.LogWarning("⚠️ No save file found!");
            return;
        }
        
        if (player == null) FindPlayerComponents();
        
        if (player == null)
        {
            Debug.LogError("❌ Cannot load: Player not found!");
            return;
        }
        
        Debug.Log("📂 Loading save data...");
        GameData data = SaveSystem.LoadGame();
        bool isPortalTransition = PlayerPrefs.GetInt(PORTAL_TRANSITION_KEY, 0) == 1;
        
        Debug.Log($"📍 Save data - Position: {data.playerPosition.ToVector3()}, HP: {data.playerHealth}, Checkpoint: {data.lastCheckpointName}");
        
        // โหลดตำแหน่ง Player
        if (player != null)
        {
            if (isPortalTransition)
            {
                Debug.Log("🚪 Portal transition detected - keeping SpawnPoint position.");
            }
            else
            {
                Vector3 loadedPosition = data.playerPosition.ToVector3();
                player.transform.position = loadedPosition;
                Debug.Log($"✅ Player position set to: {loadedPosition}");
            }
        }
        
        // โหลด HP
        if (playerHealth != null)
        {
            playerHealth.maxHealth = data.playerMaxHealth;
            playerHealth.SetHealth(data.playerHealth);
        }
        
        // โหลด Stamina
        if (player != null)
        {
            player.maxStamina = data.playerMaxStamina;
            player.currentStamina = data.playerStamina;
        }
        
        // โหลด Inventory
        if (inventory != null)
        {
            inventory.ClearInventory();
            
            foreach (var itemData in data.inventoryItems)
            {
                Item item = FindItemByName(itemData.itemName);
                if (item != null)
                {
                    for (int i = 0; i < itemData.quantity; i++)
                    {
                        inventory.AddItem(item);
                    }
                }
                else
                {
                    Debug.LogWarning($"⚠️ Item not found: {itemData.itemName}");
                }
            }
        }

        // โหลดเงิน
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.SetGold(data.gold);
        }

        SoulCurrencyManager.Instance.SetSouls(data.souls);

        supportItemController = player != null ? player.GetComponent<PlayerSupportItemController>() : null;
        if (supportItemController != null)
        {
            supportItemController.SetSavedDamageBlockCharges(data.damageBlockCharges);
            supportItemController.GetDimensionalPouchItems().Clear();

            foreach (var itemData in data.dimensionalPouchItems)
            {
                Item item = FindItemByName(itemData.itemName);
                if (item != null)
                {
                    supportItemController.AddItemToPouch(item, itemData.quantity);
                }
            }
        }
        // โหลด Checkpoint
        currentCheckpointName = data.lastCheckpointName;
        currentCheckpointPosition = data.lastCheckpointPosition.ToVector3();
        
        // โหลดเวลาเล่น
        playTimeSeconds = data.playTimeSeconds;

        DestroyedObjectsRegistry.SetDestroyedIds(data.destroyedObjectIds);

        if (isPortalTransition)
        {
            PlayerPrefs.SetInt(PORTAL_TRANSITION_KEY, 0);
            PlayerPrefs.Save();
        }
        
        Debug.Log("✅ Game Loaded Successfully!");
    }

    Item FindItemByName(string itemName)
    {
        if (string.IsNullOrEmpty(itemName)) return null;

        // 1) ลองจาก Resources ตามโครงสร้างเดิมก่อน
        Item item = Resources.Load<Item>($"Items/{itemName}");
        if (item != null) return item;

        // 2) ลองจาก Item ที่โหลดอยู่ในหน่วยความจำแล้ว
        Item[] loadedItems = Resources.FindObjectsOfTypeAll<Item>();
        item = loadedItems.FirstOrDefault(i => i != null && i.itemName == itemName);
        if (item != null) return item;

        // 3) เฉพาะใน Editor: ค้นจาก AssetDatabase โดยตรง
        #if UNITY_EDITOR
        string[] guids = UnityEditor.AssetDatabase.FindAssets($"{itemName} t:Item");
        foreach (string guid in guids)
        {
            string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            Item editorItem = UnityEditor.AssetDatabase.LoadAssetAtPath<Item>(assetPath);
            if (editorItem != null && editorItem.itemName == itemName)
            {
                return editorItem;
            }
        }
        #endif

        return null;
    }
    
    /// <summary>
    /// ตั้งค่า Checkpoint ปัจจุบัน
    /// </summary>
    public void SetCurrentCheckpoint(string checkpointName, Vector3 position)
    {
        currentCheckpointName = checkpointName;
        currentCheckpointPosition = position;
        Debug.Log($"📍 Checkpoint set: {checkpointName} at {position}");
    }
    
    /// <summary>
    /// Respawn ที่ Checkpoint ล่าสุด (เมื่อตาย)
    /// </summary>
    public void RespawnAtCheckpoint()
    {
        if (player == null) FindPlayerComponents();
        
        Vector3 spawnPosition;
        
        // ถ้ามี Checkpoint ใช้ตำแหน่ง Checkpoint, ถ้าไม่มีใช้ตำแหน่งเริ่มต้น
        if (currentCheckpointPosition != Vector3.zero)
        {
            spawnPosition = currentCheckpointPosition;
            Debug.Log($"🔄 Respawning at checkpoint: {currentCheckpointName}");
        }
        else
        {
            spawnPosition = defaultSpawnPosition;
            Debug.Log("⚠️ No checkpoint! Respawning at default spawn point");
        }
        
        // ย้าย Player ไปตำแหน่ง Respawn
        if (player != null)
        {
            player.transform.position = spawnPosition;
        }
        
        // ฟื้น HP เต็ม
        if (playerHealth != null)
        {
            playerHealth.SetHealth(playerHealth.maxHealth);
        }
        
        // ฟื้น Stamina เต็ม
        if (player != null)
        {
            player.currentStamina = player.maxStamina;
        }
        
        // Respawn enemies
        RespawnAllEnemies();
    }
    
    /// <summary>
    /// Respawn ศัตรูทั้งหมด
    /// </summary>
    void RespawnAllEnemies()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Include, FindObjectsSortMode.None); // รวม inactive objects
        int respawnCount = 0;
        
        foreach (Enemy enemy in enemies)
        {
            enemy.Respawn();
            respawnCount++;
        }
        
        Debug.Log($"👾 Respawned {respawnCount} enemies");
    }
    
    /// <summary>
    /// เริ่มเกมใหม่
    /// </summary>
    public void NewGame()
    {
        SaveSystem.DeleteSaveFile();
        DestroyedObjectsRegistry.ClearAll();
        playTimeSeconds = 0f;
        PlayerPrefs.SetInt("ShouldLoadGame", 0); // ไม่ต้องโหลด
        PlayerPrefs.Save();
        
        // Reload scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
        
        Debug.Log("🎮 New Game Started!");
    }
    
    /// <summary>
    /// ตั้งค่าให้โหลดเกมเมื่อเข้า Scene ใหม่
    /// </summary>
    public static void SetShouldLoadGame()
    {
        Debug.Log("🔄 SetShouldLoadGame() called - setting flag to TRUE in PlayerPrefs");
        PlayerPrefs.SetInt("ShouldLoadGame", 1);
        PlayerPrefs.Save();
    }
}
