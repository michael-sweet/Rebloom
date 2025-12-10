using System;
using System.Collections.Generic;
using UnityEngine;
using ScriptableObjects;
using System.IO;

public static class SeedTypeFactory
{
    private static readonly Dictionary<Sprite, Sprite> DeadSapplingMap = new();

    public static Dictionary<(int, int, int), SeedType> Generate(
        int maxTraitValue,
        int traitCount,
        List<DynamicFlowerSprite> bigFlowerSprites,
        List<DynamicFlowerSprite> mediumFlowerSprites,
        List<DynamicFlowerSprite> smallFlowerSprites
    )
    {
        static List<T> randomiseList<T>(List<T> list)
        {
            List<T> _list = new(list);
            List<T> newList = new();
            while (_list.Count > 0)
            {
                int randomPosition = Mathf.RoundToInt(UnityEngine.Random.value * (_list.Count -1));
                newList.Add(_list[randomPosition]);
                _list.RemoveAt(randomPosition);
            }

            return newList;
        }

        static void cycle<T>(List<T> list)
        {
            Queue<T> queue = new(list);
            queue.Enqueue(queue.Dequeue());
            list = new(queue);
        }

        static List<DynamicFlowerSprite> generateSprites(List<DynamicFlowerSprite> list)
        {
            List<DynamicFlowerSprite> newList = new();
            List<Color> colours = randomiseList<Color>(new()
            {
                new(0.958f, 0.387f, 0.965f), // pink
                new(1f, 0.845f, 0f), // yellow
                new(0.711f, 0.169f, 0.732f), // purple
                new(1f, 0.423f, 0f), //orange
                new(0.232f, 0.81f, 0.817f), // cyan
                new(0.965f, 0f, 0.12f), // red
                new(0.817f, 1f, 1f), // light blue
                new(0.225f, 0.225f, 0.225f), // black
                new(0.169f, 0.592f, 1f), //blue
            });

            foreach (DynamicFlowerSprite flowerSprite in list)
            {
                foreach (Color color in colours)
                {
                    DynamicFlowerSprite colourisedFlowerSprite = ScriptableObject.CreateInstance<DynamicFlowerSprite>();
                    colourisedFlowerSprite.FlowerSprite = ColouriseSprite(flowerSprite.FlowerSprite, flowerSprite.ReferenceColour, color, flowerSprite.Mask);
                    colourisedFlowerSprite.SapplingSprite = flowerSprite.SapplingSprite;
                    newList.Add(colourisedFlowerSprite);
                }
                cycle(colours);
            }

            return randomiseList(newList);
        }

        Dictionary<(int, int, int), SeedType> SeedTypes = new();

        Queue<DynamicFlowerSprite> smallFlowers = new(generateSprites(smallFlowerSprites));
        Queue<DynamicFlowerSprite> mediumFlowers = new(generateSprites(mediumFlowerSprites));
        Queue<DynamicFlowerSprite> bigFlowers = new(generateSprites(bigFlowerSprites));

        Queue<DynamicFlowerSprite> flowers = smallFlowers;
        int count = 0;
        int total = (int)Math.Pow(maxTraitValue + 1, traitCount);

        List<int[]> traitList = new();
        for (int i = 0; i <= maxTraitValue; i++)
            for (int j = 0; j <= maxTraitValue; j++)
                for (int k = 0; k <= maxTraitValue; k++)
                    traitList.Add(new[] { i, j, k });
        traitList.Sort((a, b) =>
        {
            return (a[0] - b[0]) + (a[1] - b[1]) + (a[2] - b[2]);
        });

        foreach (int[] traits in traitList)
        {
            if (count == Mathf.RoundToInt(total * (1 / 3f)))
                flowers = mediumFlowers;
            else if (count == Mathf.RoundToInt(total * (2 / 3f)))
                flowers = bigFlowers;

            UnityEngine.Tilemaps.Tile flowerTile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
            UnityEngine.Tilemaps.Tile sapplingTile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
            UnityEngine.Tilemaps.Tile deadSapplingTile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();

            DynamicFlowerSprite chosenFlower = flowers.Dequeue();
            flowerTile.sprite = chosenFlower.FlowerSprite;
            sapplingTile.sprite = chosenFlower.SapplingSprite;
            deadSapplingTile.sprite = GetDeadSapplingSprite(chosenFlower);

            SaveTextureToFile(chosenFlower.FlowerSprite.texture, traits[0] + "_" + traits[1] + "_" + traits[2]);

            SeedTypes.Add((traits[0], traits[1], traits[2]), new()
            {
                Traits = traits,
                Flower = flowerTile,
                Sappling = sapplingTile,
                DeadSappling = deadSapplingTile
            });

            count++;
        }

        return SeedTypes;
    }

    private static void SaveTextureToFile(Texture2D texture, string name)
    {
        byte[] pngData = texture.EncodeToPNG();

        // Choose file path
        string path = Path.Combine(Path.Combine(Application.dataPath, "Graphics/Resources/Flowers"), name + ".png");

        // Write to file
        File.WriteAllBytes(path, pngData);
        Debug.Log("Sprite saved to: " + path);
    }

    public static Sprite ColouriseSprite(Sprite source, Color referenceColor, Color targetColor, Sprite mask = null)
    {
        Texture2D newTex = new(source.texture.width, source.texture.height);
        Color[] pixels = source.texture.GetPixels();
        Color[] maskPixels = null;
        if (mask != null)
            maskPixels = mask.texture.GetPixels();

        Color.RGBToHSV(referenceColor, out float refH, out float refS, out float refV);
        Color.RGBToHSV(targetColor, out float targetH, out float targetS, out float targetV);

        for (int i = 0; i < pixels.Length; i++)
        {
            Color original = pixels[i];
            Color.RGBToHSV(original, out float h, out float s, out float v);
            bool shouldShift = pixels[i].a > 0 && (maskPixels == null || maskPixels[i].r == 1);

            if (shouldShift)
            {
                if (original == referenceColor)
                {
                    pixels[i] = targetColor;
                }
                else
                {
                    // Compute difference from reference
                    float hueOffset = Mathf.DeltaAngle(refH * 360f, h * 360f) / 360f;
                    float satOffset = s - refS;
                    float valOffset = v - refV;

                    // Apply offset to target
                    float newH = Mathf.Repeat(targetH + hueOffset, 1f);
                    float newS = Mathf.Clamp01(targetS + satOffset);
                    float newV = Mathf.Clamp01(targetV + valOffset);

                    pixels[i] = Color.HSVToRGB(newH, newS, newV);
                }
            }
        }

        newTex.SetPixels(pixels);
        newTex.Apply();

        newTex.filterMode = source.texture.filterMode;
        newTex.wrapMode = source.texture.wrapMode;

        Vector2 pivot = new(
            source.pivot.x / source.rect.width,
            source.pivot.y / source.rect.height
        );

        return Sprite.Create(newTex, new Rect(0, 0, source.texture.width, source.texture.height), pivot, source.texture.width);
    }

    private static Sprite GetDeadSapplingSprite(DynamicFlowerSprite flower)
    {
        if (!DeadSapplingMap.TryGetValue(flower.SapplingSprite, out Sprite deadSapplingSprite))
        {
            deadSapplingSprite = ColouriseSprite(flower.SapplingSprite, new(73 / 255f, 169 / 255f, 47 / 255f), new(134 / 255f, 112 / 255f, 82 / 255f));
            DeadSapplingMap.Add(flower.SapplingSprite, deadSapplingSprite);
        }

        return deadSapplingSprite;
    }
}