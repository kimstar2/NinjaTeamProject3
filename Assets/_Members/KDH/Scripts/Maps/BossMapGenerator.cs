using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class BossMapGenerator : MonoBehaviour
    {
        [SerializeField] private Transform bossMapSpawner;

        public void GenerateMap(MapSettingSO mapData)
        {
            if (mapData.mapType != MapType.bossStage)
            {
                Debug.Log("보스맵이 아닙니다");
                return;
            }

            Instantiate(mapData.bossMap, transform.position, Quaternion.identity);
        }
    }
}
