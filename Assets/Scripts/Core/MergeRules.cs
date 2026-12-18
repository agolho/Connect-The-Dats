using System;

namespace ConnectTheDats.Core
{
    /// <summary>Value arithmetic for the game. Every dot value is a power of two, starting at 2.</summary>
    public static class MergeRules
    {
        /// <summary>The largest value a dot can hold (2^30), so values always fit in an int.</summary>
        public const int MaxValue = 1 << 30;

        public static bool IsValidDotValue(int value) => value >= 2 && (value & (value - 1)) == 0;

        /// <summary>
        /// The value a chain of <paramref name="count"/> dots of <paramref name="value"/> merges into:
        /// the chain's total, rounded down to a power of two.
        /// </summary>
        public static int ResultValue(int value, int count)
        {
            if (!IsValidDotValue(value)) throw new ArgumentOutOfRangeException(nameof(value), value, "Not a dot value.");
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), count, "A chain has at least one dot.");

            var total = (long)value * count;
            if (total >= MaxValue) return MaxValue;

            var result = 1;
            while ((long)result * 2 <= total) result *= 2;
            return result;
        }

        /// <summary>0 for 2, 1 for 4, 2 for 8 ... Used to pick a colour or sprite per value tier.</summary>
        public static int TierOf(int value)
        {
            if (!IsValidDotValue(value)) throw new ArgumentOutOfRangeException(nameof(value), value, "Not a dot value.");
            var tier = -1;
            while (value > 1)
            {
                value >>= 1;
                tier++;
            }
            return tier;
        }

        /// <summary>Short label for a dot: 2 ... 512, then 1K, 2K ... 512K, then 1M and up.</summary>
        public static string Format(int value)
        {
            if (value < 1024) return value.ToString();
            if (value < 1024 * 1024) return (value / 1024) + "K";
            return (value / (1024 * 1024)) + "M";
        }
    }
}
