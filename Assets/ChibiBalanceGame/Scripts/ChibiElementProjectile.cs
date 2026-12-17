using UnityEngine;

// Pixel-art water / flame projectile with trigger-based player hits.
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class ChibiElementProjectile : MonoBehaviour
{
    private ArenaFighter owner;
    private Vector2 direction;
    private float speed, damage, remaining = 2.3f, trailClock;
    private bool water, spent;
    private Rigidbody2D physicsBody;

    public void Setup(ArenaFighter caster, Vector2 travelDirection, float travelSpeed,
        float hitDamage, bool waterElement)
    {
        owner = caster;
        direction = travelDirection.normalized;
        speed = travelSpeed;
        damage = hitDamage;
        water = waterElement;
        physicsBody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (owner == null || owner.match == null || owner.match.RoundFinished) { Destroy(gameObject); return; }
        remaining -= Time.deltaTime;
        if (remaining <= 0f) { Destroy(gameObject); return; }
        trailClock -= Time.deltaTime;
        if (trailClock <= 0f)
        {
            trailClock = .055f;
            if (owner.effects != null) owner.effects.SkillTrail(transform.position, water);
        }
    }

    private void FixedUpdate()
    {
        if (physicsBody != null && !spent)
            physicsBody.MovePosition(physicsBody.position + direction * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (spent || owner == null || owner.match == null || owner.match.RoundFinished) return;
        ArenaFighter target = collider.GetComponentInParent<ArenaFighter>();
        if (target == owner) return;
        if (target != null)
        {
            spent = true;
            target.TakeHit(damage, new Vector2(direction.x * 6.1f, 2.5f), .4f);
            if (owner.effects != null) owner.effects.SkillImpact(transform.position, water);
            Destroy(gameObject);
        }
        else if (collider.GetComponentInParent<BalancePlatform2D>() != null)
        {
            spent = true;
            if (owner.effects != null) owner.effects.SkillImpact(transform.position, water);
            Destroy(gameObject);
        }
    }
}
