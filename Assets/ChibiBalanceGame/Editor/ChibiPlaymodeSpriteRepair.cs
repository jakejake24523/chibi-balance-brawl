#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Reconnects every sprite reference to the PNGs already in the Assets folder.
// Use this if players appear in Edit Mode but disappear after clicking Play.
public static class ChibiPlaymodeSpriteRepair
{
    const string Art = "Assets/ChibiBalanceGame/Art";

    [MenuItem("Tools/Chibi Balance Game/Fix Invisible Characters (Play Mode)")]
    public static void FixCurrentScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Chibi Sprite Fix", "Stop Play Mode before running this repair.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
#if UNITY_2023_1_OR_NEWER
        BalanceGameManager match = Object.FindFirstObjectByType<BalanceGameManager>(FindObjectsInactive.Include);
#else
        BalanceGameManager match = Object.FindObjectOfType<BalanceGameManager>(true);
#endif
        if (match == null || match.blue == null || match.red == null)
        {
            EditorUtility.DisplayDialog("Chibi Sprite Fix", "Open ChibiBalanceArena.unity and check that Game Manager references both players.", "OK");
            return;
        }
        ChibiArenaVisibilityFix.RepairArena(match.transform.root.gameObject, match);
        bool ok = ReconnectPlayers(match);
        EditorUtility.SetDirty(match);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        SceneView.RepaintAll();
        EditorUtility.DisplayDialog("Chibi Sprite Fix",
            ok ? "Restored and reconnected the 96 blue/red animation frames. Save and press Play."
               : "Some animation PNGs are missing. Check the Console for the exact path, and verify the Art folder is imported.", "OK");
    }

    // Also called automatically when Create/Rebuild or Apply Combat Upgrade runs.
    public static bool ReconnectPlayers(BalanceGameManager match)
    {
        if (match == null) return false;
        bool blue = Reconnect(match.blue, "Blue");
        bool red = Reconnect(match.red, "Red");
        return blue && red;
    }

    static bool Reconnect(ArenaFighter fighter, string color)
    {
        if (fighter == null)
        {
            Debug.LogError("Chibi Sprite Fix: Missing " + color + " fighter.");
            return false;
        }
        SpriteFramePlayer player = fighter.visuals != null ? fighter.visuals :
            fighter.GetComponentInChildren<SpriteFramePlayer>(true);
        if (player == null)
        {
            Debug.LogError("Chibi Sprite Fix: Missing SpriteFramePlayer under " + fighter.name);
            return false;
        }
        fighter.visuals = player;
        bool ok = true;
        player.idle = GetFrames(color, "Idle", ref ok);
        player.walk = GetFrames(color, "Walk", ref ok);
        player.jump = GetFrames(color, "Jump", ref ok);
        player.hurt = GetFrames(color, "Hurt", ref ok);
        player.punch = GetFrames(color, "Punch", ref ok);
        player.skill = GetFrames(color, "Skill", ref ok);

        player.gameObject.SetActive(true);
        player.enabled = true;
        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        if (sr == null) sr = player.gameObject.AddComponent<SpriteRenderer>();
        sr.enabled = true;
        sr.sortingOrder = 4;
        sr.sortingLayerName = "Default";
        sr.sprite = player.idle[0] != null ? player.idle[0] : sr.sprite;
        Color tint = sr.color;
        tint.a = 1f;
        sr.color = tint;
        player.transform.localPosition = Vector3.zero;
        if (player.transform.localScale.sqrMagnitude < .001f)
            player.transform.localScale = new Vector3(.69f,.69f,1f);
        EditorUtility.SetDirty(sr);
        EditorUtility.SetDirty(player);
        EditorUtility.SetDirty(fighter);
        return ok;
    }

    static Sprite[] GetFrames(string color, string movement, ref bool valid)
    {
        Sprite[] frames = new Sprite[8];
        for (int i = 0; i < frames.Length; i++)
        {
            string path = Art + "/" + color + "/" + movement + "/" +
                movement.ToLowerInvariant() + "_" + (i + 1).ToString("00") + ".png";
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null)
            {
                valid = false;
                Debug.LogError("Chibi Sprite Fix: Missing PNG at " + path);
                continue;
            }
            if (ti.textureType != TextureImporterType.Sprite ||
                ti.spriteImportMode != SpriteImportMode.Single)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.SaveAndReimport();
            }
            frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (frames[i] == null)
            {
                valid = false;
                Debug.LogError("Chibi Sprite Fix: PNG is not an imported Sprite: " + path);
            }
        }
        return frames;
    }
}
#endif
