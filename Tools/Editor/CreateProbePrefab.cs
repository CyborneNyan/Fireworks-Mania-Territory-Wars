using System;
using System.IO;
using FireworksMania.Core.Behaviors.Fireworks;
using FireworksMania.Core.Behaviors.Fireworks.Parts;
using FireworksMania.Core.Definitions.EntityDefinitions;
using FireworksMania.Core.Persistence;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Timo.TerritoryWars.Editor
{
    // Editor only. Place outside the mod so uMod never packs the setup code.
    public static class CreateProbePrefab
    {
        private const string Root = "Assets/Mods/Timo_TerritoryWars";
        private const string Id = "Timo_Firecracker_TerritoryProbe";
        private const string DefinitionPath = Root + "/Definitions/" + Id + ".asset";
        private const string PrefabPath = Root + "/Prefabs/" + Id + ".prefab";

        public static void Verify()
        {
            AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceSynchronousImport);
            var definition = AssetDatabase.LoadAssetAtPath<FireworkEntityDefinition>(DefinitionPath);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (!prefab || !definition)
                throw new InvalidOperationException($"Import unvollständig: {prefab}, {definition}");
            if (definition.Id != Id)
                throw new InvalidOperationException("Unerwartete Definition: " + definition.Id);
            if (definition.PrefabGameObject != prefab)
                throw new InvalidOperationException("Definition verweist auf: " + definition.PrefabGameObject);
            var firecracker = prefab.GetComponent<FirecrackerBehavior>();
            if (firecracker.EntityDefinition != definition)
                throw new InvalidOperationException("Böller verweist auf: " + firecracker.EntityDefinition);
            var contents = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                int probes = contents.GetComponents<TerritoryNetworkProbe>().Length;
                if (probes != 1)
                {
                    var script = AssetDatabase.LoadAssetAtPath<MonoScript>(Root + "/Scripts/TerritoryNetworkProbe.cs");
                    Debug.Log($"[Territory Wars] Skripttyp: {script.GetClass()}");
                    foreach (var component in contents.GetComponents<Component>())
                        Debug.Log("[Territory Wars] Komponente: " + component?.GetType().FullName);
                    throw new InvalidOperationException("Anzahl der Testkomponenten: " + probes);
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
            }

            var template = Resources.Load<GameObject>("ModSamples/Prefabs/Firecracker_Template_Prefab");
            uint hash = NetworkHash(prefab);
            if (hash == 0 || hash == NetworkHash(template))
                throw new InvalidOperationException("Das Testobjekt benötigt eine eigene Netzwerk-ID.");
            PrefabUtility.SavePrefabAsset(prefab);
            Debug.Log($"[Territory Wars] Netzwerk-ID des Test-Prefabs: {hash}");
        }

        private static uint NetworkHash(GameObject prefab)
        {
            var fields = new SerializedObject(prefab.GetComponent<NetworkObject>());
            return fields.FindProperty("GlobalObjectIdHash").uintValue;
        }

        [MenuItem("Territory Wars/Testobjekt anlegen")]
        public static void Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !AssetDatabase.IsValidFolder(Root))
                throw new InvalidOperationException("Mod-Ordner prüfen und den Spielmodus beenden.");
            if (File.Exists(DefinitionPath) || File.Exists(PrefabPath))
                throw new InvalidOperationException("Testobjekt bereits vorhanden. Nichts überschrieben.");

            var template = Resources.Load<GameObject>("ModSamples/Prefabs/Firecracker_Template_Prefab");
            if (!template || !template.GetComponent<NetworkObject>() ||
                template.GetComponentsInChildren<ExplosionBehavior>(true).Length != 1)
                throw new InvalidOperationException("Netzwerkobjekt oder einzelne Explosion in der Vorlage fehlt.");
            var sample = template.GetComponent<FirecrackerBehavior>().EntityDefinition as FireworkEntityDefinition;
            if (!sample || !sample.EntityDefinitionType)
                throw new InvalidOperationException("Feuerwerksdefinition der Vorlage fehlt.");

            foreach (string folder in new[] { "Definitions", "Prefabs" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + folder))
                    AssetDatabase.CreateFolder(Root, folder);

            var definition = Object.Instantiate(sample);
            definition.name = Id;
            var fields = new SerializedObject(definition);
            fields.FindProperty("_id").stringValue = Id;
            fields.FindProperty("_itemName").stringValue = "Territory Wars – Netzwerktest";
            fields.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(definition, DefinitionPath);

            var instance = Object.Instantiate(template);
            try
            {
                instance.name = Id;
                foreach (var component in instance.GetComponents<IHaveBaseEntityDefinition>())
                    component.EntityDefinition = definition;
                instance.AddComponent<TerritoryNetworkProbe>();
                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
                if (!prefab)
                    throw new InvalidOperationException("Das Test-Prefab konnte nicht gespeichert werden.");
                fields.Update();
                fields.FindProperty("_prefabGameObject").objectReferenceValue = prefab;
                fields.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssets();
                if (definition.PrefabGameObject != prefab ||
                    prefab.GetComponent<FirecrackerBehavior>().EntityDefinition != definition)
                    throw new InvalidOperationException("Verknüpfung von Definition und Prefab prüfen.");
                Debug.Log("[Territory Wars] Testobjekt angelegt.", definition);
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }
    }
}
