using System;
using System.IO;
using FireworksMania.Core.Definitions;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Timo.TerritoryWars.Editor
{
    public static class CreateProbePrefab
    {
        private const string Root = "Assets/Mods/Timo_TerritoryWars";
        private const string Id = "Timo_TerritoryMenu";
        private const string DefinitionPath = Root + "/Definitions/" + Id + ".asset";
        private const string PrefabPath = Root + "/Prefabs/" + Id + ".prefab";

        [MenuItem("Territory Wars/Startmenü vorbereiten")]
        public static void Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !AssetDatabase.IsValidFolder(Root))
                throw new InvalidOperationException("Mod-Ordner prüfen und den Spielmodus beenden.");
            foreach (string folder in new[] { "Definitions", "Prefabs" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + folder))
                    AssetDatabase.CreateFolder(Root, folder);

            // Keep the 0A assets and GUIDs outside the exported mod on upgrade.
            ArchiveLegacyAsset("Definitions/Timo_Firecracker_TerritoryProbe.asset");
            ArchiveLegacyAsset("Prefabs/Timo_Firecracker_TerritoryProbe.prefab");

            if (!File.Exists(PrefabPath))
            {
                var instance = new GameObject(Id);
                try
                {
                    instance.AddComponent<NetworkObject>();
                    instance.AddComponent<TerritoryNetworkProbe>();
                    if (!PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath))
                        throw new InvalidOperationException("Start-Prefab konnte nicht gespeichert werden.");
                }
                finally { Object.DestroyImmediate(instance); }
            }

            AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (!prefab || prefab.GetComponents<NetworkObject>().Length != 1 ||
                prefab.GetComponents<TerritoryNetworkProbe>().Length != 1)
                throw new InvalidOperationException("Netzwerkobjekt und Menü auf dem Start-Prefab prüfen.");

            if (!File.Exists(DefinitionPath))
            {
                var startup = ScriptableObject.CreateInstance<StartupPrefabDefinition>();
                var fields = new SerializedObject(startup);
                fields.FindProperty("_prefabGameObject").objectReferenceValue = prefab;
                fields.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(startup, DefinitionPath);
            }

            PrefabUtility.SavePrefabAsset(prefab);
            AssetDatabase.SaveAssets();
            var definition = AssetDatabase.LoadAssetAtPath<StartupPrefabDefinition>(DefinitionPath);
            if (!definition || definition.PrefabGameObject != prefab ||
                AssetDatabase.FindAssets("t:StartupPrefabDefinition", new[] { Root }).Length != 1)
                throw new InvalidOperationException("Genau eine verknüpfte Startdefinition erforderlich.");

            uint hash = new SerializedObject(prefab.GetComponent<NetworkObject>())
                .FindProperty("GlobalObjectIdHash").uintValue;
            if (hash == 0)
                throw new InvalidOperationException("Die Netzwerk-ID des Menüs fehlt.");
            Debug.Log($"[Territory Wars] Netzwerk-ID des Startmenüs: {hash}");
        }

        private static void ArchiveLegacyAsset(string relativePath)
        {
            string source = Root + "/" + relativePath;
            if (!File.Exists(source))
                return;
            const string backup = "Assets/TerritoryWarsArchive";
            if (!AssetDatabase.IsValidFolder(backup))
                AssetDatabase.CreateFolder("Assets", "TerritoryWarsArchive");
            string error = AssetDatabase.MoveAsset(source, backup + "/" + Path.GetFileName(source));
            if (!string.IsNullOrEmpty(error))
                throw new InvalidOperationException(error);
        }
    }
}
