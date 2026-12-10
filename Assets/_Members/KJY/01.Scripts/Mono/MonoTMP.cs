using TMPro;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Mono
{
    public class MonoTMP : MonoBase<TextMeshProUGUI>
    {
        public TextMeshProUGUI TMP => Compo;

        public void SetText(string text)
        {
            TMP.SetText(text);
        }

        public void SetColor(Color color)
        {
            TMP.color = color;
        }
    }
}