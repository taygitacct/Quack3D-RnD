using System;
using System.IO;
using UnityEngine;

namespace SinglePlayerModMenu.Core
{
    public class EnvironmentInfo
    {
        public string UnityVersion;
        public string RuntimeBackend;
        public string InputSystem;
        public string DataPath;
        public string GameRootPath;
        public string ManagedPath;
        public string Platform;
        public bool HasBepInEx;
        public bool HasAssemblyCSharp;
    }

    public static class EnvDetector
    {
        public static EnvironmentInfo DetectCurrentProcess()
        {
            string dataPath = Application.dataPath ?? string.Empty;
            string gameRoot = string.Empty;
            try
            {
                DirectoryInfo parent = Directory.GetParent(dataPath);
                if (parent != null)
                {
                    gameRoot = parent.FullName;
                }
            }
            catch
            {
                gameRoot = string.Empty;
            }

            string managedPath = Path.Combine(dataPath, "Managed");
            bool hasIl2Cpp = Directory.Exists(Path.Combine(dataPath, "il2cpp_data")) ||
                             (!string.IsNullOrEmpty(gameRoot) && File.Exists(Path.Combine(gameRoot, "GameAssembly.dll")));
            bool hasManaged = Directory.Exists(managedPath) &&
                              File.Exists(Path.Combine(managedPath, "Assembly-CSharp.dll"));

            string runtimeBackend = hasIl2Cpp
                ? "IL2CPP"
                : (hasManaged ? "Mono" : "Unknown");

            string inputSystem = DetectLoadedInputSystem();

            return new EnvironmentInfo
            {
                UnityVersion = Application.unityVersion ?? "Unknown",
                RuntimeBackend = runtimeBackend,
                InputSystem = inputSystem,
                DataPath = dataPath,
                GameRootPath = gameRoot,
                ManagedPath = managedPath,
                Platform = Application.platform.ToString(),
                HasBepInEx = !string.IsNullOrEmpty(gameRoot) && Directory.Exists(Path.Combine(gameRoot, "BepInEx")),
                HasAssemblyCSharp = hasManaged,
            };
        }

        private static string DetectLoadedInputSystem()
        {
            bool hasLegacy = false;
            bool hasNewInput = false;

            try
            {
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();
                for (int i = 0; i < assemblies.Length; i++)
                {
                    string name = assemblies[i].GetName().Name;
                    if (string.Equals(name, "Unity.InputSystem", StringComparison.OrdinalIgnoreCase))
                    {
                        hasNewInput = true;
                    }
                    else if (string.Equals(name, "UnityEngine.InputLegacyModule", StringComparison.OrdinalIgnoreCase))
                    {
                        hasLegacy = true;
                    }
                }
            }
            catch
            {
                return "Unknown";
            }

            if (hasNewInput && hasLegacy) return "Both (Legacy + New InputSystem)";
            if (hasNewInput) return "New InputSystem (Unity.InputSystem)";
            if (hasLegacy) return "Legacy Input (UnityEngine.Input)";
            return "Unknown";
        }
    }
}
