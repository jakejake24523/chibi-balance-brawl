using UnityEngine;

// Plays the eight separate PNGs for each animation. The renderer never receives
// a null sprite simply because Unity has lost one animation-frame reference.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFramePlayer : MonoBehaviour
{
    public Sprite[] idle = new Sprite[8];
    public Sprite[] walk = new Sprite[8];
    public Sprite[] jump = new Sprite[8];
    public Sprite[] hurt = new Sprite[8];
    public Sprite[] punch = new Sprite[8];
    public Sprite[] skill = new Sprite[8];

    private enum State { Idle, Walk, Jump, Hurt, Punch, Skill }
    private State state;
    private float stateStart;
    private float hurtUntil;
    private float actionUntil = -1f;
    private State actionState;
    public bool IsActionPlaying { get { return Time.time < actionUntil; } }

    public void BeginPunch() { BeginAction(State.Punch, .44f); }
    public void BeginSkill() { BeginAction(State.Skill, .60f); }

    private void BeginAction(State next, float duration)
    {
        actionState = next;
        actionUntil = Time.time + duration;
        state = next;
        stateStart = Time.time;
        ShowSprite(ChooseFrame(next == State.Punch ? punch : skill, 0));
    }
    private SpriteRenderer renderer2D;
    private Sprite originalSprite;
    private bool warnedAboutMissingFrames;

    private void Awake()
    {
        renderer2D = GetComponent<SpriteRenderer>();
        originalSprite = renderer2D != null ? renderer2D.sprite : null;
    }

    public void BeginHurt()
    {
        actionUntil = -1f;
        hurtUntil = Time.time + 0.40f;
        state = State.Hurt;
        stateStart = Time.time;
    }

    public void ResetAnimation()
    {
        hurtUntil = -1f;
        actionUntil = -1f;
        // Always restart at frame zero; do not accidentally clear the sprite.
        state = State.Idle;
        stateStart = Time.time;
        ShowSprite(ChooseFrame(idle, 0));
    }

    private void Change(State next)
    {
        if (state == next) return;
        state = next;
        stateStart = Time.time;
    }

    public void Animate(float movement, bool grounded)
    {
        State next = Time.time < hurtUntil ? State.Hurt : IsActionPlaying ? actionState :
            (!grounded ? State.Jump : Mathf.Abs(movement) > 0.08f ? State.Walk : State.Idle);
        Change(next);

        Sprite[] frames = state == State.Idle ? idle : state == State.Walk ? walk :
                          state == State.Jump ? jump : state == State.Punch ? punch :
                          state == State.Skill ? skill : hurt;
        int length = frames != null ? frames.Length : 0;
        float secondsPerFrame = state == State.Idle ? 0.16f :
            state == State.Punch ? .055f : state == State.Skill ? .075f :
            state == State.Walk ? 0.075f : 0.065f;
        int index = length > 0 ? Mathf.FloorToInt((Time.time - stateStart) / secondsPerFrame) : 0;
        if (length > 0)
        {
            bool oneShot = state == State.Hurt || state == State.Punch || state == State.Skill;
            index = oneShot ? Mathf.Min(length - 1, index) : index % length;
            index = Mathf.Clamp(index, 0, length - 1);
        }
        ShowSprite(ChooseFrame(frames, index));
    }

    private Sprite ChooseFrame(Sprite[] frames, int index)
    {
        if (frames != null && frames.Length > 0)
        {
            index = Mathf.Clamp(index, 0, frames.Length - 1);
            if (frames[index] != null) return frames[index];
            // Missing only some frames? Use another valid frame in this movement.
            for (int i = 0; i < frames.Length; i++)
                if (frames[i] != null) return frames[i];
        }
        // Fallback to another movement, then the sprite saved in the scene.
        Sprite fallback = First(idle) ?? First(walk) ?? First(jump) ?? First(hurt);
        if (fallback != null) return fallback;
        if (renderer2D != null && renderer2D.sprite != null) return renderer2D.sprite;
        if (!warnedAboutMissingFrames)
        {
            warnedAboutMissingFrames = true;
            Debug.LogWarning("SpriteFramePlayer on " + name +
                " has NO animation sprites assigned. Run Tools > Chibi Balance Game > Fix Invisible Characters (Play Mode).", this);
        }
        return originalSprite;
    }

    private static Sprite First(Sprite[] array)
    {
        if (array == null) return null;
        for (int i = 0; i < array.Length; i++)
            if (array[i] != null) return array[i];
        return null;
    }

    private void ShowSprite(Sprite sprite)
    {
        if (renderer2D == null) renderer2D = GetComponent<SpriteRenderer>();
        // Never set a SpriteRenderer.sprite to null during a round reset.
        if (renderer2D == null || sprite == null) return;
        renderer2D.sprite = sprite;
        if (!renderer2D.enabled) renderer2D.enabled = true;
        Color tint = renderer2D.color;
        if (tint.a <= 0.001f)
        {
            tint.a = 1f;
            renderer2D.color = tint;
        }
    }
}
