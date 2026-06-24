using UnityEngine;

/// <summary>
/// Camera Controller ด้วย Smooth Follow, Boundaries, Look-Ahead
/// รองรับ Camera Shake และ Zoom Control
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("เป้าหมายที่กล้องจะติดตาม (Player)")]
    public Transform target;
    
    [Header("Follow Settings")]
    [Tooltip("ระยะห่างจากเป้าหมาย (X, Y, Z)")]
    public Vector3 offset = new Vector3(0, 2, -10);
    
    [Tooltip("ความเร็วการติดตาม (ยิ่งสูงยิ่งไวขึ้น)")]
    [Range(0.1f, 20f)]
    public float followSpeed = 5f;
    
    [Tooltip("ใช้ Smooth Damping แทน Lerp")]
    public bool useSmoothDamp = false;

    [Tooltip("ทำให้ตำแหน่งเป้าหมายนิ่งขึ้นก่อนคำนวณกล้อง (ลด jitter เพิ่มเติม)")]
    public bool smoothTargetPosition = true;

    [Tooltip("เวลาในการ smooth ตำแหน่งเป้าหมาย (ค่าน้อย = ตอบสนองไว)")]
    [Range(0f, 0.3f)]
    public float targetPositionSmoothTime = 0.05f;

    [Header("Stability")]
    [Tooltip("เปิด interpolation ให้ Rigidbody2D ของเป้าหมายอัตโนมัติ (ลด jitter จาก physics step)")]
    public bool autoEnableTargetInterpolation = true;

    [Tooltip("ใช้ Dead Zone เพื่อลดการขยับกล้องจุกจิก")]
    public bool useDeadZone = true;

    [Tooltip("ระยะ Dead Zone (X,Y)")]
    public Vector2 deadZoneSize = new Vector2(0.35f, 0.2f);

    [Tooltip("ตัดการขยับเล็กมาก ๆ ของกล้อง")]
    public bool suppressMicroMovement = false;

    [Tooltip("ระยะขยับขั้นต่ำก่อนให้กล้องเลื่อน")]
    [Range(0f, 0.2f)]
    public float minMovementThreshold = 0.005f;
    
    [Header("Look Ahead")]
    [Tooltip("เปิดใช้งาน Look Ahead (กล้องขยับไปข้างหน้าตามทิศทาง)")]
    public bool enableLookAhead = true;
    
    [Tooltip("ระยะ Look Ahead สูงสุด")]
    public float lookAheadDistance = 2f;
    
    [Tooltip("ความเร็วการเคลื่อนที่ Look Ahead")]
    [Range(0.1f, 10f)]
    public float lookAheadSpeed = 3f;

    [Tooltip("ความเร็วขั้นต่ำก่อนเริ่ม Look Ahead จากการเคลื่อนที่")]
    [Range(0f, 2f)]
    public float lookAheadVelocityThreshold = 0.08f;

    [Tooltip("ความเร็วการกลับสู่กึ่งกลางของ Look Ahead ตอนหยุดเดิน")]
    [Range(0.1f, 10f)]
    public float lookAheadReturnSpeed = 5f;

    [Header("Fall Assist")]
    [Tooltip("ให้กล้องมองลงและตามแนวตั้งเร็วขึ้นขณะผู้เล่นกำลังตก")]
    public bool enableFallCatchUp = true;

    [Tooltip("เริ่มทำงานเมื่อความเร็วตก (Y) ต่ำกว่าค่านี้")]
    public float fallVelocityThreshold = -1.5f;

    [Tooltip("ระยะมองลงสูงสุดระหว่างตก")]
    [Range(0f, 6f)]
    public float fallLookDownDistance = 2f;

    [Tooltip("ความเร็วการมองลงขณะตก")]
    [Range(0.1f, 30f)]
    public float fallLookDownSpeed = 12f;

    [Tooltip("ความเร็วการคืนมุมกล้องเมื่อหยุดตก")]
    [Range(0.1f, 30f)]
    public float fallReturnSpeed = 7f;

    [Tooltip("โบนัสความเร็วตามแกน Y ขณะตก")]
    [Range(0f, 30f)]
    public float fallVerticalFollowSpeedBonus = 6f;

    [Header("Wall Side Pan")]
    [Tooltip("เลื่อนกล้องออกจากกำแพงเมื่อผู้เล่นอยู่ใกล้หรือติดกำแพง")]
    public bool enableWallSidePan = true;

    [Tooltip("เลเยอร์ที่ถือว่าเป็นกำแพง (ตั้ง Layer ชื่อ Wall แล้วเลือกที่นี่)")]
    public LayerMask wallPanLayers = ~0;

    [Tooltip("ระยะ Raycast ตรวจหากำแพงด้านข้างผู้เล่น")]
    [Range(0.1f, 5f)]
    public float wallPanCheckDistance = 1.5f;

    [Tooltip("ระยะสูงสุดที่กล้องแพนออกจากกำแพง")]
    [Range(0f, 6f)]
    public float wallPanMaxOffset = 2.5f;

    [Tooltip("ความเร็วการแพนออกเมื่อเข้าหากำแพง")]
    [Range(0.1f, 20f)]
    public float wallPanInSpeed = 5f;

    [Tooltip("ความเร็วการคืนกล้องเมื่อห่างจากกำแพง")]
    [Range(0.1f, 20f)]
    public float wallPanReturnSpeed = 3.5f;

    [Header("Wall Hit Recoil")]
    [Tooltip("ให้กล้องล้อนไปด้านหลังเล็กน้อยเมื่อผู้เล่นพุ่งชนกำแพง")]
    public bool enableWallHitRecoil = true;

    [Tooltip("เลเยอร์ที่ถือว่าเป็นกำแพง")]
    public LayerMask wallHitLayers = ~0;

    [Tooltip("ระยะตรวจจับกำแพงด้านหน้าผู้เล่น")]
    [Range(0.05f, 1f)]
    public float wallCheckDistance = 0.2f;

    [Tooltip("ความเร็วแนวนอนก่อนชนกำแพงที่ถือว่าเป็นการกระแทก")]
    [Range(0f, 20f)]
    public float wallHitImpactSpeed = 1.2f;

    [Tooltip("ความเร็วแนวนอนต่ำสุดที่ถือว่าหยุดติดกำแพงแล้ว")]
    [Range(0f, 2f)]
    public float wallHitStopSpeed = 0.05f;

    [Tooltip("ระยะที่กล้องล้อนไปด้านหลังเมื่อชน")]
    [Range(0f, 1f)]
    public float wallHitRecoilDistance = 0.28f;

    [Tooltip("เวลาค้างตำแหน่ง recoil สั้น ๆ เพื่อให้เห็นเอฟเฟกต์")]
    [Range(0f, 0.2f)]
    public float wallHitRecoilHoldTime = 0.06f;

    [Tooltip("คูลดาวน์กันการเด้งซ้ำรัว ๆ ขณะถูผนัง")]
    [Range(0f, 0.5f)]
    public float wallHitRecoilCooldown = 0.15f;

    [Tooltip("ความเร็วการดีดถอยหลัง")]
    [Range(0.1f, 30f)]
    public float wallHitRecoilInSpeed = 18f;

    [Tooltip("ความเร็วการคืนตำแหน่งหลังดีด")]
    [Range(0.1f, 30f)]
    public float wallHitRecoilOutSpeed = 10f;
    
    private float currentLookAheadX = 0f;
    private Vector3 smoothDampVelocity;
    private Vector3 smoothedTargetPosition;
    private Vector3 targetPositionVelocity;
    private bool hasSmoothedTargetPosition = false;
    private float wallHitRecoilOffsetX = 0f;
    private float wallHitRecoilTargetX = 0f;
    private float wallHitRecoilHoldUntil = -1f;
    private float nextWallHitRecoilTime = 0f;
    private float previousHorizontalSpeed = 0f;
    private float lastMoveDirectionX = 1f;
    
    [Header("Boundaries")]
    [Tooltip("จำกัดขอบเขตกล้อง")]
    public bool useBoundaries = false;
    
    public float minX = -100f;
    public float maxX = 100f;
    public float minY = -100f;
    public float maxY = 100f;

    [Header("Boundary Feel")]
    [Tooltip("เพิ่มแรงยุบ-คืนตัวเล็ก ๆ ตอนกล้องชนขอบเขต")]
    public bool enableBoundarySpring = true;

    [Tooltip("ระยะดันกล้องเข้าด้านในตอนพยายามชนขอบ")]
    [Range(0f, 0.5f)]
    public float boundarySpringDistance = 0.12f;

    [Tooltip("ความเร็วการยุบตัวเมื่อชนขอบ")]
    [Range(0.1f, 20f)]
    public float boundarySpringInSpeed = 10f;

    [Tooltip("ความเร็วการคืนตัวเมื่อหลุดจากขอบ")]
    [Range(0.1f, 20f)]
    public float boundarySpringOutSpeed = 7f;

    [Tooltip("ระยะเผื่อก่อนถือว่าพยายามชนขอบ")]
    [Range(0f, 0.5f)]
    public float boundaryPushThreshold = 0.01f;
    
    [Header("Shake Effect")]
    private Vector3 shakeOffset = Vector3.zero;
    private float shakeTimer = 0f;
    private float shakeMagnitude = 0f;
    
    [Header("Zoom")]
    [Tooltip("ขนาดกล้องเริ่มต้น (Orthographic Size)")]
    public float defaultZoom = 5f;
    private Camera cam;
    private float targetZoom;
    
    [Header("Debug")]
    public bool showDebugInfo = false;

    [Header("Compatibility")]
    [Tooltip("ปิด CinemachineBrain อัตโนมัติเมื่อใช้ CameraController เพื่อลดการแย่งควบคุมกล้อง")]
    public bool disableCinemachineBrainOnStart = true;

    private bool hasWarnedInvalidBounds = false;
    private float nextTargetSearchTime = 0f;
    private Vector2 boundarySpringOffset = Vector2.zero;
    private float currentFallOffsetY = 0f;
    
    void Start()
    {
        if (disableCinemachineBrainOnStart)
        {
            DisableCinemachineBrainIfPresent();
        }

        TryFindTargetImmediate();

        if (autoEnableTargetInterpolation)
        {
            TryEnableTargetInterpolation();
        }
        
        // Get camera component
        cam = GetComponent<Camera>();
        if (cam != null && cam.orthographic)
        {
            targetZoom = defaultZoom;
            cam.orthographicSize = defaultZoom;
        }
    }
    
    void LateUpdate()
    {
        if (!IsTargetUsable(target))
        {
            target = null;
        }

        if (target == null)
        {
            ResetWallHitRecoilState();
            TryFindTargetRuntime();
            return;
        }

        Vector3 rawTargetPosition = target.position;
        if (smoothTargetPosition)
        {
            if (!hasSmoothedTargetPosition)
            {
                smoothedTargetPosition = rawTargetPosition;
                hasSmoothedTargetPosition = true;
            }

            smoothedTargetPosition = Vector3.SmoothDamp(
                smoothedTargetPosition,
                rawTargetPosition,
                ref targetPositionVelocity,
                targetPositionSmoothTime,
                Mathf.Infinity,
                Time.deltaTime
            );
        }
        else
        {
            smoothedTargetPosition = rawTargetPosition;
            hasSmoothedTargetPosition = true;
        }
        
        // คำนวณตำแหน่งเป้าหมาย
        Vector3 desiredPosition = smoothedTargetPosition + offset;
        Rigidbody2D targetRb = target.GetComponent<Rigidbody2D>();
        
        // เพิ่ม Look Ahead
        if (enableLookAhead)
        {
            SpriteRenderer playerSprite = target.GetComponent<SpriteRenderer>();
            Rigidbody2D rb = targetRb;
            float targetLookAhead = 0f;
            bool hasMovement = false;
            
            if (rb != null && Mathf.Abs(rb.linearVelocity.x) > lookAheadVelocityThreshold)
            {
                hasMovement = true;
                targetLookAhead = Mathf.Sign(rb.linearVelocity.x) * lookAheadDistance;
            }
            else if (playerSprite != null)
            {
                // มี Sprite แต่หยุดแล้ว: คืน look-ahead เข้ากลางเพื่อลดอาการค้างและสะดุด
                hasMovement = false;
            }
            
            // ตอนเดินใช้ความเร็วปกติ ตอนหยุดใช้ความเร็วคืนศูนย์
            float activeLookAheadSpeed = hasMovement ? lookAheadSpeed : lookAheadReturnSpeed;
            float lookAheadLerp = 1f - Mathf.Exp(-activeLookAheadSpeed * Time.deltaTime);
            currentLookAheadX = Mathf.Lerp(currentLookAheadX, targetLookAhead, lookAheadLerp);
            if (Mathf.Abs(currentLookAheadX) < 0.01f)
            {
                currentLookAheadX = 0f;
            }
            desiredPosition.x += currentLookAheadX;
        }

        if (enableFallCatchUp)
        {
            float targetFallOffsetY = 0f;
            bool isFallingFast = false;

            if (targetRb != null)
            {
                float velocityY = targetRb.linearVelocity.y;
                if (velocityY <= fallVelocityThreshold)
                {
                    isFallingFast = true;
                    float thresholdAbs = Mathf.Max(0.01f, Mathf.Abs(fallVelocityThreshold));
                    float extraFallSpeed = Mathf.Max(0f, -velocityY - thresholdAbs);
                    float normalized = Mathf.Clamp01(extraFallSpeed / (thresholdAbs * 3f));
                    targetFallOffsetY = -Mathf.Lerp(0f, fallLookDownDistance, normalized);
                }
            }

            float fallOffsetSpeed = isFallingFast ? fallLookDownSpeed : fallReturnSpeed;
            float fallOffsetLerp = 1f - Mathf.Exp(-fallOffsetSpeed * Time.deltaTime);
            currentFallOffsetY = Mathf.Lerp(currentFallOffsetY, targetFallOffsetY, fallOffsetLerp);

            if (Mathf.Abs(currentFallOffsetY) < 0.01f)
            {
                currentFallOffsetY = 0f;
            }

            desiredPosition.y += currentFallOffsetY;
        }
        else
        {
            currentFallOffsetY = 0f;
        }

        desiredPosition.x += UpdateWallHitRecoil();
        ApplyWallClamp(ref desiredPosition);

        // Dead Zone: ถ้าอยู่ในโซนนี้ให้กล้องนิ่ง
        if (useDeadZone)
        {
            desiredPosition.x = ApplySoftDeadZone(desiredPosition.x, transform.position.x, deadZoneSize.x);
            desiredPosition.y = ApplySoftDeadZone(desiredPosition.y, transform.position.y, deadZoneSize.y);
        }
        
        // Smooth Follow
        Vector3 smoothedPosition;
        if (useSmoothDamp)
        {
            smoothedPosition = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref smoothDampVelocity,
                1f / followSpeed
            );
        }
        else
        {
            float lerpFactor = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            smoothedPosition = Vector3.Lerp(
                transform.position,
                desiredPosition,
                lerpFactor
            );

            // เร่งการตามแกน Y ตอนตก เพื่อให้เห็นพื้นเร็วขึ้น
            if (enableFallCatchUp && targetRb != null && targetRb.linearVelocity.y <= fallVelocityThreshold)
            {
                float fastYFollowSpeed = followSpeed + fallVerticalFollowSpeedBonus;
                float fastYLerp = 1f - Mathf.Exp(-fastYFollowSpeed * Time.deltaTime);
                smoothedPosition.y = Mathf.Lerp(transform.position.y, desiredPosition.y, fastYLerp);
            }
        }

        if (suppressMicroMovement)
        {
            if (Mathf.Abs(smoothedPosition.x - transform.position.x) < minMovementThreshold)
                smoothedPosition.x = transform.position.x;

            if (Mathf.Abs(smoothedPosition.y - transform.position.y) < minMovementThreshold)
                smoothedPosition.y = transform.position.y;
        }
        
        // Apply boundaries
        if (useBoundaries)
        {
            float safeMinX = Mathf.Min(minX, maxX);
            float safeMaxX = Mathf.Max(minX, maxX);
            float safeMinY = Mathf.Min(minY, maxY);
            float safeMaxY = Mathf.Max(minY, maxY);

            if ((safeMaxX - safeMinX) < 0.001f || (safeMaxY - safeMinY) < 0.001f)
            {
                if (!hasWarnedInvalidBounds)
                {
                    Debug.LogWarning("⚠️ CameraController: Camera boundaries are too small, camera movement may be locked. Check map bounds or reduce zoom.");
                    hasWarnedInvalidBounds = true;
                }
            }
            else
            {
                hasWarnedInvalidBounds = false;
            }

            float clampedX = Mathf.Clamp(smoothedPosition.x, safeMinX, safeMaxX);
            float clampedY = Mathf.Clamp(smoothedPosition.y, safeMinY, safeMaxY);

            if (enableBoundarySpring)
            {
                float targetSpringX = 0f;
                float targetSpringY = 0f;

                if (desiredPosition.x > safeMaxX + boundaryPushThreshold)
                    targetSpringX = -boundarySpringDistance;
                else if (desiredPosition.x < safeMinX - boundaryPushThreshold)
                    targetSpringX = boundarySpringDistance;

                if (desiredPosition.y > safeMaxY + boundaryPushThreshold)
                    targetSpringY = -boundarySpringDistance;
                else if (desiredPosition.y < safeMinY - boundaryPushThreshold)
                    targetSpringY = boundarySpringDistance;

                float springSpeedX = Mathf.Abs(targetSpringX) > 0.0001f ? boundarySpringInSpeed : boundarySpringOutSpeed;
                float springSpeedY = Mathf.Abs(targetSpringY) > 0.0001f ? boundarySpringInSpeed : boundarySpringOutSpeed;

                float springLerpX = 1f - Mathf.Exp(-springSpeedX * Time.deltaTime);
                float springLerpY = 1f - Mathf.Exp(-springSpeedY * Time.deltaTime);

                boundarySpringOffset.x = Mathf.Lerp(boundarySpringOffset.x, targetSpringX, springLerpX);
                boundarySpringOffset.y = Mathf.Lerp(boundarySpringOffset.y, targetSpringY, springLerpY);

                clampedX += boundarySpringOffset.x;
                clampedY += boundarySpringOffset.y;
            }
            else
            {
                boundarySpringOffset = Vector2.zero;
            }

            smoothedPosition.x = Mathf.Clamp(clampedX, safeMinX, safeMaxX);
            smoothedPosition.y = Mathf.Clamp(clampedY, safeMinY, safeMaxY);
        }
        else
        {
            boundarySpringOffset = Vector2.zero;
        }
        
        // Apply shake offset
        UpdateShake();
        smoothedPosition += shakeOffset;
        
        // Apply position
        transform.position = smoothedPosition;
        
        // Apply zoom
        UpdateZoom();
    }

    void TryFindTargetImmediate()
    {
        if (target != null)
            return;

        Transform foundTarget = FindBestPlayerTarget();
        if (foundTarget != null)
        {
            target = foundTarget;
            Debug.Log("📷 CameraController: Auto-found Player target");
        }
        else
        {
            Debug.LogWarning("⚠️ CameraController: No target found! Please assign target or tag Player with 'Player' tag.");
        }
    }

    void TryFindTargetRuntime()
    {
        if (Time.unscaledTime < nextTargetSearchTime)
            return;

        nextTargetSearchTime = Time.unscaledTime + 0.5f;

        Transform foundTarget = FindBestPlayerTarget();
        if (foundTarget == null)
            return;

        target = foundTarget;
        hasSmoothedTargetPosition = false;
        targetPositionVelocity = Vector3.zero;
        ResetWallHitRecoilState();
        Debug.Log("📷 CameraController: Reconnected Player target at runtime");

        if (autoEnableTargetInterpolation)
        {
            TryEnableTargetInterpolation();
        }
    }

    Transform FindBestPlayerTarget()
    {
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null && players[i].isActiveAndEnabled)
            {
                return players[i].transform;
            }
        }

        GameObject taggedPlayer = GameObject.FindGameObjectWithTag("Player");
        if (taggedPlayer != null && taggedPlayer.activeInHierarchy)
        {
            return taggedPlayer.transform;
        }

        PlayerHealth[] playerHealths = FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None);
        for (int i = 0; i < playerHealths.Length; i++)
        {
            if (playerHealths[i] != null && playerHealths[i].isActiveAndEnabled)
            {
                return playerHealths[i].transform;
            }
        }

        return null;
    }

    bool IsTargetUsable(Transform candidate)
    {
        if (candidate == null)
            return false;

        return candidate.gameObject.activeInHierarchy;
    }

    float ApplySoftDeadZone(float desiredAxis, float currentAxis, float deadZone)
    {
        if (deadZone <= 0f)
            return desiredAxis;

        float delta = desiredAxis - currentAxis;
        float absDelta = Mathf.Abs(delta);

        if (absDelta <= deadZone)
            return currentAxis;

        // Move by overflow outside dead zone to avoid abrupt starts/stops.
        float overflow = absDelta - deadZone;
        return currentAxis + Mathf.Sign(delta) * overflow;
    }

    float UpdateWallHitRecoil()
    {
        if (!enableWallHitRecoil || target == null)
        {
            wallHitRecoilTargetX = 0f;
            float releaseLerp = 1f - Mathf.Exp(-wallHitRecoilOutSpeed * Time.deltaTime);
            wallHitRecoilOffsetX = Mathf.Lerp(wallHitRecoilOffsetX, 0f, releaseLerp);
            return wallHitRecoilOffsetX;
        }

        Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            wallHitRecoilTargetX = 0f;
            wallHitRecoilOffsetX = 0f;
            return 0f;
        }

        float currentHorizontalSpeed = Mathf.Abs(rb.linearVelocity.x);
        if (currentHorizontalSpeed > wallHitStopSpeed)
        {
            lastMoveDirectionX = Mathf.Sign(rb.linearVelocity.x);
        }

        float probeDirection = Mathf.Abs(lastMoveDirectionX) > 0.001f ? Mathf.Sign(lastMoveDirectionX) : 1f;
        bool wallAhead = IsWallAhead(probeDirection);

        bool impactBySpeedDrop = previousHorizontalSpeed >= wallHitImpactSpeed && currentHorizontalSpeed <= wallHitStopSpeed;
        if (wallAhead && impactBySpeedDrop && Time.time >= nextWallHitRecoilTime)
        {
            wallHitRecoilTargetX = -probeDirection * wallHitRecoilDistance;
            wallHitRecoilHoldUntil = Time.time + wallHitRecoilHoldTime;
            nextWallHitRecoilTime = Time.time + wallHitRecoilCooldown;
        }

        if (Time.time > wallHitRecoilHoldUntil)
        {
            wallHitRecoilTargetX = 0f;
        }

        float blendSpeed = Mathf.Abs(wallHitRecoilTargetX) > Mathf.Abs(wallHitRecoilOffsetX) + 0.0001f
            ? wallHitRecoilInSpeed
            : wallHitRecoilOutSpeed;
        float recoilLerp = 1f - Mathf.Exp(-blendSpeed * Time.deltaTime);
        wallHitRecoilOffsetX = Mathf.Lerp(wallHitRecoilOffsetX, wallHitRecoilTargetX, recoilLerp);

        if (Mathf.Abs(wallHitRecoilOffsetX) < 0.0005f && Mathf.Abs(wallHitRecoilTargetX) < 0.0005f)
        {
            wallHitRecoilOffsetX = 0f;
        }

        previousHorizontalSpeed = currentHorizontalSpeed;
        return wallHitRecoilOffsetX;
    }

    bool IsWallAhead(float directionX)
    {
        Vector2 direction = new Vector2(Mathf.Sign(directionX), 0f);
        Vector2 origin = target != null ? (Vector2)target.position : Vector2.zero;

        Collider2D targetCollider = target != null ? target.GetComponent<Collider2D>() : null;
        if (targetCollider != null)
        {
            origin = targetCollider.bounds.center;
        }

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, wallCheckDistance, wallHitLayers);
        return hit.collider != null && hit.collider.transform != target;
    }

    /// <summary>
    /// คืนค่า offset X ที่จะแพนกล้องออกจากกำแพง
    /// เมื่อผู้เล่นอยู่ติดกำแพง (Wall layer) จะแพนกล้องไปฝั่งตรงข้าม
    /// เพื่อไม่ให้กล้องหรือมุมมองทะลุกำแพง
    /// </summary>
    float UpdateWallSidePan()
    {
        // ใช้ชื่อเดิมไว้เผื่อ: redirect ไป ApplyWallClamp
        return 0f;
    }

    /// <summary>
    /// Clamp ตำแหน่งกล้องไม่ให้ edge ข้ามผ่าน Wall layer
    /// - Cast raycast จากขอบนอกของ player collider (ป้องกัน origin อยู่ใน collider)
    /// - Hard-clamp desiredPos เพื่อให้ smooth follow loop ค่อย ๆ เลื่อนกล้องเอง
    /// </summary>
    void ApplyWallClamp(ref Vector3 desiredPos)
    {
        if (!enableWallSidePan || target == null || cam == null) return;

        float halfWidth = cam.orthographicSize * cam.aspect;
        // ตรวจในรัศมี halfWidth + margin เพื่อรู้ก่อนที่ edge จะข้ามกำแพง
        float checkDist = halfWidth + wallPanCheckDistance;

        Collider2D col = target.GetComponent<Collider2D>();
        Vector2 center = col != null ? (Vector2)col.bounds.center : (Vector2)target.position;
        // ขยับ origin ออกนอกขอบ collider เพื่อไม่ให้ raycast เริ่มอยู่ใน collider
        float extentX  = col != null ? col.bounds.extents.x + 0.05f : 0.35f;
        float castDist = Mathf.Max(checkDist - extentX, 0.1f);

        Vector2 rightOrigin = new Vector2(center.x + extentX, center.y);
        Vector2 leftOrigin  = new Vector2(center.x - extentX, center.y);

        RaycastHit2D hitRight = Physics2D.Raycast(rightOrigin, Vector2.right, castDist, wallPanLayers);
        RaycastHit2D hitLeft  = Physics2D.Raycast(leftOrigin,  Vector2.left,  castDist, wallPanLayers);

        // ขวา: ห้ามให้ right edge กล้อง (desiredPos.x + halfWidth) ข้ามกำแพง
        if (hitRight.collider != null)
        {
            float maxCamX = hitRight.point.x - halfWidth;
            if (desiredPos.x > maxCamX)
                desiredPos.x = maxCamX;
        }

        // ซ้าย: ห้ามให้ left edge กล้อง (desiredPos.x - halfWidth) ข้ามกำแพง
        if (hitLeft.collider != null)
        {
            float minCamX = hitLeft.point.x + halfWidth;
            if (desiredPos.x < minCamX)
                desiredPos.x = minCamX;
        }
    }

    void ResetWallHitRecoilState()
    {
        wallHitRecoilOffsetX = 0f;
        wallHitRecoilTargetX = 0f;
        wallHitRecoilHoldUntil = -1f;
        nextWallHitRecoilTime = 0f;
        previousHorizontalSpeed = 0f;
        lastMoveDirectionX = 1f;
    }

    void DisableCinemachineBrainIfPresent()
    {
        Component component = GetComponent("CinemachineBrain");
        Behaviour behaviour = component as Behaviour;
        if (behaviour != null && behaviour.enabled)
        {
            behaviour.enabled = false;
            Debug.Log("📷 CameraController: Disabled CinemachineBrain to avoid camera control conflicts.");
        }
    }

    void TryEnableTargetInterpolation()
    {
        if (target == null)
            return;

        Rigidbody2D targetRb = target.GetComponent<Rigidbody2D>();
        if (targetRb != null && targetRb.interpolation == RigidbodyInterpolation2D.None)
        {
            targetRb.interpolation = RigidbodyInterpolation2D.Interpolate;
            Debug.Log("📷 CameraController: Enabled Rigidbody2D interpolation on target");
        }
    }
    
    #region Shake
    
    /// <summary>
    /// สั่นกล้อง
    /// </summary>
    /// <param name="duration">ระยะเวลา (วินาที)</param>
    /// <param name="magnitude">ความแรง</param>
    public void Shake(float duration, float magnitude)
    {
        shakeTimer = duration;
        shakeMagnitude = magnitude;
        Debug.Log($"📷 Camera shake: {magnitude} for {duration}s");
    }
    
    void UpdateShake()
    {
        if (shakeTimer > 0)
        {
            // Random offset
            shakeOffset = new Vector3(
                Random.Range(-1f, 1f) * shakeMagnitude,
                Random.Range(-1f, 1f) * shakeMagnitude,
                0f
            );
            
            shakeTimer -= Time.deltaTime;
        }
        else
        {
            shakeOffset = Vector3.zero;
        }
    }
    
    #endregion
    
    #region Zoom
    
    /// <summary>
    /// ตั้งค่า Zoom (Orthographic Size)
    /// </summary>
    public void SetZoom(float zoom, float speed = 5f)
    {
        if (cam != null && cam.orthographic)
        {
            targetZoom = zoom;
        }
    }
    
    /// <summary>
    /// รีเซ็ต Zoom กลับค่าเริ่มต้น
    /// </summary>
    public void ResetZoom()
    {
        SetZoom(defaultZoom);
    }
    
    void UpdateZoom()
    {
        if (cam != null && cam.orthographic)
        {
            cam.orthographicSize = Mathf.Lerp(
                cam.orthographicSize,
                targetZoom,
                5f * Time.deltaTime
            );
        }
    }
    
    #endregion
    
    #region Boundaries Helper
    
    /// <summary>
    /// ตั้งค่า Boundaries จาก Collider2D (เช่น BoxCollider2D ของแมพ)
    /// </summary>
    public void SetBoundariesFromCollider(Collider2D boundsCollider)
    {
        if (boundsCollider == null)
        {
            Debug.LogWarning("⚠️ CameraController: boundsCollider is null");
            return;
        }
        
        Bounds bounds = boundsCollider.bounds;
        
        // คำนวณขอบเขตโดยคำนึงถึงขนาดกล้อง
        float cameraHeight = cam != null ? cam.orthographicSize : 5f;
        float cameraWidth = cameraHeight * (cam != null ? cam.aspect : 1.78f);

        float rawMinX = bounds.min.x + cameraWidth;
        float rawMaxX = bounds.max.x - cameraWidth;
        float rawMinY = bounds.min.y + cameraHeight;
        float rawMaxY = bounds.max.y - cameraHeight;

        if (rawMinX > rawMaxX)
        {
            float centerX = bounds.center.x;
            rawMinX = centerX;
            rawMaxX = centerX;
            Debug.LogWarning("⚠️ CameraController: Map width is smaller than camera viewport width. X boundary collapsed to center.");
        }

        if (rawMinY > rawMaxY)
        {
            float centerY = bounds.center.y;
            rawMinY = centerY;
            rawMaxY = centerY;
            Debug.LogWarning("⚠️ CameraController: Map height is smaller than camera viewport height. Y boundary collapsed to center.");
        }

        minX = rawMinX;
        maxX = rawMaxX;
        minY = rawMinY;
        maxY = rawMaxY;
        
        useBoundaries = true;
        
        Debug.Log($"📷 Camera boundaries set: X({minX:F1} to {maxX:F1}), Y({minY:F1} to {maxY:F1})");
    }
    
    /// <summary>
    /// ตั้งค่า Boundaries แบบกำหนดเอง
    /// </summary>
    public void SetBoundaries(float minX, float maxX, float minY, float maxY)
    {
        this.minX = Mathf.Min(minX, maxX);
        this.maxX = Mathf.Max(minX, maxX);
        this.minY = Mathf.Min(minY, maxY);
        this.maxY = Mathf.Max(minY, maxY);
        useBoundaries = true;
    }
    
    /// <summary>
    /// ปิดการใช้ Boundaries
    /// </summary>
    public void DisableBoundaries()
    {
        useBoundaries = false;
    }
    
    #endregion
    
    #region Debug
    
    void OnDrawGizmosSelected()
    {
        // วาดระยะตรวจกำแพงของ Wall Side Pan
        if (enableWallSidePan && target != null)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.8f); // สีส้ม
            Vector3 p = target.position;
            Gizmos.DrawLine(p, p + Vector3.right * wallPanCheckDistance);
            Gizmos.DrawLine(p, p + Vector3.left  * wallPanCheckDistance);
        }

        if (!useBoundaries)
            return;
        
        // วาดขอบเขตกล้อง
        Gizmos.color = Color.cyan;
        
        Vector3 bottomLeft = new Vector3(minX, minY, 0);
        Vector3 bottomRight = new Vector3(maxX, minY, 0);
        Vector3 topLeft = new Vector3(minX, maxY, 0);
        Vector3 topRight = new Vector3(maxX, maxY, 0);
        
        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(bottomRight, topRight);
        Gizmos.DrawLine(topRight, topLeft);
        Gizmos.DrawLine(topLeft, bottomLeft);
    }
    
    void OnGUI()
    {
        if (!showDebugInfo)
            return;
        
        GUILayout.BeginArea(new Rect(10, Screen.height - 150, 300, 140));
        GUILayout.Box("📷 Camera Debug");
        GUILayout.Label($"Target: {(target != null ? target.name : "None")}");
        GUILayout.Label($"Position: {transform.position}");
        GUILayout.Label($"Look Ahead X: {currentLookAheadX:F2}");
        GUILayout.Label($"Shake: {(shakeTimer > 0 ? $"{shakeMagnitude:F2}" : "None")}");
        GUILayout.Label($"Zoom: {(cam != null ? cam.orthographicSize : 0):F1}");
        GUILayout.EndArea();
    }
    
    #endregion
}
