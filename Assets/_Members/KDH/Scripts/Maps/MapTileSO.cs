using UnityEngine;
using UnityEngine.Tilemaps;

namespace _Members.KDH.Scripts.Map
{
    [CreateAssetMenu(fileName = "MapTileSetting", menuName = "KDH/Map/MapTileSetting")]
    public class MapTileSO : ScriptableObject
    {
        public TileBase roomTile;
        public TileBase roadTile;
        public TileBase wallTile;
    }
}
