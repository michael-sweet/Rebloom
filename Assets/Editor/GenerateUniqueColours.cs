using UnityEditor;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System;

public class GenerateUniqueColours : ScriptableObject
{
    [MenuItem("Assets/ScriptableObjects/GenerateUniqueColours", false, 2000)]
    static void Run()
    {
        // 1. Find all PNGs in Assets folder
        string assetsPath = Path.Combine(Application.dataPath, "Graphics/Sprites/Flowers");
        string[] pngFiles = Directory.GetFiles(assetsPath, "*.png");

        HashSet<Color32> uniqueColors = new();

        foreach (string file in pngFiles)
        {
            // 2. Load PNG as Texture2D
            byte[] fileData = File.ReadAllBytes(file);
            Texture2D tex = new(2, 2);
            if (tex.LoadImage(fileData))
            {
                Color32[] pixels = tex.GetPixels32();
                foreach (Color32 c in pixels)
                {
                    if (c.a > 0)
                    {
                        uniqueColors.Add(c);
                    }
                }
            }
        }



        Loader.Colors colors = new() { colors = uniqueColors.ToArray() };
        // 3. Prepare JSON output
        // string json = JsonUtility.ToJson(uniqueColors.ToList(), true);
        string json = JsonUtility.ToJson(colors, true);

        // 4. Write JSON file to Assets folder
        string outputPath = Path.Combine(assetsPath, "unique_colours.json");
        File.WriteAllText(outputPath, json);

        Debug.Log($"{uniqueColors.Count} Unique colours JSON generated at: {outputPath}");
    }


}