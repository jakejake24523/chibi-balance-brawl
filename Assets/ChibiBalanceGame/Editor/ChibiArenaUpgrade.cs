#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Adds a saved Screen-Space HUD and VFX to the CURRENT scene without
// destroying the players, existing scene hierarchy or other user edits.
public static class ChibiArenaUpgrade
{
    const string HudName = "Fixed HUD (visible in Edit Mode)";

    [MenuItem("Tools/Chibi Balance Game/Apply HUD, Zoom and VFX (Current Scene)")]
    public static void UpgradeOpenScene()
    {
        if (Application.isPlaying)
        {
            EditorUtility.DisplayDialog("Chibi Arena Upgrade", "Stop Play Mode before applying the scene upgrade.", "OK");
            return;
        }

#if UNITY_2023_1_OR_NEWER
        BalanceGameManager game = Object.FindFirstObjectByType<BalanceGameManager>();
#else
        BalanceGameManager game = Object.FindObjectOfType<BalanceGameManager>();
#endif
        if (game == null || game.blue == null || game.red == null)
        {
            EditorUtility.DisplayDialog("Chibi Arena Upgrade", "Open your ChibiBalanceArena scene first. The scene must contain a Game Manager with Blue and Red fighters.", "OK");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Transform parent = game.transform.parent;
        GameObject root = parent != null ? parent.gameObject : game.gameObject;
        ConfigureScene(root,game,game.blue,game.red);
        EditorUtility.SetDirty(game);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Selection.activeGameObject = root;
        EditorUtility.DisplayDialog("Chibi Arena Upgrade",
            "Applied successfully!\n\n- Fixed scoreboard/title in Scene and Game views\n- Zoomed-out camera at correct depth\n- Restored character, beam and ball visibility\n- Adjusted background size\n- Walk, jump, land, punch, hit and idle VFX\n- Health, combo, double jump and water / fire skills\n\nYou can now press Play.","OK");
    }

    public static void ConfigureScene(GameObject root, BalanceGameManager game, ArenaFighter blue, ArenaFighter red)
    {
        if (root == null || game == null) return;
        Camera cam = FindCamera(root);
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 7.7f; // Wider view of the arena than the original 6.0f.
            EditorUtility.SetDirty(cam);
        }

        Transform backdrop = FindRecursive(root.transform,"Midnight Background - Blue / Red");
        if (backdrop != null)
        {
            SpriteRenderer sr = backdrop.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                Vector2 size=sr.sprite.bounds.size;
                backdrop.localScale = new Vector3(30.0f/size.x,17.0f/size.y,1f);
            }
        }

        if (blue != null) SetupEffects(blue,true);
        if (red != null) SetupEffects(red,false);
        // Repair the camera and sprite drawing order as part of the existing
        // upgrade operation. Previously the HUD could be visible while the arena
        // was hidden by a misplaced camera or incorrect sprite order.
        ChibiArenaVisibilityFix.RepairArena(root, game);
        // Critical: import/scene updates can leave the SpriteFramePlayer arrays
        // unassigned. At Play start, ResetAnimation otherwise clears the sprite.
        ChibiPlaymodeSpriteRepair.ReconnectPlayers(game);
        CreateCanvas(root,game);
        // Keep the combat health / combo / skill meters in the saved HUD too.
        ChibiCombatSceneUpgrade.Configure(root,game,blue,red);
        ChibiDesktopEnhancement.Configure(root,game);
    }

    private static void SetupEffects(ArenaFighter fighter, bool blue)
    {
        ChibiMovementVFX vfx=fighter.GetComponent<ChibiMovementVFX>();
        if (vfx == null) vfx=fighter.gameObject.AddComponent<ChibiMovementVFX>();
        vfx.fighter=fighter;
        vfx.isBlue=blue;
        fighter.effects=vfx;
        EditorUtility.SetDirty(fighter);
        EditorUtility.SetDirty(vfx);
    }

    private static Camera FindCamera(GameObject root)
    {
        Camera cam = root.GetComponentInChildren<Camera>(true);
        return cam != null ? cam : Camera.main;
    }

    private static Transform FindRecursive(Transform parent, string find)
    {
        foreach (Transform child in parent)
        {
            if (child.name == find) return child;
            Transform nested = FindRecursive(child,find);
            if (nested != null) return nested;
        }
        return null;
    }

    private static Font GetAvailableFont()
    {
        Font font = null;
        // Unity 6 uses LegacyRuntime.ttf; older editors often ship Arial.ttf.
        try { font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
        catch (System.Exception) { }
        if (font == null)
        {
            try { font=Resources.GetBuiltinResource<Font>("Arial.ttf"); }
            catch (System.Exception) { }
        }
        if (font == null)
        {
            string[] ids=AssetDatabase.FindAssets("t:Font");
            if (ids.Length > 0)
                font=AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(ids[0]));
        }
        if (font==null) Debug.LogWarning("Chibi Balance: No Font found for Canvas Text. Import a Font and assign it to the HUD Text components.");
        return font;
    }

    private static void CreateCanvas(GameObject root, BalanceGameManager game)
    {
        Transform existing=root.transform.Find(HudName);
        if (existing != null) Object.DestroyImmediate(existing.gameObject);

        GameObject go = new GameObject(HudName,typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
        go.transform.SetParent(root.transform,false);
        go.layer=LayerMask.NameToLayer("UI") >=0 ? LayerMask.NameToLayer("UI") : 0;
        Canvas canvas=go.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=100;
        CanvasScaler scaler=go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1600,900);
        scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight=.5f;
        Font font=GetAvailableFont();

        GameObject header=Panel("Scoreboard Background",go.transform,new Color(.025f,.041f,.093f,.88f),
            new Vector2(.5f,1f),new Vector2(.5f,1f),new Vector2(890,101),new Vector2(0,-19));
        Panel("Blue Accent",header.transform,new Color(.19f,.55f,.93f,.96f),
            new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(6,82),new Vector2(7,0));
        Panel("Red Accent",header.transform,new Color(.90f,.25f,.39f,.96f),
            new Vector2(1,.5f),new Vector2(1,.5f),new Vector2(6,82),new Vector2(-7,0));

        game.blueScoreHUD=MakeText("Blue Score",header.transform,font,"BLUE  0",new Color(.43f,.78f,1f),34,
            new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(255,55),new Vector2(-298,-7));
        game.redScoreHUD=MakeText("Red Score",header.transform,font,"0  RED",new Color(1f,.52f,.62f),34,
            new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(255,55),new Vector2(298,-7));
        game.gameTitleHUD=MakeText("Fixed Game Title",header.transform,font,"BALANCE BRAWL",new Color(.95f,.97f,1f),31,
            new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(340,53),new Vector2(0,12));
        MakeText("Match Goal",header.transform,font,"FIRST TO 5  •  STAY ON THE BEAM",new Color(.59f,.71f,.88f),15,
            new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(335,28),new Vector2(0,-24));

        GameObject footer=Panel("Fixed Controls Bar",go.transform,new Color(.025f,.041f,.093f,.85f),
            new Vector2(.5f,0f),new Vector2(.5f,0f),new Vector2(1320,56),new Vector2(0,19));
        MakeText("Controls Legend",footer.transform,font,
            "BLUE  A / D Move  •  W Jump  •  F Shove      |      RED  ← → Move  •  ↑ Jump  •  Right Shift Shove      |      R Restart",
            new Color(.86f,.91f,1f),19,
            new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(1290,48),Vector2.zero);
        EditorUtility.SetDirty(go);
    }

    private static GameObject Panel(string name, Transform parent, Color color,
        Vector2 anchor, Vector2 pivot, Vector2 size, Vector2 offset)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=anchor;
        rt.anchorMax=anchor;
        rt.pivot=pivot;
        rt.sizeDelta=size;
        rt.anchoredPosition=offset;
        Image bg=go.GetComponent<Image>();
        bg.color=color;
        bg.raycastTarget=false;
        return go;
    }

    private static Text MakeText(string name,Transform parent,Font font,string content,Color color,int fontSize,
        Vector2 anchor,Vector2 pivot,Vector2 size,Vector2 offset)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
        go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=anchor;
        rt.anchorMax=anchor;
        rt.pivot=pivot;
        rt.sizeDelta=size;
        rt.anchoredPosition=offset;
        Text txt=go.GetComponent<Text>();
        txt.font=font;
        txt.fontSize=fontSize;
        txt.fontStyle=FontStyle.Bold;
        txt.alignment=TextAnchor.MiddleCenter;
        txt.color=color;
        txt.text=content;
        txt.horizontalOverflow=HorizontalWrapMode.Wrap;
        txt.verticalOverflow=VerticalWrapMode.Overflow;
        txt.raycastTarget=false;
        return txt;
    }
}
#endif
