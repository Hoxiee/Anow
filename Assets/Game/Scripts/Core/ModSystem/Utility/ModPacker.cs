using System.IO;
using System.IO.Compression;
using UnityEngine;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using CompressionLevel = System.IO.Compression.CompressionLevel;

namespace Game.Scripts.Core.ModSystem.Utility
{
    public static class ModPacker
    {
        #region Pack/Unpack Methods
        
        public static void PackAllMods()
        {
            foreach (var directory in Directory.GetDirectories(ModSystemConfig.ModSourcesDirectory))
            {
                if (File.Exists(Path.Combine(ModSystemConfig.ModSourcesDirectory, directory, "modinfo.yaml"))) 
                    continue;

                Pack(directory);
            }
        }

        public static void UnpackAllAvailableMods()
        {
            foreach (var file in Directory.GetFiles(ModSystemConfig.ModDirectory))
            {
                Unpack(file);
            }
        }

        public static bool Pack(string directory)
        {
            ModSystemConfig.CreateModDirectoriesIfNeeded();

            directory = Path.Combine(ModSystemConfig.ModSourcesDirectory, directory);
            var modInfo = Path.Combine(directory, "modinfo.yaml");

            if (!Directory.Exists(directory) || !File.Exists(modInfo)) return false;

            Mod mod;
            using (var reader = new StreamReader(modInfo))
            {
                try
                {
                    mod = new DeserializerBuilder()
                        .WithNamingConvention(UnderscoredNamingConvention.Instance)
                        .Build()
                        .Deserialize<Mod>(reader.ReadToEnd());
                }
                catch (YamlException e)
                {
                    #if UNITY_EDITOR
                    Debug.Log($"[EDITOR][MOD SYSTEM] {e.Message} Start: {e.Start}, End: {e.End}");
                    #endif
                    
                    return false;
                }
            }

            if (string.IsNullOrEmpty(mod.Id) || 
                string.IsNullOrEmpty(mod.Name) || 
                string.IsNullOrEmpty(mod.Version) || 
                mod.GameVersions.Length == 0) return false;

            var modArchive = Path
                .Combine(ModSystemConfig.ModDirectory, $"{mod.Id}_{mod.Version}-{Application.version}.amod");

            try
            {
                if (File.Exists(modArchive))File.Delete(modArchive);
                
                ZipFile.CreateFromDirectory(directory, modArchive, CompressionLevel.Optimal, false);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public static bool Unpack(string file)
        {
            ModSystemConfig.CreateModDirectoriesIfNeeded();
            
            file = Path.Combine(ModSystemConfig.ModDirectory, file);

            if (!File.Exists(file)) return false;

            try
            {
                ZipFile.ExtractToDirectory(file, Path.Combine(
                    ModSystemConfig.ModUnpackedDirectory, 
                    Path.GetFileNameWithoutExtension(file)));
                return true;
            }
            catch
            {
                return false;
            }
        }
        
        #endregion
    }
}