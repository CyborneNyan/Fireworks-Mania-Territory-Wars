using System;

namespace Timo.TerritoryWars
{
    public static class ExplosionDamage
    {
        public const int StartingHp = 100;

        public static int Calculate(double distance, double radius, int maxDamage)
        {
            if (radius <= 0 || double.IsNaN(radius) || double.IsInfinity(radius))
                throw new ArgumentOutOfRangeException(nameof(radius));
            if (maxDamage < 0)
                throw new ArgumentOutOfRangeException(nameof(maxDamage));
            if (distance < 0 || double.IsNaN(distance) || distance >= radius)
                return 0;

            return (int)Math.Round(maxDamage * (1 - distance / radius),
                MidpointRounding.AwayFromZero);
        }

        public static int RemainingHp(int currentHp, int damage)
        {
            return Math.Max(0, Math.Max(0, currentHp) - Math.Max(0, damage));
        }
    }
}
