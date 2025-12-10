using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using UnityEditor.AssetImporters;
using System.IO;
using System.Linq;

public class CreateAnimatedTiles
{
    [MenuItem("Assets/Custom/CreateAnimatedTiles")]
    public static void Run()
    {
        Object[] selectedObjects = Selection.GetFiltered(typeof(Texture2D), SelectionMode.Assets);

        foreach (Object obj in selectedObjects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);

            // Get all sprites sorted by name (since sliced sprites are named textureName_0, textureName_1, etc.)
            Sprite[] sprites = assets
                .OfType<Sprite>()
                .OrderBy(s => s.name)
                .ToArray();

            if (sprites.Length == 0)
            {
                Debug.LogWarning($"No sprites found in: {path}");
                continue;
            }

            // Create a new AnimatedTile
            AnimatedTile animatedTile = ScriptableObject.CreateInstance<AnimatedTile>();
            animatedTile.m_AnimatedSprites = sprites;
            animatedTile.m_MinSpeed = 3f;
            animatedTile.m_MaxSpeed = 3f;
            animatedTile.m_TileColliderType = UnityEngine.Tilemaps.Tile.ColliderType.None;

            // Save the tile asset
            string directory = Path.GetDirectoryName(path) + "/Tiles";
            Directory.CreateDirectory(directory);
            string textureName = Path.GetFileNameWithoutExtension(path);
            string tilePath = AssetDatabase.GenerateUniqueAssetPath($"{directory}/{textureName}_AnimatedTile.asset");

            AssetDatabase.CreateAsset(animatedTile, tilePath);
            Debug.Log($"Created AnimatedTile: {tilePath}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    [MenuItem("Assets/Custom/CreateAnimatedTiles", true)]
    private static bool ValidateMenu()
    {
        return Selection.GetFiltered(typeof(Texture2D), SelectionMode.Assets).Length > 0;
    }
}
