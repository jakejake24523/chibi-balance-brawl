#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static class ChibiBalanceSceneBuilder
{
    const string Root = "Assets/ChibiBalanceGame";
    const string Art = Root + "/Art";
    const string SceneFile = Root + "/Scenes/ChibiBalanceArena.unity";

    [MenuItem("Tools/Chibi Balance Game/Create or Rebuild Arena")]
    public static void Create()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        SetupSpriteImporters();
        Scene arena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject gameRoot = new GameObject("CHIBI BALANCE BRAWL");

        MakeCamera(gameRoot.transform);
        MakeBackdrop(gameRoot.transform);
        GameObject ball = MakeBall(gameRoot.transform);
        BalancePlatform2D platform = MakePlatform(gameRoot.transform);
        BalanceGameManager game = new GameObject("Game Manager").AddComponent<BalanceGameManager>();
        game.transform.SetParent(gameRoot.transform);
        ArenaFighter blue = MakeFighter(gameRoot.transform, true, game);
        ArenaFighter red = MakeFighter(gameRoot.transform, false, game);

        game.blue = blue;
        game.red = red;
        game.platform = platform;
        platform.blue = blue;
        platform.red = red;

        ChibiArenaUpgrade.ConfigureScene(gameRoot, game, blue, red);

        // Ball is intentionally a decorative sprite, not another collidable platform.
        ball.name = "Ball - stationary fulcrum";
        EditorSceneManager.MarkSceneDirty(arena);
        EditorSceneManager.SaveScene(arena, SceneFile);

        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool found = false;
        foreach (EditorBuildSettingsScene s in scenes)
            if (s.path == SceneFile) found = true;
        if (!found) scenes.Add(new EditorBuildSettingsScene(SceneFile, true));
        EditorBuildSettings.scenes = scenes.ToArray();

        Selection.activeGameObject = gameRoot;
        Debug.Log("Chibi Balance Arena created! Press Play. Scene: " + SceneFile);
        if (!Application.isBatchMode) EditorUtility.DisplayDialog("Chibi Balance Brawl",
            "Game scene is ready! Press the Play button.\n\nBlue: A/D, W double jump, F punch combo, G water.\nRed: Arrow keys + Up double jump, Right Shift punch combo, P fire.\nIf a player falls, that player chooses YES or NO before play continues.\nY = Yes, N = No; R = restart match when not answering.", "Play!");
    }

    private static void SetupSpriteImporters()
    {
        string[] paths = AssetDatabase.FindAssets("t:Texture2D", new[] { Art });
        foreach (string guid in paths)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".png")) continue;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;
            bool background = path.Contains("/Background/");
            FilterMode filter = background ? FilterMode.Bilinear : FilterMode.Point;
            bool update = importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single ||
                importer.spritePixelsPerUnit != 100 || importer.filterMode != filter;
            if (!update) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.alphaIsTransparency = !background;
            importer.filterMode = filter;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }
    }

    private static Sprite SpriteAt(string relative)
    {
        string path = Art + "/" + relative + ".png";
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) Debug.LogError("Cannot load sprite: " + path);
        return sprite;
    }

    private static void MakeCamera(Transform parent)
    {
        GameObject go = new GameObject("Main Camera");
        go.transform.parent = parent;
        go.transform.position = new Vector3(0f, 0f, -10f);
        go.tag = "MainCamera";
        Camera cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 7.7f;
        cam.depth = 100f;
        cam.cullingMask = ~0;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.022f, .025f, .062f);
        go.AddComponent<AudioListener>();
    }

    private static void MakeBackdrop(Transform parent)
    {
        GameObject go = new GameObject("Midnight Background - Blue / Red");
        go.transform.parent = parent;
        SpriteRenderer renderer2D = go.AddComponent<SpriteRenderer>();
        renderer2D.sprite = SpriteAt("Background/NightArena");
        renderer2D.sortingOrder = -100;
        if (renderer2D.sprite != null)
        {
            // Fills the 16:9 view; wider/narrower screens crop naturally.
            Vector2 size = renderer2D.sprite.bounds.size;
            go.transform.localScale = new Vector3(30.0f/size.x, 17.0f/size.y, 1f);
        }
        go.transform.position = new Vector3(0f, 0f, 5f);
    }

    private static GameObject MakeBall(Transform parent)
    {
        GameObject ball = new GameObject("Ball");
        ball.transform.parent = parent;
        ball.transform.position = new Vector3(0f, -1.02f, 0f);
        SpriteRenderer sr = ball.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteAt("Objects/Ball");
        sr.sortingOrder = 1;
        if (sr.sprite != null)
        {
            float s = 2.65f / sr.sprite.bounds.size.x;
            ball.transform.localScale = new Vector3(s,s,1);
        }
        return ball;
    }

    private static BalancePlatform2D MakePlatform(Transform parent)
    {
        GameObject platform = new GameObject("Tilting Platform");
        platform.transform.parent = parent;
        platform.transform.position = new Vector3(0f, .4f, 0f);
        SpriteRenderer sr = platform.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteAt("Objects/Platform");
        sr.sortingOrder = 2;
        Vector2 sourceSize = sr.sprite != null ? sr.sprite.bounds.size : new Vector2(7.68f, .72f);
        platform.transform.localScale = new Vector3(10.8f/sourceSize.x, .70f/sourceSize.y, 1f);
        BoxCollider2D box = platform.AddComponent<BoxCollider2D>();
        box.size = new Vector2(sourceSize.x * .985f, sourceSize.y * .59f);
        box.sharedMaterial = MakeSurfaceMaterial();

        Rigidbody2D body = platform.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0f;
        body.mass = 13f;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
#if UNITY_6000_0_OR_NEWER
        body.angularDamping = 0.8f;
#else
        body.angularDrag = 0.8f;
#endif
        HingeJoint2D hinge = platform.AddComponent<HingeJoint2D>();
        hinge.autoConfigureConnectedAnchor = false;
        hinge.anchor = Vector2.zero;
        hinge.connectedAnchor = new Vector2(0f, .4f); // pinned to the ball's top
        hinge.useLimits = true;
        JointAngleLimits2D limits = new JointAngleLimits2D();
        limits.min = -23f;
        limits.max = 23f;
        hinge.limits = limits;
        BalancePlatform2D balance = platform.AddComponent<BalancePlatform2D>();
        return balance;
    }

    private static PhysicsMaterial2D MakeSurfaceMaterial()
    {
        string path = Root + "/Art/Objects/PlatformFriction.physicsMaterial2D";
        PhysicsMaterial2D material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (material == null)
        {
            material = new PhysicsMaterial2D("PlatformFriction");
            material.friction = 0.75f;
            material.bounciness = 0f;
            AssetDatabase.CreateAsset(material, path);
        }
        return material;
    }

    private static ArenaFighter MakeFighter(Transform parent, bool isBlue, BalanceGameManager match)
    {
        string color = isBlue ? "Blue" : "Red";
        string name = isBlue ? "Player 1 - Dark Blue" : "Player 2 - Dark Red";
        GameObject go = new GameObject(name);
        go.transform.parent = parent;
        go.transform.position = new Vector3(isBlue ? -3.3f : 3.3f, 1.56f, 0f);
        go.transform.localScale = new Vector3(isBlue ? 1f : -1f, 1f, 1f);

        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.mass = 1.0f;
        body.gravityScale = 2.0f;
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
#if UNITY_6000_0_OR_NEWER
        body.linearDamping = .75f;
#else
        body.drag = .75f;
#endif
        CapsuleCollider2D collider2D = go.AddComponent<CapsuleCollider2D>();
        collider2D.direction = CapsuleDirection2D.Vertical;
        collider2D.size = new Vector2(.91f, 1.64f);
        collider2D.sharedMaterial = MakePlayerMaterial();

        ChibiCharacterController2DP2 motor = go.AddComponent<ChibiCharacterController2DP2>();
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(go.transform);
        groundCheck.transform.localPosition = new Vector3(0f,-.91f,0f);
        GameObject ceilingCheck = new GameObject("CeilingCheck");
        ceilingCheck.transform.SetParent(go.transform);
        ceilingCheck.transform.localPosition = new Vector3(0f,.83f,0f);
        SerializedObject data = new SerializedObject(motor);
        data.FindProperty("m_JumpForce").floatValue = 385f;
        data.FindProperty("m_AirControl").boolValue = true;
        data.FindProperty("m_WhatIsGround").intValue = 1; // default layer, filtered to the beam inside controller
        data.FindProperty("m_GroundCheck").objectReferenceValue = groundCheck.transform;
        data.FindProperty("m_CeilingCheck").objectReferenceValue = ceilingCheck.transform;
        data.FindProperty("m_MovementSmoothing").floatValue = .048f;
        data.ApplyModifiedPropertiesWithoutUndo();
        motor.m_FacingRight = isBlue;

        GameObject gfx = new GameObject("Animated Sprite - 8 Frames Per Movement");
        gfx.transform.SetParent(go.transform);
        gfx.transform.localPosition = Vector3.zero;
        gfx.transform.localScale = new Vector3(.69f,.69f,1f);
        SpriteRenderer render = gfx.AddComponent<SpriteRenderer>();
        render.sortingOrder = 4;
        SpriteFramePlayer animator = gfx.AddComponent<SpriteFramePlayer>();
        animator.idle = Frames(color,"Idle");
        animator.walk = Frames(color,"Walk");
        animator.jump = Frames(color,"Jump");
        animator.hurt = Frames(color,"Hurt");
        render.sprite = animator.idle[0];

        ArenaFighter fighter = go.AddComponent<ArenaFighter>();
        fighter.isBlue = isBlue;
        fighter.match = match;
        fighter.motor = motor;
        fighter.visuals = animator;
        fighter.moveLeft = isBlue ? KeyCode.A : KeyCode.LeftArrow;
        fighter.moveRight = isBlue ? KeyCode.D : KeyCode.RightArrow;
        fighter.jumpKey = isBlue ? KeyCode.W : KeyCode.UpArrow;
        fighter.pushKey = isBlue ? KeyCode.F : KeyCode.RightShift;
        fighter.skillKey = isBlue ? KeyCode.G : KeyCode.P;
        return fighter;
    }

    private static PhysicsMaterial2D MakePlayerMaterial()
    {
        string path = Root + "/Art/Objects/PlayerFriction.physicsMaterial2D";
        PhysicsMaterial2D material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (material == null)
        {
            material = new PhysicsMaterial2D("PlayerFriction");
            material.friction = .5f;
            material.bounciness = 0f;
            AssetDatabase.CreateAsset(material,path);
        }
        return material;
    }

    private static Sprite[] Frames(string color, string animation)
    {
        Sprite[] frames = new Sprite[8];
        for (int i=0;i<8;i++)
            frames[i] = SpriteAt(color + "/" + animation + "/" + animation.ToLowerInvariant() + "_" + (i+1).ToString("00"));
        return frames;
    }
}
#endif
