using UnityEngine;

// Lightweight 2D VFX. No prefabs, particle packages or extra art required.
// Blue and red get their own color palettes. All effects are transient sprites.
[DisallowMultipleComponent]
public class ChibiMovementVFX : MonoBehaviour
{
    public ArenaFighter fighter;
    public bool isBlue = true;

    private static Sprite puffSprite;
    private static Sprite sparkSprite;
    private static Sprite ringSprite;
    private float walkTimer;
    private float idleTimer;
    private bool previousGrounded;
    private bool hasGroundSample;

    private Color MainColor { get { return isBlue ? new Color(.24f, .62f, 1f) : new Color(1f, .24f, .43f); } }
    private Color Highlight { get { return isBlue ? new Color(.48f, .92f, 1f) : new Color(1f, .60f, .67f); } }

    private void Awake()
    {
        if (fighter == null) fighter = GetComponent<ArenaFighter>();
        BuildSprites();
    }

    public void ResetFX()
    {
        hasGroundSample = false;
        walkTimer = 0f;
        idleTimer = 0f;
    }

    private void Update()
    {
        if (fighter == null || fighter.match == null || fighter.match.RoundFinished || fighter.Motor == null)
        {
            hasGroundSample = false;
            return;
        }

        bool grounded = fighter.Motor.IsGrounded;
        if (hasGroundSample && grounded && !previousGrounded)
            Land();
        previousGrounded = grounded;
        hasGroundSample = true;
    }

    // Called from the fighter's regular input update, for each active state.
    public void MoveTick(float horizontal, bool grounded)
    {
        if (!grounded) return;
        if (Mathf.Abs(horizontal) > .08f)
        {
            walkTimer -= Time.deltaTime;
            if (walkTimer <= 0f)
            {
                walkTimer = .11f;
                Vector3 feet = transform.position + Vector3.down * .78f;
                Particle(feet + new Vector3(Random.Range(-.16f,.16f),.05f),
                    Highlight, Random.Range(.13f,.20f), .48f,
                    new Vector2(-horizontal * .45f + Random.Range(-.3f,.3f), .5f), false);
                Particle(feet, MainColor, .075f, .22f,
                    new Vector2(-horizontal * .8f, .23f), true);
            }
        }
        else
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                idleTimer = .85f;
                Vector3 pos = transform.position + new Vector3(Random.Range(-.28f,.28f),
                    Random.Range(-.35f,.42f),0f);
                Particle(pos, MainColor, .075f, .64f, new Vector2(0f,.32f), true);
            }
        }
    }

    public void Jump()
    {
        Vector3 feet = transform.position + Vector3.down * .8f;
        Particle(feet, Highlight, .25f, .32f, Vector2.zero, false, true);
        for (int i=0;i<9;i++)
        {
            float angle = (i / 9f) * Mathf.PI * 2f;
            Vector2 dir = new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            Particle(feet, i%2 == 0 ? MainColor : Highlight,
                Random.Range(.055f,.12f), .36f,dir * Random.Range(.7f,1.65f),i%3==0);
        }
    }

    public void Land()
    {
        Vector3 feet = transform.position + Vector3.down * .78f;
        Particle(feet, Highlight, .32f, .35f, Vector2.zero, false, true);
        for (int i=0;i<7;i++)
            Particle(feet + Vector3.right * Random.Range(-.18f,.18f), Highlight,
                Random.Range(.08f,.17f), .40f,
                new Vector2(Random.Range(-1.8f,1.8f), Random.Range(.1f,.9f)),false);
    }

    public void Shove(int facing)
    {
        Vector3 strike = transform.position + new Vector3(facing * .9f,.12f,0);
        Particle(strike, Highlight, .45f,.27f,Vector2.zero,false,true);
        for (int i=0;i<11;i++)
        {
            Vector2 vel = new Vector2(facing * Random.Range(1f,3.3f),Random.Range(-1.8f,1.8f));
            Particle(strike, i%3==0 ? Color.white : MainColor,
                Random.Range(.07f,.16f),.23f,vel,true);
        }
    }

    public void Hurt()
    {
        Vector3 pos = transform.position + Vector3.up * .08f;
        Particle(pos, Color.white,.36f,.30f,Vector2.zero,false,true);
        for (int i=0;i<13;i++)
        {
            float angle = Random.Range(0,Mathf.PI * 2f);
            Vector2 vel = new Vector2(Mathf.Cos(angle),Mathf.Sin(angle)) * Random.Range(.7f,3.0f);
            Particle(pos, i%2==0 ? Highlight : MainColor,Random.Range(.075f,.15f),.34f,vel,true);
        }
    }

    public void DoubleJump()
    {
        Vector3 at = transform.position + Vector3.down * .34f;
        Particle(at, Highlight, .43f, .42f, Vector2.zero, false, true);
        for (int i = 0; i < 15; i++)
        {
            float angle = i * Mathf.PI * 2f / 15f;
            Particle(at, i % 2 == 0 ? Highlight : MainColor, .11f, .46f,
                new Vector2(Mathf.Cos(angle) * 2.7f, Mathf.Sin(angle) * 2.3f), i % 3 == 0);
        }
    }

    public void ComboFinish(int direction)
    {
        Vector3 at = transform.position + new Vector3(direction * 1.12f, .18f);
        Particle(at, Color.white, .82f, .34f, Vector2.zero, false, true);
        for (int i = 0; i < 17; i++)
            Particle(at, i % 3 == 0 ? Color.white : Highlight, .15f, .4f,
                new Vector2(direction * Random.Range(.8f, 4f), Random.Range(-3.2f, 3.2f)), true);
    }

    public void SkillCast(int direction)
    {
        Vector3 at = transform.position + new Vector3(direction * .9f, .12f);
        Particle(at, Highlight, .62f, .31f, Vector2.zero, false, true);
        for (int i = 0; i < 9; i++)
            Particle(at, i % 2 == 0 ? MainColor : Highlight, .12f, .4f,
                new Vector2(direction * Random.Range(.4f, 2.8f), Random.Range(-1.3f, 1.3f)), true);
    }

    public void SkillTrail(Vector3 at, bool water)
    {
        Color color = water ? new Color(.1f,.77f,1f) : new Color(1f,.33f,.12f);
        Particle(at, color, Random.Range(.09f,.2f), .31f,
            new Vector2(Random.Range(-.55f,.55f), Random.Range(-.3f,.7f)), true);
    }

    public void SkillImpact(Vector3 at, bool water)
    {
        Color color = water ? new Color(.21f,.86f,1f) : new Color(1f,.36f,.13f);
        Particle(at, Color.white, .8f, .36f, Vector2.zero, false, true);
        for (int i = 0; i < 18; i++)
        {
            float rad = i * Mathf.PI * 2f / 18f;
            Vector2 velocity = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * Random.Range(1f, 3.8f);
            Particle(at, i % 4 == 0 ? Color.white : color, Random.Range(.1f,.2f), .42f, velocity, i % 2 == 0);
        }
    }

    private void Particle(Vector3 position, Color color, float size, float duration,
        Vector2 velocity, bool spark, bool ring = false)
    {
        BuildSprites();
        GameObject obj = new GameObject("Chibi VFX");
        obj.transform.position = new Vector3(position.x,position.y,-1.25f);
        obj.transform.localScale = Vector3.one * size;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = ring ? ringSprite : (spark ? sparkSprite : puffSprite);
        sr.color = color;
        sr.sortingOrder = 25;
        ChibiFXParticle item = obj.AddComponent<ChibiFXParticle>();
        item.Setup(sr, duration, velocity, size, ring ? 2.0f : .35f,
            spark ? Random.Range(-160f,160f) : 0f);
    }

    private static void BuildSprites()
    {
        if (puffSprite != null && sparkSprite != null && ringSprite != null) return;
        puffSprite = Build(0);
        sparkSprite = Build(1);
        ringSprite = Build(2);
    }

    private static Sprite Build(int mode)
    {
        const int n = 24;
        Texture2D texture = new Texture2D(n,n,TextureFormat.RGBA32,false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        Color32[] colors = new Color32[n*n];
        for (int y=0;y<n;y++) for (int x=0;x<n;x++)
        {
            float nx = (x + .5f - n*.5f) / (n*.5f);
            float ny = (y + .5f - n*.5f) / (n*.5f);
            float d = Mathf.Sqrt(nx*nx + ny*ny);
            bool lit = mode == 0 ? (d<.84f) : mode == 1 ?
                (Mathf.Abs(nx)<.20f || Mathf.Abs(ny)<.20f || Mathf.Abs(nx-ny)<.12f && d<.75f) :
                (d>.68f && d<.84f);
            colors[y*n+x] = lit ? new Color32(255,255,255,255) : new Color32(255,255,255,0);
        }
        texture.SetPixels32(colors);
        texture.Apply();
        return Sprite.Create(texture,new Rect(0,0,n,n),new Vector2(.5f,.5f),n);
    }
}

// Individual effects animate and clean themselves up. Nothing is saved into the scene.
public class ChibiFXParticle : MonoBehaviour
{
    private SpriteRenderer graphic;
    private float lifespan;
    private float age;
    private Vector2 velocity;
    private float initialSize;
    private float endFactor;
    private float rotationSpeed;
    private Color startColor;

    public void Setup(SpriteRenderer sr, float duration, Vector2 speed, float size,
        float endSizeFactor, float spin)
    {
        graphic=sr;
        lifespan=Mathf.Max(.05f,duration);
        velocity=speed;
        initialSize=size;
        endFactor=endSizeFactor;
        rotationSpeed=spin;
        startColor=sr.color;
    }

    private void Update()
    {
        age += Time.deltaTime;
        float t = Mathf.Clamp01(age/lifespan);
        transform.position += (Vector3)(velocity * Time.deltaTime);
        transform.Rotate(0,0,rotationSpeed * Time.deltaTime);
        transform.localScale=Vector3.one * Mathf.Lerp(initialSize,initialSize*endFactor,t);
        Color c=startColor;
        c.a *= (1f-t);
        if (graphic != null) graphic.color=c;
        if (t>=1f) Destroy(gameObject);
    }
}
