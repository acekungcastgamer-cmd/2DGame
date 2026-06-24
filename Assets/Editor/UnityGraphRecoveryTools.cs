using System.IO;
using UnityEditor;
using UnityEngine;

public static class UnityGraphRecoveryTools
{
    [MenuItem("Tools/Validation/Clear Graph Cache (Fix Edge WakeUp)")]
    public static void ClearGraphCache()
    {
        bool confirmed = EditorUtility.DisplayDialog(
            "Clear Graph Cache",
            "This will delete editor cache/layout folders that often cause UnityEditor.Graphs Edge.WakeUp null errors. Unity should be restarted after cleanup. Continue?",
            "Clear Cache",
            "Cancel"
        );

        if (!confirmed)
        {
            return;
        }

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;

        int removed = 0;
        int failed = 0;

        TryDeleteDirectory(Path.Combine(projectRoot, "Library", "StateCache"), ref removed, ref failed);
        TryDeleteDirectory(Path.Combine(projectRoot, "Library", "UIElements"), ref removed, ref failed);
        TryDeleteDirectory(Path.Combine(projectRoot, "Library", "Search"), ref removed, ref failed);
        TryDeleteDirectory(Path.Combine(projectRoot, "UserSettings", "Layouts"), ref removed, ref failed);

        // Recreate layout folder to avoid edge cases where Unity expects it.
        string layoutFolder = Path.Combine(projectRoot, "UserSettings", "Layouts");
        if (!Directory.Exists(layoutFolder))
        {
            Directory.CreateDirectory(layoutFolder);
        }

        AssetDatabase.Refresh();

        string result = $"Graph cache cleanup finished. Removed: {removed}, Failed: {failed}.\n\nPlease close and reopen Unity.";
        if (failed > 0)
        {
            Debug.LogWarning("[Graph Recovery] " + result);
            EditorUtility.DisplayDialog("Graph Cache Cleanup", result, "OK");
        }
        else
        {
            Debug.Log("[Graph Recovery] " + result);
            EditorUtility.DisplayDialog("Graph Cache Cleanup", result, "OK");
        }
    }

    private static void TryDeleteDirectory(string path, ref int removed, ref int failed)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
                removed++;
                Debug.Log("[Graph Recovery] Removed: " + path);
            }
        }
        catch (System.Exception ex)
        {
            failed++;
            Debug.LogWarning("[Graph Recovery] Failed to remove: " + path + "\n" + ex.Message);
        }
    }
}
