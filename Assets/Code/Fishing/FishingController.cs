using System;
using System.Collections;
using Code.Cameras;
using Code.Core;
using Code.Fishing.Fish;
using Code.Players;
using Code.Players.States;
using Code.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.Fishing
{
    public class FishingController : PersistentSingleton<FishingController>
    {
        private const float MaxCastDistance = 100f;
        private const float MinBiteDelay = 2f;
        private const float MaxBiteDelay = 5f;
        private const float ReelDuration = 7f;
        private const float MinFaceDistanceSqr = 0.001f;

        [SerializeField] private Player _player;
        [SerializeField] private LayerMask waterLayerMask;
        [SerializeField] private Camera _camera;
        [SerializeField] private FishDataSO[] fishData;
        [SerializeField] private UIManager uiManager;

        private readonly SceneCameraRig _cameraRig = new();
        private CastTargetFinder _castTargetFinder;
        private FishLottery _lottery;
        private Coroutine _biteRoutine;

        public CatchLog Catches { get; } = new();

        public event Action OnFishBite;

        protected override void OnInitialized()
        {
            _castTargetFinder = new CastTargetFinder(waterLayerMask, MaxCastDistance);
            _lottery = new FishLottery(fishData, UnityEngine.Random.Range);
            Catches.Added += ShowCatchTutorial;
        }

        protected override void OnDestroy()
        {
            if (Instance == this)
                Catches.Added -= ShowCatchTutorial;
            base.OnDestroy();
        }

        protected override void OnSceneEntered(Scene scene)
        {
            _player = FindFirstObjectByType<Player>();
            uiManager = FindFirstObjectByType<UIManager>();
            _camera = _cameraRig.Activate(SceneNames.IsAquarium(scene.name));
        }

        private void Update()
        {
            if (_camera == null)
                _camera = _cameraRig.Resolve(SceneNames.IsAquarium(SceneManager.GetActiveScene().name));

            if (!CanCast()) return;
            if (!_castTargetFinder.TryFind(_camera, Input.mousePosition, out Vector3 target)) return;

            FaceTarget(target);
            RestartBiteRoutine();
            _player.ChangeState(PlayerStateNames.FishingCast);
            _player.PlayerInput.CastPressed = false;
        }

        private bool CanCast()
        {
            if (_player == null || _player.PlayerInput == null) return false;
            if (_player.Equipment == null || _player.Equipment.State != EquipmentState.InHand) return false;
            return _player.CurrentStateName == PlayerStateNames.Idle && _player.PlayerInput.CastPressed;
        }

        private void FaceTarget(Vector3 target)
        {
            Vector3 direction = target - _player.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > MinFaceDistanceSqr)
                _player.transform.rotation = Quaternion.LookRotation(direction);
        }

        private void RestartBiteRoutine()
        {
            if (_biteRoutine != null)
                StopCoroutine(_biteRoutine);
            _biteRoutine = StartCoroutine(BiteRoutine());
        }

        private IEnumerator BiteRoutine()
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(MinBiteDelay, MaxBiteDelay));
            OnFishBite?.Invoke();

            if (_lottery.HasCandidates)
                Catches.Add(_lottery.Draw());

            yield return new WaitForSeconds(ReelDuration);
            _player.ChangeState(PlayerStateNames.Idle);
        }

        private void ShowCatchTutorial(FishDataSO fish)
        {
            if (uiManager != null && GameManager.Instance != null)
                GameManager.Instance.ShowFishTutorial(uiManager, fish.name);
        }
    }
}
