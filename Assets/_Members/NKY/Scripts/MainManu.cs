using UnityEngine;
using UnityEngine.SceneManagement;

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
            SceneManager.LoadScene(1);
        }
    }
}