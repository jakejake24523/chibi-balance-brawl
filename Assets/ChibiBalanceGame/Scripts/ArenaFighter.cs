using UnityEngine;

// Blue: A/D, W (double jump), F combo punch, G water.
// Red: arrows, Up (double jump), Right Shift combo punch, P fire.
[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(ChibiCharacterController2DP2))]
public class ArenaFighter : MonoBehaviour
{
    public bool isBlue;
    public BalanceGameManager match;
    public SpriteFramePlayer visuals;
    public ChibiMovementVFX effects;
    public ChibiCharacterController2DP2 motor;
    public KeyCode moveLeft, moveRight, jumpKey, pushKey, skillKey;

    [Header("Movement / Punch")]
    public float walkSpeed = 4.3f;
    public float shoveImpulse = 4.5f;
    public float shoveRange = 1.65f;
    public float shoveCooldown = .47f;
    public float secondJumpImpulse = 7.1f;

    [Header("Health / Combo")]
    public float maxHealth = 100f;
    public float punchBaseDamage = 9f;
    public float comboResetAfter = 2.1f;

    [Header("Water / Fire Skill")]
    public Sprite skillSprite;
    public float skillDamage = 23f;
    public float skillCooldown = 7.5f;
    public float projectileSpeed = 11f;

    private Rigidbody2D body;
    private float moveAxis;
    private bool jumpQueued, shoveQueued, skillQueued;
    private float nextShove, nextSkill, stunnedUntil, lastJumpTime, lastHitTime;
    private int jumpsUsed, comboHits;
    private float health;
    private bool knockout;
    // Damage and projectiles release on the extended-arm frame, after anticipation.
    private int pendingAttack;
    private float releaseAt;

    public ChibiCharacterController2DP2 Motor { get { return motor; } }
    public Rigidbody2D Body { get { return body; } }
    public float Health { get { return health; } }
    public float HealthFraction { get { return maxHealth <= 0 ? 0 : Mathf.Clamp01(health / maxHealth); } }
    public int ComboHits { get { return comboHits; } }
    public float ComboTimeLeft { get { return comboHits == 0 ? 0f : Mathf.Max(0f, comboResetAfter - (Time.time - lastHitTime)); } }
    public bool IsKnockedOut { get { return knockout; } }
    public float SkillCooldownLeft { get { return Mathf.Max(0f, nextSkill - Time.time); } }
    public float SkillReadyFraction { get { return skillCooldown <= 0f ? 1f : 1f - Mathf.Clamp01(SkillCooldownLeft / skillCooldown); } }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (motor == null) motor = GetComponent<ChibiCharacterController2DP2>();
        // Older scenes predate the skill key and may not have the new fields assigned.
        if (skillKey == KeyCode.None) skillKey = isBlue ? KeyCode.G : KeyCode.P;
        health = maxHealth;
    }

    private void Update()
    {
        if (match == null || match.RoundFinished || knockout)
        {
            moveAxis = 0f;
            jumpQueued = shoveQueued = skillQueued = false;
            if (visuals != null) visuals.Animate(0f, motor != null && motor.IsGrounded);
            return;
        }

        if (comboHits > 0 && Time.time - lastHitTime > comboResetAfter) comboHits = 0;
        moveAxis = (ChibiKeyboard.Held(moveRight) ? 1f : 0f) -
                   (ChibiKeyboard.Held(moveLeft) ? 1f : 0f);
        if (ChibiKeyboard.Pressed(jumpKey)) jumpQueued = true;
        if (ChibiKeyboard.Pressed(pushKey)) shoveQueued = true;
        if (ChibiKeyboard.Pressed(skillKey)) skillQueued = true;
        if (visuals != null) visuals.Animate(moveAxis, motor != null && motor.IsGrounded);
        if (effects != null && motor != null) effects.MoveTick(moveAxis, motor.IsGrounded);
    }

    private void FixedUpdate()
    {
        if (match == null || match.RoundFinished || knockout || motor == null) return;
        if (Time.time < stunnedUntil)
        {
            jumpQueued = shoveQueued = skillQueued = false;
            return;
        }
        if (pendingAttack != 0 && Time.time >= releaseAt)
        {
            int attack = pendingAttack;
            pendingAttack = 0;
            if (attack == 1) Punch(); else CastSkill();
        }

        // Only refresh the available jumps after a real landing, never in the
        // first frames immediately following takeoff while feet still overlap.
        if (motor.IsGrounded && Time.time > lastJumpTime + .25f && Velocity().y <= .45f)
            jumpsUsed = 0;

        bool groundJump = jumpQueued && motor.IsGrounded && jumpsUsed == 0;
        if (groundJump)
        {
            jumpsUsed = 1;
            lastJumpTime = Time.time;
            if (effects != null) effects.Jump();
        }
        motor.Move(moveAxis * walkSpeed / 10f, false, groundJump);

        if (jumpQueued && !groundJump && jumpsUsed > 0 && jumpsUsed < 2 &&
            Time.time > lastJumpTime + .10f)
        {
            Vector2 v = Velocity();
            v.y = Mathf.Max(0, v.y);
            SetVelocity(v);
            body.AddForce(Vector2.up * secondJumpImpulse, ForceMode2D.Impulse);
            jumpsUsed = 2;
            lastJumpTime = Time.time;
            if (effects != null) effects.DoubleJump();
        }
        jumpQueued = false;

        bool attacking = pendingAttack != 0 || (visuals != null && visuals.IsActionPlaying);
        if (shoveQueued && Time.time >= nextShove && !attacking)
        {
            if (visuals != null) visuals.BeginPunch();
            pendingAttack = 1;
            releaseAt = Time.time + .165f;
            attacking = true;
            nextShove = Time.time + shoveCooldown;
        }
        shoveQueued = false;

        if (skillQueued && Time.time >= nextSkill && !attacking)
        {
            if (visuals != null) visuals.BeginSkill();
            pendingAttack = 2;
            releaseAt = Time.time + .30f;
            nextSkill = Time.time + skillCooldown;
        }
        skillQueued = false;
    }

    private Vector2 Velocity()
    {
#if UNITY_6000_0_OR_NEWER
        return body.linearVelocity;
#else
        return body.velocity;
#endif
    }
    private void SetVelocity(Vector2 value)
    {
#if UNITY_6000_0_OR_NEWER
        body.linearVelocity = value;
#else
        body.velocity = value;
#endif
    }

    private void Punch()
    {
        int facing = motor.m_FacingRight ? 1 : -1;
        if (effects != null) effects.Shove(facing);
        ArenaFighter target = isBlue ? match.red : match.blue;
        if (target == null || target.Body == null || target.IsKnockedOut) return;
        float dx = target.transform.position.x - transform.position.x;
        if (Mathf.Abs(dx) > shoveRange || Mathf.Abs(target.transform.position.y - transform.position.y) > 1.45f
            || dx * facing <= 0f) return;

        comboHits = (comboHits >= 3 || Time.time - lastHitTime > comboResetAfter) ? 1 : comboHits + 1;
        lastHitTime = Time.time;
        bool finisher = comboHits == 3;
        float damage = punchBaseDamage * (finisher ? 1.9f : comboHits == 2 ? 1.35f : 1f);
        target.TakeHit(damage, new Vector2(facing * shoveImpulse * (finisher ? 1.5f : 1f), 1.3f),
            finisher ? .36f : .24f);
        if (finisher && effects != null) effects.ComboFinish(facing);
    }

    private void CastSkill()
    {
        int direction = motor.m_FacingRight ? 1 : -1;
        GameObject obj = new GameObject(isBlue ? "BLUE - WATER SHOT" : "RED - FIRE SHOT");
        obj.transform.position = transform.position + new Vector3(direction * .87f, .13f, -.2f);
        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = skillSprite;
        renderer.sortingOrder = 15;
        renderer.color = Color.white;
        obj.transform.localScale = Vector3.one * 1.08f;
        CircleCollider2D circle = obj.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = .42f;
        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        ChibiElementProjectile bullet = obj.AddComponent<ChibiElementProjectile>();
        bullet.Setup(this, new Vector2(direction, 0f), projectileSpeed, skillDamage, isBlue);
        if (effects != null) effects.SkillCast(direction);
    }

    public void TakeHit(float damage, Vector2 impulse, float stunDuration)
    {
        if (knockout || match == null || match.RoundFinished) return;
        health = Mathf.Max(0f, health - Mathf.Max(0f, damage));
        comboHits = 0;
        if (body != null) body.AddForce(impulse, ForceMode2D.Impulse);
        Stun(stunDuration);
        if (effects != null) effects.Hurt();
        if (health <= 0f) knockout = true;
    }

    public void Stun(float seconds)
    {
        pendingAttack = 0;
        stunnedUntil = Mathf.Max(stunnedUntil, Time.time + seconds);
        if (visuals != null) visuals.BeginHurt();
    }

    public void TeleportTo(Vector2 point, bool faceRight)
    {
        if (body == null) body = GetComponent<Rigidbody2D>();
        transform.localScale = new Vector3(faceRight ? 1f : -1f, 1f, 1f);
        if (motor != null) motor.m_FacingRight = faceRight;
        body.position = point;
        body.rotation = 0f;
        body.angularVelocity = 0f;
        SetVelocity(Vector2.zero);
        jumpQueued = shoveQueued = skillQueued = false;
        pendingAttack = 0;
        moveAxis = nextShove = nextSkill = stunnedUntil = lastJumpTime = lastHitTime = 0f;
        jumpsUsed = comboHits = 0;
        health = maxHealth;
        knockout = false;
        if (visuals != null) visuals.ResetAnimation();
        if (effects != null) effects.ResetFX();
    }
}
