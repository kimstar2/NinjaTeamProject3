using UnityEngine;
using UnityEngine.UI;

namespace _Members.KJY._01.Scripts.Mono
{
    public class MonoImage : MonoBase<Image>
    {
        public Image Image => Compo;

        public void SetSprite(Sprite sprite)
        {
            Compo.sprite = sprite;
        }

        public void Clear()
        {
            Compo.sprite = null;
            Compo.color = Color.white;
        }
    }
}