// Assets/Code/Fishing/Fish/Fish.cs
using UnityEngine;

namespace Code.Fishing.Fish
{
    public abstract class Fish : MonoBehaviour
    {
        protected FishDataSO _fishData;

        public virtual void Initialize(FishDataSO fishData)
        {
            _fishData = fishData;
        }

        public virtual void PrintInfo()
        {
            Debug.Log($"물고기 크기: {_fishData.size}, 무게: {_fishData.weight}");
        }
    }
}