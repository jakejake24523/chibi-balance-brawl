#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Adds health, combo, skill indicators & combat assets to a saved scene.
// Does NOT replace existing fighter objects, scoring, match settings or animations.
public static class ChibiCombatSceneUpgrade
{
    private const string Root = "Assets/ChibiBalanceGame";
    private const string CanvasName = "Fixed HUD (visible in Edit Mode)";

    [MenuItem("Tools/Chibi Balance Game/Apply Combat Upgrade (Current Scene)")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Chibi Combat", "Stop Play Mode first, then apply the update.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
#if UNITY_2023_1_OR_NEWER
        BalanceGameManager game = Object.FindFirstObjectByType<BalanceGameManager>(FindObjectsInactive.Include);
#else
        BalanceGameManager game = Object.FindObjectOfType<BalanceGameManager>(true);
#endif
        if (game == null || game.blue == null || game.red == null)
        {
            EditorUtility.DisplayDialog("Chibi Combat", "Open your existing ChibiBalanceArena scene first. Game Manager must reference both players.", "OK");
            return;
        }
        GameObject root = game.transform.root.gameObject;
        // Also restores HUD / camera if an older scene has lost its view.
        ChibiArenaUpgrade.ConfigureScene(root,game,game.blue,game.red);
        EditorUtility.SetDirty(game);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("Chibi Combat: health / combo / water+fire skills / double jump installed.");
        EditorUtility.DisplayDialog("Combat Upgrade Ready",
            "Health bars, punch combos, double jumps and water/fire skills are ready.\n\n" +
            "BLUE: A/D move, W double jump, F punch, G WATER\n" +
            "RED: Left/Right move, Up double jump, Right Shift punch, P FIRE\n\n" +
            "Press Play to test.", "OK");
    }

    // Called from Create or Rebuild Arena, Apply HUD, and the combat-only menu.
    public static void Configure(GameObject root, BalanceGameManager game, ArenaFighter blue, ArenaFighter red)
    {
        if (root == null || game == null || blue == null || red == null) return;
        Sprite water = ImportSprite(Root + "/Art/Skills/WaterOrb.png");
        Sprite fire = ImportSprite(Root + "/Art/Skills/FireOrb.png");
        Sprite white = ImportSprite(Root + "/Art/UI/WhiteSquare.png");
        blue.skillKey = KeyCode.G;
        red.skillKey = KeyCode.P;
        blue.skillSprite = water;
        red.skillSprite = fire;
        EditorUtility.SetDirty(blue);
        EditorUtility.SetDirty(red);

        Transform hud = root.transform.Find(CanvasName);
        if (hud == null)
        {
            Debug.LogWarning("Chibi Combat: saved HUD missing. Run Apply HUD, Zoom and VFX once.");
            return;
        }
        Transform oldBlue = hud.Find("Blue Combat Status");
        Transform oldRed = hud.Find("Red Combat Status");
        if (oldBlue != null) Object.DestroyImmediate(oldBlue.gameObject);
        if (oldRed != null) Object.DestroyImmediate(oldRed.gameObject);
        ChibiCombatHUD logic = hud.GetComponent<ChibiCombatHUD>();
        if (logic == null) logic = hud.gameObject.AddComponent<ChibiCombatHUD>();
        logic.game = game;

        Font font = GetFont();
        CreateSide(hud, logic, true, white, water, font);
        CreateSide(hud, logic, false, white, fire, font);

        Transform legend = hud.Find("Fixed Controls Bar/Controls Legend");
        if (legend != null)
        {
            Text txt = legend.GetComponent<Text>();
            if (txt != null)
            {
                txt.text = "BLUE: A/D MOVE  W DOUBLE JUMP  F PUNCH  G WATER       |       RED: ARROWS MOVE/JUMP  R-SHIFT PUNCH  P FIRE       |       R RESTART";
                txt.fontSize = 15;
                EditorUtility.SetDirty(txt);
            }
        }
        EditorUtility.SetDirty(logic);
        EditorUtility.SetDirty(hud);
    }

    private static Sprite ImportSprite(string path)
    {
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogWarning("Chibi Combat: image missing: " + path); return null; }
        if (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single
            || ti.spritePixelsPerUnit != 100 || ti.filterMode != FilterMode.Point)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.alphaIsTransparency = true;
            ti.filterMode = FilterMode.Point;
            ti.mipmapEnabled = false;
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Font GetFont()
    {
        Font f = null;
        try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
        catch (System.Exception) { }
        if (f == null)
        {
            try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); }
            catch (System.Exception) { }
        }
        if (f == null)
        {
            string[] ids = AssetDatabase.FindAssets("t:Font");
            if (ids.Length > 0) f = AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(ids[0]));
        }
        return f;
    }

    private static void CreateSide(Transform canvas, ChibiCombatHUD logic, bool isBlue,
        Sprite white, Sprite element, Font font)
    {
        Color accent = isBlue ? new Color(.25f,.64f,1f) : new Color(1f,.32f,.42f);
        GameObject card = Panel(isBlue ? "Blue Combat Status" : "Red Combat Status",
            canvas, new Color(.025f,.039f,.085f,.91f), white,
            new Vector2(isBlue ? 0f : 1f,1f), new Vector2(isBlue ? 0f : 1f,1f),
            new Vector2(472f,124f), new Vector2(isBlue ? 30f : -30f, -136f));
        Text name = Label("Player / Health",card.transform,font,
            isBlue ? "BLUE PLAYER" : "RED PLAYER",accent,18,
            new Vector2(.03f,.5f),new Vector2(.03f,.5f),new Vector2(195,28),new Vector2(0,36));
        Text hpLabel = Label("Health Number",card.transform,font,"HP 100 / 100",Color.white,17,
            new Vector2(.97f,.5f),new Vector2(.97f,.5f),new Vector2(170,29),new Vector2(0,36));
        Image hp = Meter("Health",card.transform,white,accent,new Vector2(432,18),new Vector2(0,8));
        Text comboLabel = Label("Combo Text",card.transform,font,"PUNCH COMBO  0 / 3",Color.white,15,
            new Vector2(.03f,.5f),new Vector2(.03f,.5f),new Vector2(240,25),new Vector2(0,-17));
        Image combo = Meter("Combo",card.transform,white,
            isBlue ? new Color(.45f,.89f,1f) : new Color(1f,.67f,.36f),
            new Vector2(190,11),new Vector2(117,-17));
        // The combo bar is a visual counter, not a timer. It fills 1/3 per successful hit.
        combo.fillAmount = 0;

        GameObject emblem = new GameObject("Skill Icon",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        emblem.transform.SetParent(card.transform,false);
        SetRect(emblem.GetComponent<RectTransform>(),new Vector2(.03f,.5f),new Vector2(.03f,.5f),
            new Vector2(29,29),new Vector2(0,-43));
        Image emblemImg = emblem.GetComponent<Image>();
        emblemImg.sprite = element;
        emblemImg.raycastTarget = false;

        Text skillLabel = Label("Skill Text",card.transform,font,
            isBlue ? "WATER [G]  READY!" : "FIRE [P]  READY!",Color.white,15,
            new Vector2(.03f,.5f),new Vector2(.03f,.5f),new Vector2(229,28),new Vector2(38,-43));
        Image skill = Meter("Skill Cooldown",card.transform,white,
            isBlue ? new Color(.2f,.79f,.96f) : new Color(1f,.47f,.24f),
            new Vector2(170,11),new Vector2(131,-43));
        if (isBlue)
        {
            logic.blueHealth = hp; logic.blueCombo = combo; logic.blueSkill = skill;
            logic.blueHealthText = hpLabel; logic.blueComboText = comboLabel; logic.blueSkillText = skillLabel;
        }
        else
        {
            logic.redHealth = hp; logic.redCombo = combo; logic.redSkill = skill;
            logic.redHealthText = hpLabel; logic.redComboText = comboLabel; logic.redSkillText = skillLabel;
        }
    }

    private static Image Meter(string name,Transform parent,Sprite square,Color col, Vector2 dims,Vector2 offset)
    {
        GameObject back = Panel(name+" Track", parent,new Color(.12f,.17f,.24f),square,
            new Vector2(.5f,.5f),new Vector2(.5f,.5f),dims,offset);
        GameObject inner = new GameObject(name+" Fill",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        inner.transform.SetParent(back.transform,false);
        RectTransform rt=inner.GetComponent<RectTransform>();
        rt.anchorMin=Vector2.zero; rt.anchorMax=Vector2.one;
        rt.offsetMin=new Vector2(2,2); rt.offsetMax=new Vector2(-2,-2);
        Image image=inner.GetComponent<Image>();
        image.sprite=square; image.type=Image.Type.Filled;
        image.fillMethod=Image.FillMethod.Horizontal;
        image.fillOrigin=0;
        image.color=col;
        image.fillAmount=1f;
        image.raycastTarget=false;
        return image;
    }

    private static GameObject Panel(string name,Transform parent,Color col,Sprite sprite,
        Vector2 anchor,Vector2 pivot,Vector2 size,Vector2 offset)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        go.transform.SetParent(parent,false);
        SetRect(go.GetComponent<RectTransform>(),anchor,pivot,size,offset);
        Image image=go.GetComponent<Image>();
        image.sprite=sprite; image.color=col; image.raycastTarget=false;
        return go;
    }
    private static Text Label(string name,Transform parent,Font font,string value,Color col,int size,
        Vector2 anchor,Vector2 pivot,Vector2 dims,Vector2 offset)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
        go.transform.SetParent(parent,false);
        SetRect(go.GetComponent<RectTransform>(),anchor,pivot,dims,offset);
        Text text=go.GetComponent<Text>();
        text.font=font; text.text=value; text.fontSize=size;
        text.fontStyle=FontStyle.Bold; text.color=col; text.alignment=TextAnchor.MiddleLeft;
        text.raycastTarget=false; text.horizontalOverflow=HorizontalWrapMode.Wrap;
        return text;
    }
    private static void SetRect(RectTransform rt,Vector2 anchor,Vector2 pivot,Vector2 size,Vector2 offset)
    {
        rt.anchorMin=rt.anchorMax=anchor;
        rt.pivot=pivot;
        rt.sizeDelta=size;
        rt.anchoredPosition=offset;
    }
}
#endif
