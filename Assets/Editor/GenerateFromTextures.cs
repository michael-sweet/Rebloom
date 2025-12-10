using System.Collections.Generic;
using System.IO;
using ScriptableObjects;
using UnityEditor;
using UnityEngine;

public class GenerateFromTextures : ScriptableObject
{
        [MenuItem("Assets/ScriptableObjects/GenerateFromTextures", false, 2000)]
        static void Run()
        {

            string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(Selection.activeObject)) + "/ScriptableObjects/";
            Directory.CreateDirectory(folder);

            List<Texture2D> textures = new(Selection.GetFiltered<Texture2D>(SelectionMode.Unfiltered));
            foreach (Texture texture in textures)
            {
                Spritesheet asset = CreateInstance<Spritesheet>();
                List<UnityEngine.Object> _data = new(AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(texture)));

                List<Sprite> data = new();
                foreach (var item in _data)
                {
                    if (item is Sprite sprite)
                    {
                        data.Add(sprite);
                    }
                }

                data.Sort((a,b) => int.Parse(a.name.Split('_')[^1]).CompareTo(int.Parse(b.name.Split('_')[^1])));

                asset.List.Add(new() { Action = Character.AnimationActions.Idle, Direction = Character.AnimationDirections.Left, Sprites = data.GetRange(68, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Idle, Direction = Character.AnimationDirections.Right, Sprites = data.GetRange(56, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Idle, Direction = Character.AnimationDirections.Up, Sprites = data.GetRange(62, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Idle, Direction = Character.AnimationDirections.Down, Sprites = data.GetRange(74, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Walking, Direction = Character.AnimationDirections.Left, Sprites = data.GetRange(124, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Walking, Direction = Character.AnimationDirections.Right, Sprites = data.GetRange(112, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Walking, Direction = Character.AnimationDirections.Up, Sprites = data.GetRange(118, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Walking, Direction = Character.AnimationDirections.Down, Sprites = data.GetRange(130, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Sitting, Direction = Character.AnimationDirections.Left, Sprites = data.GetRange(230, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Sitting, Direction = Character.AnimationDirections.Right, Sprites = data.GetRange(224, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.ZombieWalk, Direction = Character.AnimationDirections.Left, Sprites = data.GetRange(460, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.ZombieWalk, Direction = Character.AnimationDirections.Right, Sprites = data.GetRange(448, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.ZombieWalk, Direction = Character.AnimationDirections.Up, Sprites = data.GetRange(454, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.ZombieWalk, Direction = Character.AnimationDirections.Down, Sprites = data.GetRange(466, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.PickUp, Direction = Character.AnimationDirections.Left, Sprites = data.GetRange(528, 12).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.PickUp, Direction = Character.AnimationDirections.Right, Sprites = data.GetRange(504, 12).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.PickUp, Direction = Character.AnimationDirections.Up, Sprites = data.GetRange(516, 12).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.PickUp, Direction = Character.AnimationDirections.Down, Sprites = data.GetRange(540, 12).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Hurt, Direction = Character.AnimationDirections.Left, Sprites = data.GetRange(1070, 3).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Hurt, Direction = Character.AnimationDirections.Right, Sprites = data.GetRange(1064, 3).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Hurt, Direction = Character.AnimationDirections.Up, Sprites = data.GetRange(1067, 3).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Hurt, Direction = Character.AnimationDirections.Down, Sprites = data.GetRange(1073, 3).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Attack, Direction = Character.AnimationDirections.Left, Sprites = data.GetRange(796, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Attack, Direction = Character.AnimationDirections.Right, Sprites = data.GetRange(784, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Attack, Direction = Character.AnimationDirections.Up, Sprites = data.GetRange(790, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Attack, Direction = Character.AnimationDirections.Down, Sprites = data.GetRange(858, 6).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Throw, Direction = Character.AnimationDirections.Left, Sprites = data.GetRange(644, 14).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Throw, Direction = Character.AnimationDirections.Right, Sprites = data.GetRange(616, 14).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Throw, Direction = Character.AnimationDirections.Up, Sprites = data.GetRange(630, 14).ToArray() });
                asset.List.Add(new() { Action = Character.AnimationActions.Throw, Direction = Character.AnimationDirections.Down, Sprites = data.GetRange(658, 14).ToArray() });


                AssetDatabase.CreateAsset(asset, folder + texture.name.Split('.')[0] + ".asset");
                AssetDatabase.SaveAssets();

            }
        }

        [MenuItem("Assets/ScriptableObjects/GenerateFromTextures", true)]
        static bool ValidateRun()
        {
            return Selection.activeObject && Selection.activeObject.GetType() == typeof(Texture2D);
        }
}