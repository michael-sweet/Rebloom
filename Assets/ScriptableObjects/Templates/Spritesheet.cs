using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScriptableObjects
{
    public class Spritesheet : ScriptableObject
    {
        public List<Animation> List = new();
        public Dictionary<(Character.AnimationActions, Character.AnimationDirections), Sprite[]> Dictionary;

        [Serializable]
        public struct Animation
        {
            public Character.AnimationActions Action;
            public Character.AnimationDirections Direction;
            public Sprite[] Sprites;
        }

        void OnEnable() { Init(); }
        void OnValidate() { Init(); }

        public void Init()
        {
            Dictionary = new();
            foreach (Animation animation in List)
                Dictionary[(animation.Action, animation.Direction)] = animation.Sprites;
        }
    }
}