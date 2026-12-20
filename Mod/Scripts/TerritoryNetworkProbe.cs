using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Timo.TerritoryWars
{
    // The game spawns this startup prefab once for the map.
    public sealed class TerritoryNetworkProbe : NetworkBehaviour
    {
        private readonly NetworkVariable<int> testHp = new NetworkVariable<int>(
            0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<int> connections = new NetworkVariable<int>(
            0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly ProbeMenu menu = new ProbeMenu();
        private ProbeSession session;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (IsServer)
            {
                session = new ProbeSession();
                testHp.Value = 0;
                connections.Value = NetworkManager.ConnectedClientsList.Count;
            }
            testHp.OnValueChanged += OnHpChanged;
            menu.ShowHint();
            Debug.Log($"[Territory Wars] Menü 0.2.0 bereit, ID {NetworkObjectId}, Host {IsServer}");
        }

        public override void OnNetworkDespawn()
        {
            testHp.OnValueChanged -= OnHpChanged;
            session = null;
            menu.Close();
            base.OnNetworkDespawn();
        }

        private void OnDisable() => menu.Close();

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                menu.Close();
        }

        private void Update()
        {
            if (!IsSpawned)
                return;

            if (IsServer)
            {
                int count = NetworkManager.ConnectedClientsList.Count;
                if (connections.Value != count)
                    connections.Value = count;
                session.Tick(NetworkManager.ServerTime.Time, count);
                if (testHp.Value != session.Hp)
                    testHp.Value = session.Hp;
            }

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f8Key.wasPressedThisFrame)
                menu.Toggle();
        }

        private void OnHpChanged(int previous, int current)
        {
            Debug.Log($"[Territory Wars] Test {NetworkObjectId}, Test-HP {current}");
            if (current == 0 || previous == 0)
                menu.Close();
        }

        private void OnGUI()
        {
            if (!IsSpawned || !IsClient)
                return;
            if (!menu.Draw(IsServer, connections.Value, NetworkObjectId, testHp.Value) || !IsServer)
                return;

            if (session.Hp == 0)
                session.Start();
            else
                session.Stop();
            testHp.Value = session.Hp;
        }
    }
}
