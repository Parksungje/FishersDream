using System.Collections;
using Code.Core;
using Code.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.Fishing
{
    public class FishingPlace1 : MonoBehaviour
    {
        private const float TravelDelay = 1.5f;

        [SerializeField] private UIManager uiManager;

        private void OnTriggerEnter(Collider other)
        {
            uiManager.ShowChatUI("낚시터로 이동중...");
            StartCoroutine(LoadAfterDelay());
        }

        private IEnumerator LoadAfterDelay()
        {
            yield return new WaitForSeconds(TravelDelay);
            SceneManager.LoadScene(SceneNames.FishingPlace);
        }
    }
}
