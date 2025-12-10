using UnityEngine;
using UnityEngine.Tilemaps;

namespace ScriptableObjects {
    [CreateAssetMenu]
    public class BuildingWalls : ScriptableObject
    {
        public TileBase WallLeft;
        public TileBase WallRight;
        public TileBase WallTop1;
        public TileBase WallTop2;
        public TileBase WallBottom;
        public TileBase WallCornerBottomLeft;
        public TileBase WallCornerBottomRight;
        public TileBase WallCornerTopLeft1;
        public TileBase WallCornerTopLeft2;
        public TileBase WallCornerTopRight1;
        public TileBase WallCornerTopRight2;
        public TileBase WallCornerInnerBottomLeft;
        public TileBase WallCornerInnerBottomRight;
        public TileBase WallCornerInnerTopLeft1;
        public TileBase WallCornerInnerTopLeft2;
        public TileBase WallCornerInnerTopRight1;
        public TileBase WallCornerInnerTopRight2;
    }
}