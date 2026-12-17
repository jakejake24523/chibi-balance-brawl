#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Safe edit-mode repair. Does not rebuild the arena or replace gameplay scripts.
public static class ChibiArenaVisibilityFix
{
    private const string ArtRoot = "Assets/ChibiBalanceGame/Art";

    [MenuItem("Tools/Chibi Balance Game/Fix Invisible Players and Platform (Current Scene)")]
    public static void FixCurrentScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Chibi Visibility Fix", "Stop Play Mode before repairing the arena.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

#if UNITY_2023_1_OR_NEWER
        BalanceGameManager match = Object.FindFirstObjectByType<BalanceGameManager>(FindObjectsInactive.Include);
#else
        BalanceGameManager match = Object.FindObjectOfType<BalanceGameManager>(true);
#endif
        if (match == null)
        {
            EditorUtility.DisplayDialog("Chibi Visibility Fix", "Couldn't find BalanceGameManager. Open ChibiBalanceArena.unity in the Scenes folder first.", "OK");
            return;
        }

        GameObject root = match.transform.root.gameObject;
        RepairArena(root, match);

        // Save AFTER objects have been restored (no new scene is created).
        Physics2D.SyncTransforms();
        EditorUtility.SetDirty(root);
        EditorUtility.SetDirty(match);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        SceneView.RepaintAll();
        Debug.Log("Chibi Arena: corrected camera, sorting orders and active arena objects. Check Game view.");
        EditorUtility.DisplayDialog("Chibi Visibility Fix", "Camera and arena objects restored. The fixed scoreboard and effects are preserved. Check Game view and press Play.", "OK");
    }

    // Also used automatically by Apply HUD/Zoom/VFX and by the fresh scene builder.
    // This method edits existing objects; it does NOT delete or recreate players.
    public static void RepairArena(GameObject root, BalanceGameManager match)
    {
        if (root == null || match == null) return;
        root.SetActive(true);
        match.gameObject.SetActive(true);
        match.enabled = true;

        // The source game keeps its 2D characters at Z=0, with its background at Z=5.
        // A camera at Z>=0 can show ONLY the background, hiding both characters and beam.
        Camera cam = null;
        Transform cameraNode = FindChild(root.transform, "Main Camera");
        if (cameraNode != null) cam = cameraNode.GetComponent<Camera>();
        if (cam == null) cam = root.GetComponentInChildren<Camera>(true);
        if (cam == null)
        {
            EditorUtility.DisplayDialog("Chibi Visibility Fix", "Couldn't find Main Camera beneath CHIBI BALANCE BRAWL. Check your Hierarchy.", "OK");
            return;
        }
        cam.gameObject.SetActive(true);
        cam.enabled = true;
        cam.gameObject.tag = "MainCamera";
        cam.transform.SetPositionAndRotation(new Vector3(0, 0, -10), Quaternion.identity);
        cam.orthographic = true;
        cam.orthographicSize = 7.7f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;
        cam.cullingMask = ~0; // Everything
        // Render after any leftover default/old cameras in this Unity scene.
        cam.depth = 100f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.02f, .025f, .06f, 1f);
        EditorUtility.SetDirty(cam);

        // Re-establish a known good layer and drawing order.
        Transform backdrop = FindChild(root.transform, "Midnight Background - Blue / Red");
        if (backdrop != null)
        {
            backdrop.gameObject.SetActive(true);
            backdrop.gameObject.layer = 0;
            backdrop.position = new Vector3(0, 0, 5);
            SpriteRenderer image = backdrop.GetComponent<SpriteRenderer>();
            if (image != null)
            {
                SetRenderer(image, -100, ArtRoot + "/Background/NightArena.png");
                if (image.sprite != null)
                {
                    Vector2 dimensions = image.sprite.bounds.size;
                    backdrop.localScale = new Vector3(30f / dimensions.x, 17f / dimensions.y, 1f);
                }
            }
        }

        Transform ball = FindChild(root.transform, "Ball - stationary fulcrum");
        if (ball == null) ball = FindChild(root.transform, "Ball");
        if (ball != null)
        {
            ball.gameObject.SetActive(true);
            ball.gameObject.layer = 0;
            ball.position = new Vector3(0, -1.02f, 0);
            SpriteRenderer sr = ball.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                SetRenderer(sr, 1, ArtRoot + "/Objects/Ball.png");
                if (sr.sprite != null)
                {
                    float s = 2.65f / sr.sprite.bounds.size.x;
                    ball.localScale = new Vector3(s, s, 1);
                }
            }
        }
        else Debug.LogWarning("Chibi Visibility Fix: couldn't find the Ball object; verify scene hierarchy.");

        if (match.platform != null)
        {
            match.platform.gameObject.SetActive(true);
            match.platform.gameObject.layer = 0;
            match.platform.transform.position = new Vector3(0, .4f, 0);
            match.platform.transform.rotation = Quaternion.identity;
            SpriteRenderer sr = match.platform.GetComponent<SpriteRenderer>();
            if (sr != null) SetRenderer(sr, 2, ArtRoot + "/Objects/Platform.png");
        }
        else Debug.LogWarning("Chibi Visibility Fix: Game Manager has no platform reference.");

        RestorePlayer(match.blue, true);
        RestorePlayer(match.red, false);
        Physics2D.SyncTransforms();
        EditorUtility.SetDirty(root);
        EditorUtility.SetDirty(match);
    }

    private static void RestorePlayer(ArenaFighter player, bool isBlue)
    {
        if (player == null)
        {
            Debug.LogWarning("Chibi Visibility Fix: missing " + (isBlue ? "Blue" : "Red") + " player reference on Game Manager.");
            return;
        }
        player.gameObject.SetActive(true);
        player.enabled = true;
        player.gameObject.layer = 0;
        player.transform.position = new Vector3(isBlue ? -3.3f : 3.3f, 1.56f, 0f);
        player.transform.rotation = Quaternion.identity;
        player.transform.localScale = new Vector3(isBlue ? 1 : -1, 1, 1);
        if (player.visuals == null)
            player.visuals = player.GetComponentInChildren<SpriteFramePlayer>(true);
        if (player.visuals != null)
        {
            player.visuals.gameObject.SetActive(true);
            player.visuals.enabled = true;
            SpriteRenderer sprite = player.visuals.GetComponent<SpriteRenderer>();
            if (sprite != null)
            {
                string color = isBlue ? "Blue" : "Red";
                SetRenderer(sprite, 4, ArtRoot + "/" + color + "/Idle/idle_01.png");
                player.visuals.transform.localPosition = Vector3.zero;
                if (player.visuals.transform.localScale.sqrMagnitude < .001f)
                    player.visuals.transform.localScale = new Vector3(.69f, .69f, 1f);
            }
        }
        EditorUtility.SetDirty(player);
    }

    private static void SetRenderer(SpriteRenderer renderer, int sorting, string fallbackSpritePath)
    {
        renderer.gameObject.SetActive(true);
        renderer.enabled = true;
        renderer.gameObject.layer = 0;
        renderer.sortingLayerName = "Default";
        renderer.sortingOrder = sorting;
        Color tint = renderer.color;
        tint.a = 1f;
        renderer.color = tint;
        if (renderer.sprite == null)
        {
            renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(fallbackSpritePath);
            if (renderer.sprite == null)
                Debug.LogWarning("Chibi Visibility Fix: sprite not found at " + fallbackSpritePath);
        }
        EditorUtility.SetDirty(renderer);
    }

    private static Transform FindChild(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;
            Transform found = FindChild(child, name);
            if (found != null) return found;
        }
        return null;
    }
}
#endif
