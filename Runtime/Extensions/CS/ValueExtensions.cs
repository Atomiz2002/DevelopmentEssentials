using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DevelopmentEssentials.Extensions.CS {

    public static class ValueExtensions {

        // public static int  Clamp(this int value, int min, int max)                => Math.Clamp(value, min, max);
        public static void Clamp(this ref int value, int min, int max) => value = Mathf.Clamp(value, min, max);

        public static int Max(this int value, int competitor) => Mathf.Max(value, competitor);

        /// Assigns and returns a random value in [min, max)
        public static int Random(this ref int value, int min, int max) => value = min.Random(max);

        public static int RandomUnique(this int value, int max) => value.RandomUnique(0, max);

        /// A random value in [min, max) different from <paramref name="value"/> (or <paramref name="value"/> if no other exists)
        public static int RandomUnique(this int value, int min, int max) {
            if (max - min <= 0)
                return value;

            if (max - min == 1)
                return min == value ? value : min;

            if (value < min || value >= max)
                return min.Random(max);

            // pick from the range without the current value: no retry loop
            int r = min.Random(max - 1);
            return r >= value ? r + 1 : r;
        }

        public static bool IsWithin(this int value, int min, int max)             => value <= max && value >= min;
        public static bool IsWithin<T>(this int value, IEnumerable<T> enumerable) => 0 <= value && value < enumerable.Count();

    }

}