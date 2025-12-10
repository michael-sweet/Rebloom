using System.Collections.Generic;
using UnityEngine;

namespace ScriptableObjects {
    [CreateAssetMenu]
    public class CharacterSpritesheet : ScriptableObject
    {
        public List<Spritesheet> Accessories;
        public List<Spritesheet> Bodies;
        public List<Spritesheet> Eyes;
        public List<Spritesheet> Hairstyles;
        public List<Spritesheet> Outfits;
    }
}