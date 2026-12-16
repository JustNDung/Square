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
        // Squeezing the middle of a nine-slice down to a few pixels can sample
        // transparent corners from lower mip levels and break the button outline.
        texture.GetSourceTextureWidthAndHeight(out int width, out int height);
        texture.mipmapEnabled = width != 128 || height != 128;
        texture.wrapMode = UnityEngine.TextureWrapMode.Clamp;
        texture.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
