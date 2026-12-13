using UnityEngine;
using UnityEngine.Tilemaps;

namespace _Members.KDH.Scripts.Map
{
    public class BossMap : MonoBehaviour
    {
        public static Tilemap s_groundTile;
        public static Tilemap s_wallTile;
        public static Tilemap s_obstacleTile;

        [SerializeField] private Tilemap groundTile;
        [SerializeField] private Tilemap wallTile;
        [SerializeField] private Tilemap obstacleTile;

        private void Awake()
        {
            s_groundTile = groundTile;
            s_wallTile = wallTile;
            s_obstacleTile = obstacleTile;
        }

        private void OnDestroy()
        {
            s_groundTile = null;
            s_wallTile = null;
            s_obstacleTile = null;

#if UNITY_EDITOR
            Debug.Log("파괴됨");
#endif
        }
    }
}
