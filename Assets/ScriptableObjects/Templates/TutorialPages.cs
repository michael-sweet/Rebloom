using System.Collections.Generic;
using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu]
    public class TutorialPages : ScriptableObject
    {
        public TutorialUI.Type TutorialType;
        public List<Sprite> Sprites;
    }
}