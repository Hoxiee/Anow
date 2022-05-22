using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using Game.Scripts.Core.Utility;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Game.Scripts.Core.ModSystem
{
    [DisallowMultipleComponent]
    public class ModLoader : MonoBehaviour
    {
        private static ModLoader _instance;

        [SerializeField] private bool loadMods = true;
        [Space] [SerializeField] private ModStorageSo modStorage;

        public static ModStorageSo ModStorage => _instance.modStorage;

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            ModSystemConfig.CreateModDirectoriesIfNeeded();

            ModStorage.LoadBuiltinMods();

            if (loadMods) LoadMods();
        }

        private void OnApplicationQuit()
        {
            UnloadMods();
        }

        public static void LoadMods()
        {
            foreach (var file in Directory.GetFiles(ModSystemConfig.ModDirectory, "*.amod"))
            {
                Load(file, true);
            }
        }

        public static void UnloadMods()
        {
            ModStorage.Clear();
        }

        public static bool Load(string modFile, bool loadEnabled = false)
        {
            var modFilePath = Path.Combine(ModSystemConfig.ModDirectory, modFile);

            if (string.IsNullOrEmpty(modFile) || !File.Exists(modFilePath))
            {
                // "Mod's file was not found at the specified path"
                return false;
            }

            try
            {
                using var zip = ZipFile.OpenRead(modFilePath);

                var modInfo = zip.GetEntry("modinfo.yaml");

                if (modInfo == null)
                {
                    // "File modinfo.yaml was not found in mod"
                    return false;
                }

                var mod = ReadModInfoFromZipArchiveEntry(modInfo);

                if (mod == null)
                {
                    // "Mod was read with an error"
                    return false;
                }

                foreach (var entry in zip.Entries)
                {
                    var path = entry.FullName.Split('/', StringSplitOptions.RemoveEmptyEntries);

                    switch (path.Length)
                    {
                        #region Reader -> Component
                        case 4 when path[0].ToLower() == "components":
                        {
                            if (loadEnabled &&
                                mod.ComponentLoadingData != null &&
                                mod.ComponentLoadingData.ContainsKey(path[1].ToLower()) &&
                                mod.ComponentLoadingData[path[1].ToLower()]
                                    .Contains($"{path[2].ToLower()}/{path[3].ToLower()}"))
                            {
                                Debug.LogWarning($"Component: <color=orange>{entry.FullName}</color>"); // ! 
                                
                            }

                            continue;
                        }
                        #endregion
                        #region Reader -> Images
                        case 2 when path[0].ToLower() == "images" &&
                                    (path[1].ToLower().EndsWith(".png") || path[1].ToLower().EndsWith(".jpg")):
                        {
                            Debug.LogWarning($"Image: <color=orange>{entry.FullName}</color>"); // ! 

                            var image = ReadSpriteFromZipArchiveEntry(entry);

                            if (image != null)
                            {
                                mod.Images.Add(image);
                            }

                            continue;
                        }
                        #endregion
                        #region Reader -> Icon
                        case 1 when entry.FullName.ToLower() is "icon.png" or "icon.jpg":
                        {
                            Debug.LogWarning($"Icon: <color=orange>{entry.FullName}</color>"); // ! 

                            mod.AddIconIfNull(ReadSpriteFromZipArchiveEntry(entry));

                            continue;
                        }
                        #endregion
                        default:
                        {
                            Debug.LogWarning($"<color=red>Another Entry</color>: <color=orange>{entry.FullName}</color>");
                            break;
                        }
                    }
                }

                mod.Init(modFile, ComputeMD5CheckSum(modFilePath));

                if (mod.Initialized == false)
                {
                    // "Mod was not initialized"
                    return false;
                }

                ModStorage.Add(mod);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public static bool Unload(string modId)
        {
            if (string.IsNullOrEmpty(modId)) return false;

            var mod = ModStorage.LoadedMods.Find(m => 
                string.Equals(m.Id, modId, StringComparison.CurrentCultureIgnoreCase));

            if (mod == null) return false;

            mod.Disable();
            ModStorage.Remove(mod);

            return true;
        }

        #region Helpers

        public static string ComputeMD5CheckSum(string filePath)
        {
            if (!File.Exists(filePath)) return null;

            using var fs = File.OpenRead(filePath);
            using var md5 = new MD5CryptoServiceProvider();

            var checkSum = md5.ComputeHash(fs);
            var result = BitConverter.ToString(checkSum).Replace("-", string.Empty);

            return result;
        }

        #endregion

        #region Readers

        private static Mod ReadModInfoFromZipArchiveEntry(ZipArchiveEntry entry)
        {
            if (entry == null) return null;

            using var stream = entry.Open();
            using var reader = new StreamReader(stream);

            var mod = new DeserializerBuilder()
                .WithNamingConvention(UnderscoredNamingConvention.Instance)
                .Build()
                .Deserialize<Mod>(reader.ReadToEnd());

            return mod;
        }

        private static Sprite ReadSpriteFromZipArchiveEntry(ZipArchiveEntry entry)
        {
            if (entry == null) return null;

            using var stream = entry.Open();
            using var ms = new MemoryStream();

            stream.CopyTo(ms);

            var result = SpriteLoader.TryLoadSprite(ms.ToArray());
            return result;
        }

        #endregion
    }
}