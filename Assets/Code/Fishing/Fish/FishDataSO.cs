using UnityEngine;

namespace Code.Fishing.Fish
{
    [CreateAssetMenu(fileName = "FishData", menuName = "SO/FishData", order = 0)]
    public class FishDataSO : ScriptableObject
    {
        [Range(0f, 1f)]
        public float catchProbability;
        public string fishName;
        public GameObject fishPrefab;
        public float size;
        public float weight;
        public int catchTime;
        public int slotSize;
    }
}