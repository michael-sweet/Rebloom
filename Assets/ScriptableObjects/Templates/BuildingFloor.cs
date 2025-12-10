using UnityEngine;
using UnityEngine.Tilemaps;

namespace ScriptableObjects {
    [CreateAssetMenu]
    public class BuildingFloor : ScriptableObject
    {
        public TileBase FloorOdd;
        public TileBase FloorEven;
    }
}