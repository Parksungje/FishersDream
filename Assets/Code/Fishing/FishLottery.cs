using System;
using System.Collections.Generic;
using Code.Fishing.Fish;

namespace Code.Fishing
{
    public class FishLottery
    {
        private readonly IReadOnlyList<FishDataSO> _candidates;
        private readonly Func<float, float, float> _range;

        public FishLottery(IReadOnlyList<FishDataSO> candidates, Func<float, float, float> range)
        {
            _candidates = candidates;
            _range = range;
        }

        public bool HasCandidates => _candidates != null && _candidates.Count > 0;

        public FishDataSO Draw()
        {
            float total = 0f;
            foreach (var fish in _candidates)
                total += fish.catchProbability;

            float roll = _range(0f, total);
            float cumulative = 0f;
            foreach (var fish in _candidates)
            {
                cumulative += fish.catchProbability;
                if (roll <= cumulative)
                    return fish;
            }

            return _candidates[^1];
        }
    }
}
