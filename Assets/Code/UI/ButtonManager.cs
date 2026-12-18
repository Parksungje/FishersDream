using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.UI
{
    public class ButtonManager : MonoBehaviour
    {
        public void GoToAquarium()
        {
            Debug.Log("GoToAquarium");
            SceneManager.LoadScene("Aquarium");
        }

        public void GoToMain()
        {
            SceneManager.LoadScene("Main");
        }

        public void GoToMap()
        {
            SceneManager.LoadScene("FishingPlaceScene1");
        }
        
        public void ExitGame()
        {
            Application.Quit();
        }
    }
}