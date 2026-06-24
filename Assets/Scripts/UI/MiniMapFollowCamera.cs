using UnityEngine;

/// <summary>
/// Follow the player with a top-down orthographic camera for minimap rendering.
/// Attach this to MiniMapCamera.
/// </summary>
public class MiniMapFollowCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Follow")]
    public Vector3 offset = new Vector3(0f, 0f, -10f);
    public float smoothSpeed = 10f;

    void LateUpdate()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                return;
            }
        }

        Vector3 desired = new Vector3(target.position.x, target.position.y, 0f) + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.unscaledDeltaTime);
    }
}
