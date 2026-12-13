using _Members.KJY._01.Scripts.Player;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class MapSpawnPointer : MonoBehaviour
    {
        public void PlayerSpawn(BSPMapGenerator mapGenerator)
        {
            GetPlayer().transform.position = SetSpawnPointer(mapGenerator);
        }

        public void PlayerSpawn()
        {
            GetPlayer().transform.position = FindFirstObjectByType<PlayerSpawnPoint>().transform.position;
        }

        public void BossSpawn(MapSettingSO mapData)
        {
            if (mapData.boss == null)
            {
                Debug.Log("보스가 없습니다");
                return;
            }

            Instantiate(mapData.boss, FindFirstObjectByType<BossSpawnPoint>().transform.position, Quaternion.identity);
        }

        private Vector2 SetSpawnPointer(BSPMapGenerator mapGenerator)
        {
            return mapGenerator.Rooms[mapGenerator.Rooms.Count - 1].Room.center;
        }

        private PlayerController GetPlayer()
        {
            return FindFirstObjectByType<PlayerController>();
        }
    }
}
