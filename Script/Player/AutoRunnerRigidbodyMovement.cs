using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(PlayerAnimationController))]
public class SideRunnerRigidbodyMovement : MonoBehaviour
{
    [SerializeField] JavaStatusEffectManager effectManager;

    [Header("Run")]
    [SerializeField] bool startRunning = true;
    [SerializeField] float runSpeed = 7f;

    [Header("Run Feel (Acceleration)")]
    [SerializeField] float accelGround = 45f;
    [SerializeField] float accelAir = 18f;
    [SerializeField] float airSpeedFactor = 0.95f;

    [Header("Landing Stop")]
    [SerializeField] float landingStopTime = 0.15f;

    [Header("Jump")]
    [SerializeField] float jumpHeight = 1.2f;
    [SerializeField] float coyoteTime = 0.08f;
    [SerializeField] float jumpBufferTime = 0.10f;

    [Header("Jump Feel")]
    [SerializeField] float fallMultiplier = 2.2f;
    [SerializeField] float lowJumpMultiplier = 2.0f;

    [Header("Input Lock / Cooldown")]
    [SerializeField] float jumpCooldown = 1.0f;
    [SerializeField] bool cooldownFromLanding = true;
    [SerializeField] bool cooldownFromJump = false;

    [SerializeField] bool blockJumpBufferWhileSliding = true;
    [SerializeField] bool clearJumpBufferOnSlideStart = true;

    // ★追加：相互ロック（ジャンプ直後はスライド禁止 / スライド直後はジャンプ禁止）
    [Header("Action Locks")]
    [SerializeField] float slideLockAfterJump = 0.25f; // ジャンプ開始直後にスライドを禁止する秒数
    [SerializeField] float jumpLockAfterSlide = 0.20f; // スライド終了直後にジャンプを禁止する秒数

    float jumpCooldownTimer;
    float slideLockTimer;
    float jumpLockTimer;

    [Header("Ground Check (Layer)")]
    [SerializeField] LayerMask groundMask = ~0;

    [Header("Ground Check (Tuning)")]
    [SerializeField] float groundSkin = 0.02f;
    [SerializeField] float groundCastDistPhysics = 0.10f;
    [SerializeField] float groundCastDistAnim = 0.18f;
    [SerializeField] float groundRadiusShrink = 0.01f;
    [SerializeField] float minGroundRadius = 0.10f;

    [Header("Slide")]
    [SerializeField] KeyCode slideKey = KeyCode.LeftControl;
    [SerializeField] float slideDuration = 0.6f;
    [SerializeField] float slideCooldown = 0.2f;
    [SerializeField, Range(0.3f, 0.9f)] float slideHeightFactor = 0.55f;
    [SerializeField] float slideSpeedMultiplier = 1.05f;

    [Header("Debug")]
    [SerializeField] bool drawGroundDebug = false;

    float slideTimer;
    float slideCooldownTimer;

    float originalCapHeight;
    Vector3 originalCapCenter;

    bool IsSliding => slideTimer > 0f;

    Rigidbody rb;
    CapsuleCollider cap;
    PlayerAnimationController animCtrl;

    bool isRunning;

    bool groundedPhysics;
    bool wasGroundedPhysics;
    bool groundedAnim;

    float landingTimer;
    float coyoteTimer;
    float jumpBufferTimer;

    // ★追加：スライド入力をUpdateで受けて、FixedUpdate(接地判定後)で処理する
    bool slidePressed;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cap = GetComponent<CapsuleCollider>();
        animCtrl = GetComponent<PlayerAnimationController>();

        rb.freezeRotation = true;

        originalCapHeight = cap.height;
        originalCapCenter = cap.center;
    }

    void Start()
    {
        SetRunning(startRunning);
    }

    void Update()
    {
        // タイマー更新
        if (jumpCooldownTimer > 0f) jumpCooldownTimer -= Time.deltaTime;
        if (slideLockTimer > 0f) slideLockTimer -= Time.deltaTime;
        if (jumpLockTimer > 0f) jumpLockTimer -= Time.deltaTime;

        // ジャンプ入力をバッファに積む
        if (Input.GetButtonDown("Jump"))
        {
            // スライド中は積まない（暴発防止）
            if (!(blockJumpBufferWhileSliding && IsSliding))
            {
                // クールダウン中は積まない
                if (jumpCooldownTimer <= 0f && jumpLockTimer <= 0f)
                {
                    jumpBufferTimer = jumpBufferTime;
                }
            }
        }

        if (jumpBufferTimer > 0f)
            jumpBufferTimer -= Time.deltaTime;

        // ★スライド入力はフラグだけ立てる（処理はFixedUpdateで）
        if (Input.GetKeyDown(slideKey))
            slidePressed = true;
    }

    void FixedUpdate()
    {
        // 1) 接地判定
        wasGroundedPhysics = groundedPhysics;
        groundedPhysics = CheckGroundedCapsuleCast(groundCastDistPhysics);

        groundedAnim = groundedPhysics || (rb.velocity.y <= 0f && CheckGroundedCapsuleCast(groundCastDistAnim));

        // 2) コヨーテタイム
        if (groundedPhysics) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.fixedDeltaTime;

        // 3) スライドタイマー
        if (slideCooldownTimer > 0f)
            slideCooldownTimer -= Time.fixedDeltaTime;

        if (slideTimer > 0f)
        {
            slideTimer -= Time.fixedDeltaTime;
            if (slideTimer <= 0f)
            {
                slideTimer = 0f;
                EndSlide();
            }
        }

        // 4) 着地処理
        bool landedThisFrame = !wasGroundedPhysics && groundedPhysics;

        if (landedThisFrame)
        {
            landingTimer = landingStopTime;
            AudioManager.I?.Land();

            var v = rb.velocity;
            v.x = 0f;
            rb.velocity = v;

            if (cooldownFromLanding)
                jumpCooldownTimer = Mathf.Max(jumpCooldownTimer, jumpCooldown);

            // 着地瞬間ジャンプ暴発防止
            jumpBufferTimer = 0f;
        }

        if (landingTimer > 0f)
            landingTimer -= Time.fixedDeltaTime;

        // ★ここが重要：接地判定後にスライド入力を消費する
        if (slidePressed)
        {
            slidePressed = false;
            TryStartSlide();
        }

        // スライド中はジャンプ開始させない
        if (!IsSliding)
            TryConsumeJump();

        ApplyRunVelocity();
        ApplyBetterJumpPhysics();
        SyncAnimation();
    }

    void TryConsumeJump()
    {
        if (landingTimer > 0f) return;
        if (jumpLockTimer > 0f) return;      // ★スライド直後のジャンプ禁止
        if (IsSliding) return;

        if (jumpBufferTimer > 0f && (groundedPhysics || coyoteTimer > 0f) && isRunning && jumpCooldownTimer <= 0f)
        {
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;

            float g = Physics.gravity.y;
            float jumpVel = Mathf.Sqrt(jumpHeight * -2f * g);

            if (effectManager) jumpVel *= effectManager.JumpMultiplier;

            var v = rb.velocity;
            v.y = jumpVel;
            rb.velocity = v;

            AudioManager.I?.Jump();

            // ★ジャンプしたらスライドを少し禁止（空中での誤スライド防止）
            slideLockTimer = Mathf.Max(slideLockTimer, slideLockAfterJump);

            if (cooldownFromJump)
                jumpCooldownTimer = Mathf.Max(jumpCooldownTimer, jumpCooldown);
        }
    }

    void ApplyRunVelocity()
    {
        if (!isRunning || landingTimer > 0f)
        {
            var v0 = rb.velocity;
            v0.x = 0f;
            rb.velocity = v0;
            return;
        }

        float target = runSpeed;

        if (effectManager) target *= effectManager.SpeedMultiplier;

        if (!groundedPhysics)
            target *= airSpeedFactor;

        if (IsSliding)
            target *= slideSpeedMultiplier;

        float accel = groundedPhysics ? accelGround : accelAir;

        float newX = Mathf.MoveTowards(rb.velocity.x, target, accel * Time.fixedDeltaTime);

        var v = rb.velocity;
        v.x = newX;
        rb.velocity = v;
    }

    void ApplyBetterJumpPhysics()
    {
        var v = rb.velocity;
        bool jumpHeld = Input.GetButton("Jump");

        if (v.y < 0f)
        {
            v += Vector3.up * Physics.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime;
        }
        else if (v.y > 0f && !jumpHeld)
        {
            v += Vector3.up * Physics.gravity.y * (lowJumpMultiplier - 1f) * Time.fixedDeltaTime;
        }

        rb.velocity = v;
    }

    void SyncAnimation()
    {
        animCtrl.SetJump(!groundedAnim);

        bool runForAnim = isRunning && groundedAnim && landingTimer <= 0f && !IsSliding;
        animCtrl.SetRun(runForAnim);
    }

    public void SetRunning(bool running)
    {
        isRunning = running;

        if (!isRunning)
        {
            landingTimer = 0f;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;

            var v = rb.velocity;
            v.x = 0f;
            rb.velocity = v;

            animCtrl.SetRun(false);
            animCtrl.SetJump(false);
        }
    }

    bool CheckGroundedCapsuleCast(float castDist)
    {
        Bounds b = cap.bounds;

        float radius = Mathf.Min(b.extents.x, b.extents.z);
        radius = Mathf.Max(minGroundRadius, radius - groundRadiusShrink);

        Vector3 bottom = new Vector3(b.center.x, b.min.y + radius, b.center.z);
        Vector3 top = new Vector3(b.center.x, b.max.y - radius, b.center.z);

        bottom += Vector3.up * groundSkin;
        top += Vector3.up * groundSkin;

        return Physics.CapsuleCast(
            top,
            bottom,
            radius,
            Vector3.down,
            out _,
            castDist + groundSkin,
            groundMask,
            QueryTriggerInteraction.Ignore
        );
    }

    void TryStartSlide()
    {
        // ★ジャンプ直後はスライド禁止
        if (slideLockTimer > 0f) return;

        // ★空中ではスライドしない（ここが肝）
        if (!groundedPhysics) return;

        // ★上昇/落下中の誤スライドも防ぐ（地面判定ブレ対策）
        if (rb.velocity.y > 0.05f) return;

        if (landingTimer > 0f) return;
        if (slideCooldownTimer > 0f) return;
        if (IsSliding) return;

        StartSlide();
    }

    void StartSlide()
    {
        // スライド開始時にジャンプバッファを捨てる（終わり際ジャンプ暴発防止）
        if (clearJumpBufferOnSlideStart)
            jumpBufferTimer = 0f;

        slideTimer = slideDuration;
        slideCooldownTimer = 0f;

        float bottomLocal = originalCapCenter.y - (originalCapHeight * 0.5f);
        float newHeight = Mathf.Max(originalCapHeight * slideHeightFactor, cap.radius * 2f);
        float newCenterY = bottomLocal + (newHeight * 0.5f);

        cap.height = newHeight;
        cap.center = new Vector3(originalCapCenter.x, newCenterY, originalCapCenter.z);

        animCtrl.PlaySlide();
        AudioManager.I?.Slide();
    }

    void EndSlide()
    {
        cap.height = originalCapHeight;
        cap.center = originalCapCenter;

        slideCooldownTimer = slideCooldown;

        // ★スライド直後のジャンプを少し禁止（終わり際の誤入力を吸わない）
        jumpLockTimer = Mathf.Max(jumpLockTimer, jumpLockAfterSlide);

        // ★念のため、スライド中に押してたジャンプが残らないように
        jumpBufferTimer = 0f;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (!drawGroundDebug) return;

        var c = GetComponent<CapsuleCollider>();
        if (!c) return;

        Bounds b = c.bounds;
        float radius = Mathf.Min(b.extents.x, b.extents.z);
        radius = Mathf.Max(minGroundRadius, radius - groundRadiusShrink);

        Vector3 bottom = new Vector3(b.center.x, b.min.y + radius, b.center.z);
        bottom += Vector3.up * groundSkin;

        Gizmos.color = groundedPhysics ? Color.green : Color.red;
        Gizmos.DrawWireSphere(bottom, radius);
        Gizmos.DrawLine(bottom, bottom + Vector3.down * (groundCastDistPhysics + groundSkin));
    }
#endif
}
