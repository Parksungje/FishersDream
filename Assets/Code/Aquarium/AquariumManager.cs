using System.Collections.Generic;
using Code.Fishing;
using UnityEngine;

namespace Code.Aquarium
{
    public class AquariumManager : MonoBehaviour
    {
        private static readonly Vector3 SpawnMin = new(-17f, 2f, -1f);
        private static readonly Vector3 SpawnMax = new(17f, 8f, 17f);

        [SerializeField] private Transform aquariumRoot;

        private readonly List<GameObject> _spawnedFish = new();

        private static CatchLog Catches => FishingController.Instance != null ? FishingController.Instance.Catches : null;

        private void Start()
        {
            if (Catches == null) return;

            foreach (var fish in Catches.Caught)
            {
                if (fish == null || fish.fishPrefab == null) continue;
                _spawnedFish.Add(Spawn(fish.fishPrefab));
            }
        }

        public void DeleteLastFish()
        {
            var catches = Catches;
            if (catches == null || catches.Caught.Count == 0 || _spawnedFish.Count == 0) return;

            catches.Remove(catches.Caught[^1]);
            Destroy(_spawnedFish[^1]);
            _spawnedFish.RemoveAt(_spawnedFish.Count - 1);
        }

        private GameObject Spawn(GameObject prefab)
        {
            var instance = Instantiate(prefab, RandomPosition(), Quaternion.identity, aquariumRoot);

            if (!instance.TryGetComponent<FishMover>(out _))
                instance.AddComponent<FishMover>();
            if (!instance.TryGetComponent<Collider>(out _))
                instance.AddComponent<BoxCollider>();

            return instance;
        }

        private static Vector3 RandomPosition()
        {
            return new Vector3(
                Random.Range(SpawnMin.x, SpawnMax.x),
                Random.Range(SpawnMin.y, SpawnMax.y),
                Random.Range(SpawnMin.z, SpawnMax.z));
        }
    }
}
