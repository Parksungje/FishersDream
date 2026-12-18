using Code.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.UI
{
    public class ButtonManager : MonoBehaviour
    {
        public void GoToAquarium() => SceneManager.LoadScene(SceneNames.Aquarium);

        public void GoToMain() => SceneManager.LoadScene(SceneNames.Main);

        public void GoToMap() => SceneManager.LoadScene(SceneNames.FishingPlace);

        public void ExitGame() => Application.Quit();
    }
}
