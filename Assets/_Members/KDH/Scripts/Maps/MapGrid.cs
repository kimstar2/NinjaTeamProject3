using System;
using UnityEngine.Tilemaps;

namespace _Members.KDH.Scripts.Map
{
    [Serializable]
    public struct MapGrid
    {
        public Tilemap ground;
        public Tilemap wall;
        public Tilemap obstacle;
    }
}
