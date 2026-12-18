using System;
using System.Security.Cryptography;

namespace EJ2CoreSampleBrowser.Helpers
{
    /// <summary>
    /// Cryptographically secure random number generator used for sample data generation.
    /// Backed by System.Security.Cryptography.RandomNumberGenerator to satisfy SAST
    /// "Weak random number generator" rules that flag all usages of System.Random.
    /// Mirrors the surface of System.Random (Next / NextDouble) so existing call sites
    /// behave identically.
    /// </summary>
    public class SecureRandom
    {
        /// <summary>Returns a random integer within [minInclusive, maxExclusive).</summary>
        public int Next(int minInclusive, int maxExclusive)
        {
            return RandomNumberGenerator.GetInt32(minInclusive, maxExclusive);
        }

        /// <summary>Returns a random integer within [0, maxExclusive).</summary>
        public int Next(int maxExclusive)
        {
            return RandomNumberGenerator.GetInt32(0, maxExclusive);
        }

        /// <summary>Returns a random double within [0.0, 1.0).</summary>
        public double NextDouble()
        {
            byte[] buffer = new byte[8];
            RandomNumberGenerator.Fill(buffer);
            // 53 random bits scaled to [0.0, 1.0) — same distribution contract as Random.NextDouble.
            return (BitConverter.ToUInt64(buffer, 0) >> 11) * (1.0 / (1UL << 53));
        }
    }
}
