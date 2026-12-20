namespace Timo.TerritoryWars
{
    // One instance per map on the host. Zero hides the test display.
    public sealed class ProbeSession
    {
        private ProbeHit hit;
        public int Hp { get; private set; }

        public void Start()
        {
            if (hit != null)
                return;
            hit = new ProbeHit();
            Hp = ExplosionDamage.StartingHp;
        }

        public void Tick(double serverSeconds, int connections)
        {
            if (hit != null)
                Hp = ExplosionDamage.RemainingHp(Hp, hit.Tick(serverSeconds, connections));
        }

        public void Stop()
        {
            hit = null;
            Hp = 0;
        }
    }
}
