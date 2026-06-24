using System.Collections.Generic;
using UnityEngine;

public class DestroyedObjectsRegistry : MonoBehaviour
{
    public static DestroyedObjectsRegistry Instance { get; private set; }
    private static bool hasLoggedAutoFix;

    private readonly HashSet<string> destroyedIds = new HashSet<string>();

    void Awake()
    {
        if (Instance != null)
        {
            if (Instance != this)
            {
                CleanupDuplicate(this);
            }
            return;
        }

        if (!IsDedicatedRegistryHost())
        {
            if (!hasLoggedAutoFix)
            {
                Debug.LogWarning("DestroyedObjectsRegistry: Attached to non-dedicated objects. Creating a dedicated root registry automatically.");
                hasLoggedAutoFix = true;
            }

            EnsureInstance();
            if (Instance != this)
            {
                CleanupDuplicate(this);
            }
            return;
        }

        Instance = this;
        gameObject.name = "DestroyedObjectsRegistry";
        DontDestroyOnLoad(gameObject);
    }

    private bool IsDedicatedRegistryHost()
    {
        if (transform.parent != null)
            return false;

        Component[] components = GetComponents<Component>();
        return components.Length <= 2;
    }

    private static bool IsDedicatedRegistryHost(DestroyedObjectsRegistry registry)
    {
        if (registry == null)
            return false;

        if (registry.transform.parent != null)
            return false;

        Component[] components = registry.GetComponents<Component>();
        return components.Length <= 2;
    }

    private static void CleanupDuplicate(DestroyedObjectsRegistry duplicate)
    {
        if (duplicate == null)
            return;

        if (IsDedicatedRegistryHost(duplicate))
        {
            Destroy(duplicate.gameObject);
            return;
        }

        Destroy(duplicate);
    }

    public static bool IsDestroyed(string uniqueId)
    {
        if (string.IsNullOrEmpty(uniqueId))
            return false;

        EnsureInstance();
        return Instance.destroyedIds.Contains(uniqueId);
    }

    public static void MarkDestroyed(string uniqueId)
    {
        if (string.IsNullOrEmpty(uniqueId))
            return;

        EnsureInstance();
        Instance.destroyedIds.Add(uniqueId);
    }

    public static List<string> GetDestroyedIds()
    {
        EnsureInstance();
        return new List<string>(Instance.destroyedIds);
    }

    public static void SetDestroyedIds(List<string> ids)
    {
        EnsureInstance();
        Instance.destroyedIds.Clear();

        if (ids != null)
        {
            for (int i = 0; i < ids.Count; i++)
            {
                if (!string.IsNullOrEmpty(ids[i]))
                {
                    Instance.destroyedIds.Add(ids[i]);
                }
            }
        }

        ApplyStateToLoadedBreakables();
    }

    public static void ClearAll()
    {
        EnsureInstance();
        Instance.destroyedIds.Clear();
    }

    public static void ApplyStateToLoadedBreakables()
    {
        BreakableObject[] breakables = FindObjectsByType<BreakableObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < breakables.Length; i++)
        {
            breakables[i].RefreshDestroyedState();
        }
    }

    private static void EnsureInstance()
    {
        if (Instance != null)
            return;

        DestroyedObjectsRegistry[] existingAll = FindObjectsByType<DestroyedObjectsRegistry>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (existingAll != null && existingAll.Length > 0)
        {
            DestroyedObjectsRegistry selected = null;
            for (int i = 0; i < existingAll.Length; i++)
            {
                if (IsDedicatedRegistryHost(existingAll[i]))
                {
                    selected = existingAll[i];
                    break;
                }
            }

            if (selected == null)
            {
                selected = existingAll[0];
            }

            Instance = selected;

            // Remove duplicates proactively to avoid repeated Awake warnings on scene reloads.
            for (int i = 0; i < existingAll.Length; i++)
            {
                if (existingAll[i] != null && existingAll[i] != Instance)
                {
                    CleanupDuplicate(existingAll[i]);
                }
            }

            if (!Instance.IsDedicatedRegistryHost())
            {
                DestroyedObjectsRegistry previousInstance = Instance;
                GameObject replacementRegistry = new GameObject("DestroyedObjectsRegistry");
                Instance = replacementRegistry.AddComponent<DestroyedObjectsRegistry>();
                CleanupDuplicate(previousInstance);
            }

            return;
        }

        GameObject go = new GameObject("DestroyedObjectsRegistry");
        Instance = go.AddComponent<DestroyedObjectsRegistry>();
    }
}
