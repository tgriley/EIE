using UnityEngine;

namespace FindTheExit.Game.Level
{
    // Game logic runs on the tile grid (x right, y down the map). In the scene a
    // tile is one unit, the floor is at height 0 and the map's y runs along -Z.
    public static class GridSpace
    {
        public const float WallHeight = 1f;
        public const float EyeHeight = 0.5f;

        // Horizontal squash of the original game's projection. Its 640x360 view
        // spans 0.66 either side of centre horizontally and 0.5 vertically.
        public const float ViewHalfHeight = 0.5f;
        public const float ViewAspect = (float)Core.Entities.Player.FovPlane / ViewHalfHeight;
        public const int ViewWidth = 640;
        public const int ViewHeight = 360;
        public const float SpriteWidth = ViewAspect * ViewHeight / ViewWidth;

        public static Vector3 ToWorld(double x, double y, float height = 0f) => new((float)x, height, -(float)y);

        public static Vector3 ToDirection(double x, double y) => new((float)x, 0f, -(float)y);
    }
}
