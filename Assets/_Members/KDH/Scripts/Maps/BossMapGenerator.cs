using NUnit.Framework;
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

            DestroyAnother();
            Instantiate(mapData.bossMap, bossMapSpawner);
        }

        private void DestroyAnother()
        {
            int count = bossMapSpawner.childCount;

            for (int i = 0; i < count; i++)
            {
                Destroy(bossMapSpawner.GetChild(i).gameObject);
            }
        }
    }
}
