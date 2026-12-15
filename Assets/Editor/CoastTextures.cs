using UnityEditor;

public sealed class CoastTextures : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Coast/")) return;
        var texture = (TextureImporter)assetImporter;
        texture.textureType = TextureImporterType.Default;
        texture.npotScale = TextureImporterNPOTScale.None;
        texture.alphaIsTransparency = true;
        texture.mipmapEnabled = true;
        texture.wrapMode = UnityEngine.TextureWrapMode.Clamp;
        texture.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
