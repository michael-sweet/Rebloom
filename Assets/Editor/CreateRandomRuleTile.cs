using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class CreateRandomRuleTile
{
    [MenuItem("Assets/Custom/CreateRandomRuleTile")]
    public static void CreateRuleTileWithRandomSprites()
    {
        List<Sprite> selectedSprites = new();
        foreach (Texture2D selectedTexture in Selection.GetFiltered<Texture2D>(SelectionMode.Assets))
        {
            string _path = AssetDatabase.GetAssetPath(selectedTexture);
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(_path);
            selectedSprites.Add(assets.OfType<Sprite>().ToList()[0]);
        }
        if (selectedSprites.Count == 0)
            {
                Debug.LogWarning("Select one or more sprites to create a RuleTile.");
                return;
            }

        // Create RuleTile instance
        RuleTile ruleTile = ScriptableObject.CreateInstance<RuleTile>();

        RuleTile.TilingRule rule = new()
        {
            m_Output = RuleTile.TilingRuleOutput.OutputSprite.Random,
            m_Sprites = selectedSprites.ToArray(),
        };

        ruleTile.m_TilingRules.Add(rule);

        // Save the RuleTile as an asset
        string folderPath = GetSelectedFolderPath();
        string path = AssetDatabase.GenerateUniqueAssetPath($"{folderPath}/RandomRuleTile.asset");

        AssetDatabase.CreateAsset(ruleTile, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"RuleTile created at: {path}");
    }

    [MenuItem("Assets/Custom/CreateRandomRuleTile", true)]
    private static bool ValidateCreateRuleTile()
    {
        return Selection.GetFiltered(typeof(Texture2D), SelectionMode.Assets).Length > 0;
    }

    private static string GetSelectedFolderPath()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path)) return "Assets";
        if (Directory.Exists(path)) return path;
        return Path.GetDirectoryName(path);
    }
}
