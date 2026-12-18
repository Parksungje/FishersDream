// Assets/Code/Aquarium/AquariumManager.cs
using UnityEngine;
using System.Collections.Generic;
using Code.Fishing;
using Code.Fishing.Fish;

namespace Code.Aquarium
{
    public class AquariumManager : MonoBehaviour
    {
        [SerializeField] private Transform aquariumRoot;
        private List<GameObject> spawnedFish = new List<GameObject>();

        private void Start()
        {
            var fishingController = FishingController.Instance;
            var fishList = fishingController != null ? fishingController.caughtFishList : null;

            if (fishList == null)
                fishList = new List<FishDataSO>();

            foreach (var fishData in fishList)
            {
                if (fishData != null && fishData.fishPrefab != null)
                {
                    var fishObj = Instantiate(
                        fishData.fishPrefab,
                        GetRandomPosition(),
                        Quaternion.identity,
                        aquariumRoot
                    );
                    if (fishObj.GetComponent<FishMover>() == null)
                        fishObj.AddComponent<FishMover>();

                    var collider = fishObj.GetComponent<Collider>();
                    if (collider == null)
                        collider = fishObj.AddComponent<BoxCollider>();

                    spawnedFish.Add(fishObj);
                }
            }
        }

        private Vector3 GetRandomPosition()
        {
            return new Vector3(
                Random.Range(-17f, 17f),
                Random.Range(2f, 8f),
                Random.Range(17f, -1f)
            );
        }

        public void DeleteLastFish()
        {
            var fishList = FishingController.Instance.caughtFishList;
            if (fishList == null || fishList.Count == 0 || spawnedFish.Count == 0)
                return;

            var lastFishData = fishList[fishList.Count - 1];
            var lastFishObj = spawnedFish[spawnedFish.Count - 1];

            FishingController.Instance.RemoveCaughtFish(lastFishData);
            Destroy(lastFishObj);

            spawnedFish.RemoveAt(spawnedFish.Count - 1);
        }
    }
}