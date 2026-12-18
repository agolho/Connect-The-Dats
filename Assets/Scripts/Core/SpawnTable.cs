using System;

namespace ConnectTheDats.Core
{
    /// <summary>
    /// Weighted random dot values. Weight i is the chance of 2^(i+1); weights do not have to add up to 1.
    /// </summary>
    public sealed class SpawnTable
    {
        private readonly float[] _weights;
        private readonly float _total;

        public SpawnTable(float[] weights)
        {
            if (weights == null || weights.Length == 0) throw new ArgumentException("At least one weight is needed.", nameof(weights));
            if (weights.Length > 30) throw new ArgumentException("At most 30 tiers (up to 2^30).", nameof(weights));

            _weights = (float[])weights.Clone();
            foreach (var weight in _weights)
            {
                if (weight < 0 || float.IsNaN(weight)) throw new ArgumentException("Weights cannot be negative.", nameof(weights));
                _total += weight;
            }
            if (_total <= 0) throw new ArgumentException("At least one weight must be above zero.", nameof(weights));
        }

        public int Next(Random random)
        {
            var roll = (float)(random.NextDouble() * _total);
            var lastPositive = 0;
            for (var i = 0; i < _weights.Length; i++)
            {
                if (_weights[i] <= 0) continue;
                lastPositive = i;
                roll -= _weights[i];
                if (roll < 0) return ValueOfTier(i);
            }
            // Float rounding can leave a sliver past the last weight: it belongs to the last tier that can spawn.
            return ValueOfTier(lastPositive);
        }

        private static int ValueOfTier(int tier) => 2 << tier;
    }
}
