using UnityEngine;

/// <summary>
/// Show/hide minimap panel based on game UI states.
/// Attach to minimap panel root.
/// </summary>
public class MiniMapVisibilityController : MonoBehaviour
{
    public GameObject miniMapRoot;
    public bool hideWhenBigMapOpen = true;
    public bool hideWhenInventoryOpen = true;

    void Awake()
    {
        if (miniMapRoot == null)
        {
            miniMapRoot = gameObject;
        }
    }

    void Update()
    {
        bool shouldHide = false;

        if (hideWhenBigMapOpen && SimpleWorldMapUI.IsMapOpen)
        {
            shouldHide = true;
        }

        if (hideWhenInventoryOpen && InventoryUI.IsAnyInventoryOpen)
        {
            shouldHide = true;
        }

        if (miniMapRoot != null)
        {
            miniMapRoot.SetActive(!shouldHide);
        }
    }
}
