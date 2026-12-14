using _Members.KDH.Scripts.UI;
using UnityEngine;

namespace _Members.NKY.Scripts
{
    public class MainManu : MonoBehaviour
    {
        public void BtnExit()
        {
            Application.Quit();
        }

        public void BtnStart()
        {
            SceneFader.LoadScene("KDH");
        }
    }
}