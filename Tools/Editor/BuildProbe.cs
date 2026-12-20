using System;
using System.IO;
using UMod.BuildEngine;
using UMod.ModTools.Export;
using UMod.Shared;
using UnityEditor;
using UnityEngine;

namespace Timo.TerritoryWars.Editor
{
    public static class BuildProbe
    {
        private const string Root = "Assets/Mods/Timo_TerritoryWars";

        [MenuItem("Territory Wars/Test-Mod bauen")]
        public static void Build()
        {
            if (PlayerSettings.colorSpace != ColorSpace.Linear)
                throw new InvalidOperationException("Für den Test wird der Farbraum Linear benötigt.");

            var settings = ExportSettings.Active.LoadOrCreate();
            var profile = settings.ActiveExportProfile;
            if (profile == null || string.IsNullOrEmpty(profile.ModAssetsPath))
            {
                ModCreate.CreateNewMod(Path.GetFullPath(Root), true, false);
                settings = ExportSettings.Active.LoadOrCreate();
                profile = settings.ActiveExportProfile;
            }
            if (profile == null || profile.ModName != "Timo_TerritoryWars")
                throw new InvalidOperationException("Das aktive Exportprofil gehört nicht zur Test-Mod.");

            var args = Environment.GetCommandLineArgs();
            int rootIndex = Array.IndexOf(args, "-territoryRoot");
            string projectRoot = rootIndex < 0 ? Path.GetFullPath("..") : args[rootIndex + 1];
            string assetsPath = Path.Combine(projectRoot, "Unity", Root.Replace('/', Path.DirectorySeparatorChar));
            if (!Directory.Exists(assetsPath))
                throw new DirectoryNotFoundException(assetsPath);

            var output = Directory.CreateDirectory(Path.GetFullPath("../.local/Builds"));
            profile.ModName = "Timo_TerritoryWars";
            try
            {
                profile.ModAssetsPath = Path.GetFullPath(Root);
                profile.ModAuthor = "Timo";
                profile.ModVersion = "0.1.0";
                profile.ModExportPath = output.FullName;
                settings.OptimizeMode = BuildOptimizeMode.FileSize;
                settings.ShowOutputDirectory = false;
                settings.Save();

                if (!File.Exists(Root + "/Prefabs/Timo_Firecracker_TerritoryProbe.prefab"))
                    CreateProbePrefab.Create();
                CreateProbePrefab.Verify();

                // Generate Unity's C# projects without launching or switching the user's IDE.
                var generator = Type.GetType("Packages.Rider.Editor.RiderScriptEditor, Unity.Rider.Editor", true);
                generator.GetMethod("SyncSolution").Invoke(null, null);
                if (!File.ReadAllText("Assembly-CSharp.csproj").Contains("TerritoryNetworkProbe.cs"))
                    throw new InvalidOperationException("Netzwerktest fehlt im generierten C#-Projekt.");

                var result = ModToolsUtil.StartBuild(settings, null);
                if (result == null || !result.Successful)
                    throw new InvalidOperationException(result?.ErrorMessage ?? "Mod-Export fehlgeschlagen.",
                        result?.ErrorMainException);
                Debug.Log("[Territory Wars] Export abgeschlossen: " + result.BuiltModFile);
            }
            finally
            {
                // Keep the export profile usable after the temporary drive is released.
                profile.ModAssetsPath = assetsPath;
                profile.ModExportPath = Path.Combine(projectRoot, ".local", "Builds");
                settings.Save();
                AssetDatabase.SaveAssets();
            }
        }
    }
}
