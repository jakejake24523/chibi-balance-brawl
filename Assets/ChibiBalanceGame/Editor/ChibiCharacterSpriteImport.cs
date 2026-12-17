#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Applies only to the separate Blue/Red character frames; leaves arena/UI alone.
public class ChibiCharacterSpriteImport : AssetPostprocessor
{
    private static bool IsCharacter(string path)
    {
        return path.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) &&
            (path.StartsWith("Assets/ChibiBalanceGame/Art/Blue/") ||
             path.StartsWith("Assets/ChibiBalanceGame/Art/Red/"));
    }

    private void OnPreprocessTexture()
    {
        if (!IsCharacter(assetPath)) return;
        TextureImporter importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100f;
        importer.alphaSource = TextureImporterAlphaSource.FromInput;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.maxTextureSize = 2048;
        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spritePivot = new Vector2(0.5f, 0.5f);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
    }

    [MenuItem("Tools/Chibi Balance Game/Reimport Corrected Character Frames")]
    public static void ReimportCharacters()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D",
            new[] { "Assets/ChibiBalanceGame/Art/Blue", "Assets/ChibiBalanceGame/Art/Red" });
        int count = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!IsCharacter(path)) continue;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            count++;
        }
        Debug.Log("Reimported " + count + " corrected character frames. Existing scene and camera preserved.");
    }
}
#endif
