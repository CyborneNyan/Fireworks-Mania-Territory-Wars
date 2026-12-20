using FireworksMania.Core.Behaviors.Fireworks.Parts;
using Unity.Netcode;
using UnityEngine;

namespace Timo.TerritoryWars
{
    // Diagnostic component for one dedicated firecracker prefab in a private session.
    public sealed class TerritoryNetworkProbe : NetworkBehaviour
    {
        private readonly NetworkVariable<int> testHp = new NetworkVariable<int>(
            ExplosionDamage.StartingHp, NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

        private ExplosionBehavior explosion;
        private ProbeHit hit;
        private bool explosionObserved;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (IsServer)
            {
                explosion = GetComponentInChildren<ExplosionBehavior>(true);
                explosionObserved = false;
                hit = new ProbeHit();
                testHp.Value = ExplosionDamage.StartingHp;
                if (explosion == null)
                    Debug.LogWarning("[Territory Wars] Explosionskomponente fehlt.");
            }
            testHp.OnValueChanged += OnHpChanged;
            LogHp(testHp.Value);
        }

        public override void OnNetworkDespawn()
        {
            testHp.OnValueChanged -= OnHpChanged;
            explosion = null;
            hit = null;
            base.OnNetworkDespawn();
        }

        private void Update()
        {
            if (!IsSpawned || !IsServer)
                return;

            var clients = NetworkManager.ConnectedClientsList;
            double now = NetworkManager.ServerTime.Time;
            int damage = hit.Tick(now, clients.Count);
            if (damage > 0)
                testHp.Value = ExplosionDamage.RemainingHp(testHp.Value, damage);

            // Observation only. Object ownership cannot establish who lit the fuse.
            if (explosionObserved || explosion == null || !explosion.IsExploding)
                return;

            explosionObserved = true;
            Debug.Log($"[Territory Wars] Testobjekt {NetworkObjectId}, Explosion beobachtet " +
                $"bei {now:F3} s, Position {explosion.transform.position}, Zündender unbekannt.");
            foreach (var client in clients)
            {
                var player = client.PlayerObject;
                string position = player == null ? "Spielerobjekt fehlt" : player.transform.position.ToString();
                Debug.Log($"[Territory Wars] Verbindung {client.ClientId}, Position {position}");
            }
        }

        private void OnHpChanged(int previous, int current) => LogHp(current);

        private void LogHp(int hp)
        {
            Debug.Log($"[Territory Wars] Testobjekt {NetworkObjectId}, Test-HP {hp}");
        }

        private void OnGUI()
        {
            if (IsSpawned)
                GUI.Box(new Rect(16, 80, 320, 32),
                    $"Territory Wars | Test {NetworkObjectId} | {testHp.Value} Test-HP");
        }
    }
}
