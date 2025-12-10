using UnityEngine;

namespace ScriptableObjects {
    [CreateAssetMenu]
    public class DynamicFlowerSprite : ScriptableObject
    {
        public Sprite FlowerSprite;
        public Sprite SapplingSprite;
        public Sprite Mask;
        public Color ReferenceColour;
    }
}