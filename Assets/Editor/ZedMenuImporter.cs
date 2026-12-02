using UnityEditor;
using UnityEngine;

// Règle automatiquement l'import des images placées dans un dossier "ZedMenu" :
// Sprite, qualité maximale, et bordures de découpe (9-slice) pour les boutons Btn_*.
public class ZedMenuImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Contains("/ZedMenu/")) return;
        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.filterMode = FilterMode.Bilinear;
        ti.maxTextureSize = 4096;
        ti.textureCompression = TextureImporterCompression.Uncompressed;

        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spritePixelsPerUnit = 100f;
        string file = System.IO.Path.GetFileName(assetPath);
        s.spriteBorder = file.StartsWith("Btn_") ? new Vector4(44f, 44f, 44f, 44f) : Vector4.zero;
        ti.SetTextureSettings(s);
    }

    [MenuItem("ZED-LAB/Reimporter les images du menu")]
    static void Reimport()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.Contains("/ZedMenu/")) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        Debug.Log("ZED-LAB : images du menu réimportées.");
    }
}
