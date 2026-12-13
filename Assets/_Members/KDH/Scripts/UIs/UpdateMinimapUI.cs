using _Members.KDH.Scripts.Map;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.KDH.Scripts.UI
{
    public class UpdateMinimapUI : MonoBehaviour
    {
        [SerializeField] private RawImage image;
        public void UpdateMinimap(MapType type)
        {
            if (type == MapType.enemyStage)
            {
                image.uvRect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
            }
            else if (type == MapType.bossStage)
            {
                image.uvRect = new Rect(0, 0, 1, 1);
            }
        }
    }
}
