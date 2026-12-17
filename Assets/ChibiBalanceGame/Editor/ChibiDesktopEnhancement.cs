#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Deterministic dimensions make repeated upgrades safe: the beam is always
// 10.8 * 1.20 units, never multiplied repeatedly on subsequent imports.
public static class ChibiDesktopEnhancement
{
    const string Art = "Assets/ChibiBalanceGame/Art/";
    const string HudName = "Desktop Combat HUD";
    static readonly Color Blue = new Color(.29f,.77f,1f);
    static readonly Color Red = new Color(1f,.32f,.46f);
    static readonly Color Ink = new Color(.025f,.045f,.09f,.96f);
    static readonly Color Muted = new Color(.65f,.73f,.85f);
    static Font font;
    static Sprite white;

    [MenuItem("Tools/Chibi Balance Game/Apply Complete Desktop Enhancement (Current Scene)", false, 0)]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Desktop Enhancement", "Stop Play Mode first.", "OK");
            return;
        }
        BalanceGameManager game = Object.FindFirstObjectByType<BalanceGameManager>();
        if (game == null || game.blue == null || game.red == null || game.platform == null)
        {
            EditorUtility.DisplayDialog("Desktop Enhancement", "Open your arena scene first, or use Create or Rebuild Arena to create one.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ChibiArenaUpgrade.ConfigureScene(game.transform.root.gameObject, game, game.blue, game.red);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        SceneView.RepaintAll();
        EditorUtility.DisplayDialog("Desktop Enhancement", "Done! 96 frames connected, desktop HUD installed, smaller fighters and lower arena applied. Choose 1920 x 1080 in Game view, then press Play.", "OK");
    }

    public static void Configure(GameObject root, BalanceGameManager game)
    {
        ApplyLayout(root, game);
        CreateHUD(root, game);
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow = true;
        EditorUtility.SetDirty(game);
    }

    public static void ApplyLayout(GameObject root, BalanceGameManager game)
    {
        Camera camera = root.GetComponentInChildren<Camera>(true);
        if (camera == null) camera = Camera.main;
        if (camera != null)
        {
            camera.transform.position = new Vector3(0,0,-10);
            camera.orthographic = true;
            camera.orthographicSize = 7.7f;
            camera.rect = new Rect(0,0,1,1);
            EditorUtility.SetDirty(camera);
        }
        SpriteRenderer[] renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (SpriteRenderer sr in renderers)
        {
            if (sr.name.Contains("Midnight Background"))
            {
                sr.sprite = Load("Background/NightArena.png", true);
                sr.transform.position = new Vector3(0,0,5);
                sr.sortingOrder = -100;
                Fit(sr, 30, 16.875f);
                ChibiBackdropFit fit = sr.GetComponent<ChibiBackdropFit>();
                if (fit == null) fit = sr.gameObject.AddComponent<ChibiBackdropFit>();
                fit.targetCamera = camera;
            }
            else if (sr.name == "Ball" || sr.name.StartsWith("Ball -"))
            {
                sr.sprite = Load("Objects/Ball.png");
                sr.transform.position = new Vector3(0,-2.62f,0);
                sr.sortingOrder = 1;
                Fit(sr, 2.65f, 2.65f);
            }
        }
        if (game.platform != null)
        {
            Transform beam = game.platform.transform;
            beam.position = new Vector3(0,-1f,0);
            beam.rotation = Quaternion.identity;
            game.platform.restPosition = new Vector2(0,-1f);
            SpriteRenderer sr = beam.GetComponent<SpriteRenderer>();
            sr.sprite = Load("Objects/Platform.png");
            Fit(sr, 12.96f, .70f);
            BoxCollider2D box = beam.GetComponent<BoxCollider2D>();
            if (box != null && sr.sprite != null)
            {
                // Fit the opaque beam, excluding its small transparent margin.
                box.size = new Vector2(sr.sprite.bounds.size.x * .98f, sr.sprite.bounds.size.y * .82f);
                box.offset = new Vector2(0,-sr.sprite.bounds.size.y * .02f);
                EditorUtility.SetDirty(box);
            }
            HingeJoint2D hinge = beam.GetComponent<HingeJoint2D>();
            if (hinge != null)
            {
                hinge.autoConfigureConnectedAnchor = false;
                hinge.connectedBody = null;
                hinge.anchor = Vector2.zero;
                hinge.connectedAnchor = game.platform.restPosition;
                EditorUtility.SetDirty(hinge);
            }
            EditorUtility.SetDirty(game.platform);
        }
        game.blueSpawn = new Vector2(-3.7f,.05f);
        game.redSpawn = new Vector2(3.7f,.05f);
        game.fallY = -6.2f;
        Fighter(game.blue, game.blueSpawn, true);
        Fighter(game.red, game.redSpawn, false);
        Physics2D.SyncTransforms();
    }

    static void Fighter(ArenaFighter fighter, Vector2 position, bool blue)
    {
        if (fighter == null) return;
        fighter.transform.position = position;
        fighter.transform.localScale = new Vector3(blue ? 1 : -1,1,1);
        if (fighter.motor != null) fighter.motor.m_FacingRight = blue;
        if (fighter.visuals != null)
        {
            fighter.visuals.transform.localPosition = Vector3.zero;
            fighter.visuals.transform.localScale = new Vector3(.55f,.55f,1);
        }
        CapsuleCollider2D capsule = fighter.GetComponent<CapsuleCollider2D>();
        if (capsule != null) { capsule.size = new Vector2(.73f,1.30f); capsule.offset = Vector2.zero; }
        Transform ground = fighter.transform.Find("GroundCheck");
        Transform ceiling = fighter.transform.Find("CeilingCheck");
        if (ground != null) ground.localPosition = new Vector3(0,-.69f,0);
        if (ceiling != null) ceiling.localPosition = new Vector3(0,.66f,0);
        EditorUtility.SetDirty(fighter);
    }

    static void Fit(SpriteRenderer sr, float width, float height)
    {
        if (sr.sprite == null) return;
        Vector2 size = sr.sprite.bounds.size;
        sr.transform.localScale = new Vector3(width/size.x,height/size.y,1);
        EditorUtility.SetDirty(sr);
    }

    static Sprite Load(string relative, bool background = false)
    {
        string path = Art + relative;
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.alphaIsTransparency = !background;
            importer.mipmapEnabled = false;
            importer.filterMode = background ? FilterMode.Bilinear : FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void CreateHUD(GameObject root, BalanceGameManager game)
    {
        foreach (string name in new[] {"Fixed HUD (visible in Edit Mode)", HudName})
        {
            Transform old = root.transform.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        white = Load("UI/WhiteSquare.png");
        GameObject obj = new GameObject(HudName,typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(ChibiCombatHUD));
        obj.transform.SetParent(root.transform,false);
        Canvas canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080);
        scaler.matchWidthOrHeight = .5f;
        ChibiCombatHUD hud = obj.GetComponent<ChibiCombatHUD>();
        hud.game = game;

        RectTransform score = Box("Scoreboard",obj.transform,Ink,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(580,144),new Vector2(0,-28));
        Box("Top Accent",score, new Color(.75f,.66f,.41f),new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(580,3),Vector2.zero);
        game.gameTitleHUD = Label("Title",score,"BALANCE BRAWL",27,Color.white,TextAnchor.MiddleCenter,0,-23,550,34);
        game.blueScoreHUD = Label("Blue Score",score,"BLUE  0",35,Blue,TextAnchor.MiddleCenter,-160,-72,220,46);
        game.redScoreHUD = Label("Red Score",score,"0  RED",35,Red,TextAnchor.MiddleCenter,160,-72,220,46);
        Label("Versus",score,"VS",18,Muted,TextAnchor.MiddleCenter,0,-72,60,35);
        hud.matchGoalText = Label("Match Goal",score,"FIRST TO " + game.pointsToWin + "  /  STAY ON THE BEAM",14,Muted,TextAnchor.MiddleCenter,0,-122,540,24);
        PlayerCard(obj.transform, game.blue, hud, true);
        PlayerCard(obj.transform, game.red, hud, false);
        Guide(obj.transform,true);
        Guide(obj.transform,false);
        RectTransform restart = Box("Match Controls",obj.transform,Ink,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(200,94),new Vector2(0,24));
        Label("Restart",restart,"[ R ]  RESTART",17,Color.white,TextAnchor.MiddleCenter,0,-27,190,26);
        Label("Replay",restart,"REPLAY: Y / N",14,Muted,TextAnchor.MiddleCenter,0,-65,190,24);
        EditorUtility.SetDirty(obj);
    }

    static void PlayerCard(Transform parent, ArenaFighter fighter, ChibiCombatHUD hud, bool blue)
    {
        Color accent = blue ? Blue : Red;
        RectTransform card = Box(blue ? "Blue Player Stats" : "Red Player Stats",parent,Ink,
            new Vector2(blue ? 0 : 1,1),new Vector2(blue ? 0 : 1,1),new Vector2(590,220),new Vector2(blue ? 28 : -28,-28));
        Box("Accent",card,accent,new Vector2(0,1),new Vector2(0,1),new Vector2(5,220),Vector2.zero);
        RectTransform avatar = Box("Portrait",card,new Color(.10f,.15f,.23f),new Vector2(0,1),new Vector2(0,1),new Vector2(76,76),new Vector2(19,-17));
        Image portrait = Box("Fighter",avatar,Color.white,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(95,87),new Vector2(0,-3)).GetComponent<Image>();
        if (fighter != null && fighter.visuals != null) portrait.sprite = fighter.visuals.idle[0];
        portrait.preserveAspect = true;
        Label("Player Name",card,blue ? "01 / BLUE PLAYER" : "02 / RED PLAYER",23,accent,TextAnchor.MiddleLeft,-180,-34,360,32);
        Label("Element",card,blue ? "WATER  /  TIDAL STRIKER" : "FIRE  /  EMBER STRIKER",13,Muted,TextAnchor.MiddleLeft,-180,-65,360,22);
        Text healthText = Label("Health Value",card,"100 / 100 HP",18,Color.white,TextAnchor.MiddleRight,170,-65,205,26);
        Image health = Meter(card,"Health",accent,0,-104,548,22);
        Text comboText = Label("Combo Text",card,"COMBO  0 / 3",15,Muted,TextAnchor.MiddleLeft,-170,-143,210,24);
        Text skillText = Label("Skill Text",card,blue ? "[G] WATER  READY" : "[P] FIRE  READY",15,accent,TextAnchor.MiddleRight,137,-143,275,24);
        Image combo = Meter(card,"Combo",new Color(1,.80f,.38f),-175,-172,195,9);
        for (int i=1;i<3;i++) Box("Combo Divider",combo.transform.parent,new Color(.025f,.045f,.09f),new Vector2(i/3f,.5f),new Vector2(.5f,.5f),new Vector2(4,11),Vector2.zero);
        Image skill = Meter(card,"Skill",accent,123,-172,302,9);
        Label("Footer",card,"3-HIT FINISHER",11,Muted,TextAnchor.MiddleLeft,-175,-199,195,18);
        Label("Skill Footer",card,"ELEMENTAL ABILITY",11,Muted,TextAnchor.MiddleRight,123,-199,302,18);
        if (blue)
        {
            hud.blueHealth=health; hud.blueCombo=combo; hud.blueSkill=skill;
            hud.blueHealthText=healthText; hud.blueComboText=comboText; hud.blueSkillText=skillText;
        }
        else
        {
            hud.redHealth=health; hud.redCombo=combo; hud.redSkill=skill;
            hud.redHealthText=healthText; hud.redComboText=comboText; hud.redSkillText=skillText;
        }
    }

    static void Guide(Transform parent, bool blue)
    {
        Color accent = blue ? Blue : Red;
        RectTransform guide = Box(blue ? "Blue Controls" : "Red Controls",parent,Ink,new Vector2(blue ? 0 : 1,0),new Vector2(blue ? 0 : 1,0),new Vector2(810,94),new Vector2(blue ? 28 : -28,24));
        Box("Accent",guide,accent,new Vector2(0,1),new Vector2(0,1),new Vector2(810,2),Vector2.zero);
        Label("Player",guide,blue ? "BLUE CONTROLS" : "RED CONTROLS",15,accent,TextAnchor.MiddleLeft,-385,-24,760,24);
        string[] keys = blue ? new[]{"A / D","W","F","G"} : new[]{"LEFT / RIGHT","UP","R-SHIFT","P"};
        string[] actions = {"MOVE","DOUBLE JUMP","PUNCH",blue ? "WATER" : "FIRE"};
        float[] starts = {-385,-175,48,247};
        for (int i=0;i<4;i++)
        {
            float width = !blue && i==0 ? 112 : (!blue && i==2 ? 82 : 59);
            RectTransform key = Box("Key " + i,guide,new Color(.12f,.18f,.27f),new Vector2(.5f,1),new Vector2(0,.5f),new Vector2(width,28),new Vector2(starts[i],-62));
            Label("Keycap",key,keys[i],12,Color.white,TextAnchor.MiddleCenter,0,-14,width,27);
            Label("Action " + i,guide,actions[i],12,Muted,TextAnchor.MiddleLeft,starts[i]+width+8,-62,125,26);
        }
    }

    static Image Meter(Transform parent,string name,Color color,float x,float y,float width,float height)
    {
        RectTransform track=Box(name+" Track",parent,new Color(.12f,.17f,.24f),new Vector2(.5f,1),new Vector2(.5f,.5f),new Vector2(width,height),new Vector2(x,y));
        Image fill=Box(name+" Fill",track,color,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(width,height),Vector2.zero).GetComponent<Image>();
        fill.sprite=white;
        fill.type=Image.Type.Filled;
        fill.fillMethod=Image.FillMethod.Horizontal;
        fill.fillOrigin=0;
        fill.fillAmount=name=="Combo" ? 0 : 1;
        return fill;
    }

    static RectTransform Box(string name,Transform parent,Color color,Vector2 anchor,Vector2 pivot,Vector2 size,Vector2 position)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        go.transform.SetParent(parent,false);
        go.layer=5;
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=anchor; rt.pivot=pivot; rt.sizeDelta=size; rt.anchoredPosition=position;
        Image image=go.GetComponent<Image>(); image.color=color; image.raycastTarget=false;
        return rt;
    }

    // Text position is measured from the parent's top center; left-aligned labels use a left pivot.
    static Text Label(string name,Transform parent,string text,int size,Color color,TextAnchor alignment,float x,float y,float width,float height)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
        go.transform.SetParent(parent,false); go.layer=5;
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=new Vector2(.5f,1);
        rt.pivot=new Vector2(alignment==TextAnchor.MiddleLeft ? 0 : .5f,.5f);
        rt.sizeDelta=new Vector2(width,height); rt.anchoredPosition=new Vector2(x,y);
        Text label=go.GetComponent<Text>(); label.font=font; label.fontSize=size;
        label.fontStyle=FontStyle.Bold; label.text=text; label.color=color; label.alignment=alignment;
        label.horizontalOverflow=HorizontalWrapMode.Overflow; label.verticalOverflow=VerticalWrapMode.Truncate;
        label.raycastTarget=false;
        return label;
    }
}
#endif
