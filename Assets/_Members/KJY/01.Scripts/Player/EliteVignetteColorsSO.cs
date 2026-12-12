using System;
using System.Collections.Generic;
using _Members.NKY.Scripts.Enemy;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player
{
    [CreateAssetMenu(menuName = "KJY/Elite Vignette Colors", fileName = "EliteVignetteColors")]
    public class EliteVignetteColorsSO : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public EliteEnemyElemental element;
            public Color color;
        }

        [SerializeField] private List<Entry> colors = new();

        public bool TryGetColor(EliteEnemyElemental element, out Color color)
        {
            foreach (Entry entry in colors)
            {
                if (entry.element == element)
                {
                    color = entry.color;
                    return true;
                }
            }

            color = default;
            return false;
        }
    }
}
