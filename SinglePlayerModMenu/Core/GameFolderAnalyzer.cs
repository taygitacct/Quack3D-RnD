using System;
using System.IO;

namespace SinglePlayerModMenu.Core
{
    public class FolderScanResult
    {
        public string FolderPath;
        public bool Exists;
        public string DataFolderName;
        public string RuntimeBackend;
        public string UnityVersionHint;
        public string InputSystem;
        public bool HasBepInEx;
        public bool HasAssemblyCSharp;
        public string ErrorMessage;
        public string CsprojSnippet;
    }

    public static class GameFolderAnalyzer
    {
        public static FolderScanResult ScanFolder(string rawPath)
        {
            FolderScanResult result = new FolderScanResult
            {
                FolderPath = (rawPath ?? string.Empty).Trim().Trim('"'),
                RuntimeBackend = "Unknown",
                UnityVersionHint = "Unknown",
                InputSystem = "Unknown",
            };

            if (string.IsNullOrEmpty(result.FolderPath))
            {
                result.ErrorMessage = "Enter a local game folder path.";
                return result;
            }

            try
            {
                if (!Directory.Exists(result.FolderPath))
                {
                    result.Exists = false;
                    result.ErrorMessage = "Directory does not exist.";
                    return result;
                }

                result.Exists = true;
                result.HasBepInEx = Directory.Exists(Path.Combine(result.FolderPath, "BepInEx"));

                string[] subDirs = Directory.GetDirectories(result.FolderPath, "*_Data");
                if (subDirs.Length == 0)
                {
                    result.ErrorMessage = "No *_Data folder found (not a standard Unity standalone build).";
                    return result;
                }

                string dataDir = subDirs[0];
                result.DataFolderName = Path.GetFileName(dataDir);

                string managedDir = Path.Combine(dataDir, "Managed");
                string il2CppMeta = Path.Combine(Path.Combine(Path.Combine(dataDir, "il2cpp_data"), "Metadata"), "global-metadata.dat");
                bool hasGameAssembly = File.Exists(Path.Combine(result.FolderPath, "GameAssembly.dll"));
                bool hasManagedAssembly = File.Exists(Path.Combine(managedDir, "Assembly-CSharp.dll"));

                result.HasAssemblyCSharp = hasManagedAssembly;
                if (File.Exists(il2CppMeta) || hasGameAssembly)
                {
                    result.RuntimeBackend = "IL2CPP";
                }
                else if (hasManagedAssembly)
                {
                    result.RuntimeBackend = "Mono";
                }

                bool hasLegacy = File.Exists(Path.Combine(managedDir, "UnityEngine.InputLegacyModule.dll"));
                bool hasNewInput = File.Exists(Path.Combine(managedDir, "Unity.InputSystem.dll"));
                if (hasNewInput && hasLegacy)
                {
                    result.InputSystem = "Both (Legacy + New InputSystem)";
                }
                else if (hasNewInput)
                {
                    result.InputSystem = "New InputSystem";
                }
                else if (hasLegacy)
                {
                    result.InputSystem = "Legacy Input";
                }
                else if (result.RuntimeBackend == "IL2CPP")
                {
                    result.InputSystem = "Check IL2CPP dump / UnityPlayer";
                }

                string globalGameManagers = Path.Combine(dataDir, "globalgamemanagers");
                if (File.Exists(globalGameManagers))
                {
                    result.UnityVersionHint = TryReadUnityVersionString(globalGameManagers);
                }

                result.CsprojSnippet =
                    "<UnityGameDir>" + result.FolderPath + "</UnityGameDir>\n" +
                    "<ManagedDir>$(UnityGameDir)\\" + result.DataFolderName + "\\Managed</ManagedDir>";
            }
            catch (Exception ex)
            {
                result.ErrorMessage = "Scan failed: " + ex.Message;
            }

            return result;
        }

        private static string TryReadUnityVersionString(string path)
        {
            try
            {
                byte[] buffer = new byte[Math.Min(128, (int)new FileInfo(path).Length)];
                using (FileStream fs = File.OpenRead(path))
                {
                    int read = fs.Read(buffer, 0, buffer.Length);
                    // Extract first printable ASCII token resembling "20xx.x.x..." or "6000.x.x..."
                    string ascii = string.Empty;
                    for (int i = 0; i < read; i++)
                    {
                        byte b = buffer[i];
                        if (b >= 32 && b <= 126)
                        {
                            ascii += (char)b;
                        }
                        else
                        {
                            if (LooksLikeUnityVersion(ascii))
                            {
                                return ascii;
                            }
                            ascii = string.Empty;
                        }
                    }
                    if (LooksLikeUnityVersion(ascii))
                    {
                        return ascii;
                    }
                }
            }
            catch
            {
                // Ignore read issues on locked files
            }

            return "Unknown";
        }

        private static bool LooksLikeUnityVersion(string token)
        {
            if (string.IsNullOrEmpty(token) || token.Length < 6 || token.Length > 20)
            {
                return false;
            }
            int dots = 0;
            for (int i = 0; i < token.Length; i++)
            {
                if (token[i] == '.') dots++;
            }
            return dots >= 2 && (token.StartsWith("20") || token.StartsWith("6000.") || token.StartsWith("5."));
        }
    }
}
