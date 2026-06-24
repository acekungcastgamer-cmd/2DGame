using UnityEngine;

/// <summary>
/// Centralized cursor visibility/lock controller.
/// - Hide cursor during normal gameplay.
/// - Show cursor while any UI requests it (pause/shop/inventory).
/// </summary>
public static class CursorVisibilityManager
{
    private static int showRequestCount = 0;
    private static bool gameplayCursorHidden = false;

    public static void RequestShowCursor()
    {
        showRequestCount++;
        ApplyState();
    }

    public static void ReleaseShowCursor()
    {
        showRequestCount = Mathf.Max(0, showRequestCount - 1);
        ApplyState();
    }

    public static void ForceGameplayCursorHidden()
    {
        gameplayCursorHidden = true;
        showRequestCount = 0;
        ApplyState();
    }

    public static void ForceMenuCursorVisible()
    {
        gameplayCursorHidden = false;
        showRequestCount = 0;
        ApplyState();
    }

    private static void ApplyState()
    {
        bool shouldShow = !gameplayCursorHidden || showRequestCount > 0;
        Cursor.visible = shouldShow;
        Cursor.lockState = shouldShow ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
