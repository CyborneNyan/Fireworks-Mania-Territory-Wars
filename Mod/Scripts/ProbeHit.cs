namespace Timo.TerritoryWars
{
    // A single simulated hit per test object. No player health is changed.
    public sealed class ProbeHit
    {
        private double? readySince;
        private bool applied;

        public int Tick(double serverSeconds, int connectionCount)
        {
            if (applied)
                return 0;
            if (connectionCount < 2)
            {
                readySince = null;
                return 0;
            }

            if (!readySince.HasValue)
                readySince = serverSeconds;
            if (serverSeconds - readySince.Value < 5)
                return 0;

            applied = true;
            return ExplosionDamage.Calculate(5, 10, 60);
        }
    }
}
