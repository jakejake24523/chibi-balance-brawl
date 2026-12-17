using UnityEngine;

// Hinge keeps the platform pivoting at the ball; this adds a gentle self-righting
// torque and a small weight bias so walking to the ends actually tips the beam.
[RequireComponent(typeof(Rigidbody2D))]
public class BalancePlatform2D : MonoBehaviour
{
    public ArenaFighter blue;
    public ArenaFighter red;
    public float balancingSpring = 1.4f;
    public float damping = 2.4f;
    public float playerWeight = 3.2f;
    public Vector2 restPosition = new Vector2(0f, .40f);
    private Rigidbody2D body;

    private void Awake() { body = GetComponent<Rigidbody2D>(); }

    private void FixedUpdate()
    {
        float torque = -body.rotation * balancingSpring - body.angularVelocity * damping;
        if (blue != null && blue.Motor != null && blue.Motor.IsGrounded)
            torque -= (blue.transform.position.x - transform.position.x) * playerWeight;
        if (red != null && red.Motor != null && red.Motor.IsGrounded)
            torque -= (red.transform.position.x - transform.position.x) * playerWeight;
        body.AddTorque(torque, ForceMode2D.Force);
    }

    public void Restore()
    {
        if (body == null) body = GetComponent<Rigidbody2D>();
        body.position = restPosition;
        body.rotation = 0f;
        body.angularVelocity = 0f;
#if UNITY_6000_0_OR_NEWER
        body.linearVelocity = Vector2.zero;
#else
        body.velocity = Vector2.zero;
#endif
    }
}
