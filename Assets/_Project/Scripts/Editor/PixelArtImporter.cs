using UnityEditor;

namespace AbibacGame.Editor
{
    /// <summary>
    /// Règle d'import automatique des sprites pixel art : toute image déposée dans Art/Sprites est importée
    /// en Sprite, 16 pixels par unité, filtre Point (bords nets), sans compression ni mipmaps.
    /// Plus besoin de régler chaque image à la main dans l'Inspector.
    ///
    /// AssetPostprocessor : Unity appelle OnPreprocessTexture avant d'importer chaque texture.
    /// Pour réappliquer la règle à une image déjà importée : clic droit > Reimport.
    /// </summary>
    public sealed class PixelArtImporter : AssetPostprocessor
    {
        private const string SpritesFolder = "Assets/_Project/Art/Sprites";
        private const float PixelsPerUnit = 16f;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(SpritesFolder))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = UnityEngine.FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;

            // FullRect : nécessaire pour répéter une tuile (SpriteRenderer en mode Tiled, ex. le sol).
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = UnityEngine.SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }
    }
}
