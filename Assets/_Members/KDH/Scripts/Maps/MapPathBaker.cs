using _TevLib.TileAstar;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace _Members.KDH.Scripts.Map
{
    public class MapPathBaker : MonoBehaviour
    {
        [SerializeField] private PathBaker pathBaker;

        public void MapBake(Tilemap ground, Tilemap wall, Tilemap obstacle)
        {
            pathBaker.GroundMap = ground;
            pathBaker.WallMap = wall;
            pathBaker.ObstaclesMap = obstacle;

            pathBaker.BakeMap();
        }
    }
}
