using System;
using System.Collections.Generic;
using Code.Fishing.Fish;

namespace Code.Fishing
{
    public class CatchLog
    {
        private readonly List<FishDataSO> _caught = new();

        public IReadOnlyList<FishDataSO> Caught => _caught;

        public event Action<FishDataSO> Added;

        public void Add(FishDataSO fish)
        {
            _caught.Add(fish);
            Added?.Invoke(fish);
        }

        public bool Remove(FishDataSO fish) => _caught.Remove(fish);
    }
}
