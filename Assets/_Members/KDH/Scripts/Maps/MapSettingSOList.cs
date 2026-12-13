using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    [CreateAssetMenu(fileName = "MapSettingList", menuName = "KDH/Map/MapSettingList")]
    public class MapSettingSOList : ScriptableObject
    {
        public List<MapSettingSO> list = new List<MapSettingSO>();

        public MapSettingSO GetRandomMap(MapType mapType)
        {
            int index = 0;
            int tries = 0;

            do
            {
                index = Random.Range(0, list.Count);
                tries++;

                if (tries >= 100)
                {
                    Debug.Log("너무 많은 반복문을 돌았습니다");
                    return list[0];
                }
            }
            while (list[index].mapType != mapType);

            Debug.Log(list[index].name);

            return list[index];
        }
    }
}