using UnityEngine;

namespace Code.Fishing.Fish
{
    public class Shark : Fish
    {
        public override void Initialize(FishDataSO fishData)
        {
            base.Initialize(fishData);
            Debug.Log("Shark initialized");
        }
    }
}