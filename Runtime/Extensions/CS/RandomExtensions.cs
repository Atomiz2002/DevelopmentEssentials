using System;
using System.Threading;

namespace DevelopmentEssentials.Extensions.CS {

    public static class RandomExtensions {

        // `new Random()` per call repeats values when called in quick succession (time-based seed): one per thread.
        private static readonly ThreadLocal<Random> shared = new(() => new Random(Guid.NewGuid().GetHashCode()));

        public static Random Shared => shared.Value;

        /// [0, max)
        public static float Next(this Random random, float max) => (float) (random ?? Shared).NextDouble() * max;

        /// [min, max)
        public static float Next(this Random random, float min, float max) => (float) (random ?? Shared).NextDouble() * (max - min) + min;

        /// [0, max)
        public static int NextInt(this Random random, int max) => (random ?? Shared).Next(Math.Max(0, max));

        /// [min, max)
        public static int NextInt(this Random random, int min, int max) => max <= min ? min : (random ?? Shared).Next(min, max);

        /// [0, max)
        public static int Random(this int max) => Shared.Next(Math.Max(0, max));

        /// [min, max)
        public static int Random(this int min, int max) => max <= min ? min : Shared.Next(min, max);

    }

}
