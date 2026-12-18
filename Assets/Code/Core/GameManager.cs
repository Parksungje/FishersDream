using System.Collections;
using System.Collections.Generic;
using Code.Players;
using Code.Players.States;
using Code.Tutorial;
using Code.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.Core
{
    public class GameManager : PersistentSingleton<GameManager>
    {
        private const float TutorialLineInterval = 2.5f;
        private const float FadeHideDelay = 0.5f;

        [SerializeField] private FadeController fadeController;
        [SerializeField] private UIManager uiManager;

        public bool isFirstEnterFishingPlace = true;

        private readonly HashSet<string> _shownFishTutorials = new();

        protected override void OnSceneEntered(Scene scene)
        {
            uiManager = FindFirstObjectByType<UIManager>();
            fadeController = FindFirstObjectByType<FadeController>();

            if (scene.name == SceneNames.FishingPlace)
                EnterFishingPlace();

            StartCoroutine(HideFadeAfterDelay());
        }

        public void ShowFishTutorial(UIManager manager, string fishName)
        {
            if (manager == null) return;
            if (_shownFishTutorials.Contains(fishName)) return;
            if (!TutorialCatalog.TryGetFishLine(fishName, out string line)) return;

            manager.ShowChatUI(line);
            _shownFishTutorials.Add(fishName);
        }

        private void EnterFishingPlace()
        {
            if (isFirstEnterFishingPlace && uiManager != null)
                StartCoroutine(PlayFishingPlaceTutorial(uiManager));

            var player = FindFirstObjectByType<Player>();
            if (player != null)
                player.ChangeState(PlayerStateNames.Idle);
        }

        private IEnumerator PlayFishingPlaceTutorial(UIManager manager)
        {
            foreach (string line in TutorialCatalog.FishingPlace)
            {
                manager.ShowChatUI(line);
                yield return new WaitForSeconds(TutorialLineInterval);
            }

            isFirstEnterFishingPlace = false;
        }

        private IEnumerator HideFadeAfterDelay()
        {
            yield return new WaitForSeconds(FadeHideDelay);
            if (fadeController != null)
                fadeController.gameObject.SetActive(false);
        }
    }
}
