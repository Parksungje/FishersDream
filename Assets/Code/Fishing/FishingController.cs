using System;
using System.Collections;
using System.Collections.Generic;
using Code.Camera;
using UnityEngine;
using UnityEngine.SceneManagement;
using Code.Entities;
using Code.Fishing.Fish;
using Code.Players;
using Code.Players.States;
using Code.Core;
using Code.UI;

namespace Code.Fishing
{
    public class FishingController : MonoBehaviour
    {
        public static FishingController Instance { get; private set; }

        [SerializeField] private Player _player;
        [SerializeField] private LayerMask waterLayerMask;
        [SerializeField] private EntityAnimator _entityAnimator;
        [SerializeField] private EntityAnimatorTrigger _animatorTrigger;
        [SerializeField] public UnityEngine.Camera _camera;
        [SerializeField] private FishDataSO[] fishData;
        [SerializeField] private UIManager uiManager;

        private Coroutine _biteRoutine;
        private GameObject currentFish;
        private int _fishingCount = 0;
        private Vector3 _fishingLineDefaultScale;

        public event Action OnFishBite;
        public List<FishDataSO> caughtFishList;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                if (transform.parent != null)
                    transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
                if (caughtFishList == null)
                    caughtFishList = new List<FishDataSO>();

                SceneManager.sceneLoaded += OnSceneLoaded;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _player = FindObjectOfType<Player>();
            _entityAnimator = FindObjectOfType<EntityAnimator>();
            _animatorTrigger = FindObjectOfType<EntityAnimatorTrigger>();
            uiManager = FindObjectOfType<UIManager>();

            if (scene.name.Contains("Aquarium"))
            {
                // PlayerCam 비활성화 및 Untagged 처리
                GameObject playerCamObj = GameObject.Find("PlayerCam");
                if (playerCamObj != null)
                {
                    playerCamObj.tag = "Untagged";
                    playerCamObj.SetActive(false);
                }
                // AquariumCam 활성화 및 MainCamera 태그 부여
                GameObject aquariumCamObj = GameObject.Find("AquariumCam");
                if (aquariumCamObj != null)
                {
                    aquariumCamObj.tag = "MainCamera";
                    aquariumCamObj.SetActive(true);
                }
                // Camera.main 할당
                _camera = UnityEngine.Camera.main;
                if (_camera == null)
                    Debug.LogError("Aquarium Scene: Camera.main을 찾지 못함! MainCamera 태그와 활성화 상태를 확인하세요.");
                else
                    Debug.Log("Aquarium Scene: Camera.main 할당됨");
            }
            else
            {
                // PlayerCam 활성화 및 MainCamera 태그 부여
                GameObject playerCamObj = GameObject.Find("PlayerCam");
                if (playerCamObj != null)
                {
                    playerCamObj.tag = "MainCamera";
                    playerCamObj.SetActive(true);
                    _camera = playerCamObj.GetComponent<UnityEngine.Camera>();
                    Debug.Log("FishingController: PlayerCam으로 카메라 할당됨");
                }
                else
                {
                    _camera = UnityEngine.Camera.main;
                    Debug.LogWarning("FishingController: PlayerCam을 못 찾음. Camera.main 할당");
                }
                // AquariumCam 비활성화 및 Untagged 처리
                GameObject aquariumCamObj = GameObject.Find("AquariumCam");
                if (aquariumCamObj != null)
                {
                    aquariumCamObj.tag = "Untagged";
                    aquariumCamObj.SetActive(false);
                }
            }
        }

        private void Update()
        {
            if (_camera == null)
            {
                // 혹시라도 씬 로딩 타이밍 때문에 빠지는 경우 한 번 더 할당 시도
                if (SceneManager.GetActiveScene().name.Contains("Aquarium"))
                {
                    _camera = UnityEngine.Camera.main;
                }
                else
                {
                    GameObject camObj = GameObject.Find("PlayerCam");
                    if (camObj != null)
                        _camera = camObj.GetComponent<UnityEngine.Camera>();
                    else
                        _camera = UnityEngine.Camera.main;
                }
            }

            if (_player == null || _player.PlayerInput == null) return;
            if (!IsFishingRodEquipped()) return;

            if (CurrentStateIsIdle() && _player.PlayerInput.CastPressed)
            {
                _fishingCount++;
                Vector3 screenPos = Input.mousePosition;
                if (_camera != null)
                {
                    Ray ray = _camera.ScreenPointToRay(screenPos);
                    RaycastHit[] hits = Physics.RaycastAll(ray, 100f, waterLayerMask);

                    if (hits.Length > 0)
                    {
                        var waterHit = hits[0];
                        Vector3 lookDir = waterHit.point - _player.transform.position;
                        lookDir.y = 0f;

                        if (lookDir.sqrMagnitude > 0.001f)
                        {
                            Quaternion targetRot = Quaternion.LookRotation(lookDir);
                            _player.transform.rotation = targetRot;
                        }

                        StartBiteRoutine();
                        _player.ChangeState("FISHING_CAST");
                        _player.PlayerInput.CastPressed = false;
                    }
                }
            }
        }

        private void StartBiteRoutine()
        {
            if (_biteRoutine != null)
            {
                StopCoroutine(_biteRoutine);
                _biteRoutine = null;
            }
            _biteRoutine = StartCoroutine(BiteRoutine());
        }
        private FishDataSO GetRandomFishByProbability()
        {
            float total = 0f;
            foreach (var fish in fishData)
                total += fish.catchProbability;

            float rand = UnityEngine.Random.Range(0f, total);
            float cumulative = 0f;
            foreach (var fish in fishData)
            {
                cumulative += fish.catchProbability;
                if (rand <= cumulative)
                    return fish;
            }
            return fishData[fishData.Length - 1]; // fallback
        }

        IEnumerator BiteRoutine()
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(2f, 5f));
            OnFishBite?.Invoke();

            if (fishData != null && fishData.Length > 0)
            {
                var selectedFish = GetRandomFishByProbability();
                AddCaughtFish(selectedFish);
            }

            StartCoroutine(IdleCorutine());
        }

        IEnumerator IdleCorutine()
        {
            yield return new WaitForSeconds(7f);
            _player.ChangeState("IDLE");
        }

        private bool IsFishingRodEquipped()
        {
            return _player != null && _player.Equipment != null && _player.Equipment.State == EquipmentState.InHand;
        }

        private bool CurrentStateIsIdle()
        {
            return _player != null && _player.CurrentStateName == "IDLE";
        }

        public void AddCaughtFish(FishDataSO fish)
        {
            caughtFishList.Add(fish);
            Debug.Log($"물고기 획득: {fish.name}");

            if (uiManager != null && fish != null)
            {
                GameManager.Instance.ShowFishTutorial(uiManager, fish.name);
            }
        }
        
        public void RemoveCaughtFish(FishDataSO fish)
        {
            if (caughtFishList.Contains(fish))
            {
                caughtFishList.Remove(fish);
            }
        }
    }
}