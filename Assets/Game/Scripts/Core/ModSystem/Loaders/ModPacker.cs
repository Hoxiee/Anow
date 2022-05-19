using System.IO;
using System.IO.Compression;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using CompressionLevel = System.IO.Compression.CompressionLevel;

namespace Game.Scripts.Core.ModSystem.Loaders
{
    public static class ModPacker
    {
        #region Pack/Unpack methods
        
        public static void PackAllMods()
        {
            
        }

        public static void UnpackAllAvailableMods()
        {
            
        }

        public static bool Pack(string directory)
        {
            CreateModDirectory();

            if (!Directory.Exists(ModSystemConfig.ModSourcesDirectory))
            {
                Directory.CreateDirectory(ModSystemConfig.ModSourcesDirectory);
                return false;
            }

            directory = Path.Combine(ModSystemConfig.ModSourcesDirectory, directory);
            var modInfo = Path.Combine(directory, "modinfo.yaml");

            if (!Directory.Exists(directory) || !File.Exists(modInfo)) return false;

            var mod = new DeserializerBuilder()
                .WithNamingConvention(UnderscoredNamingConvention.Instance)
                .IncludeNonPublicProperties()
                .IgnoreUnmatchedProperties()
                .Build()
                .Deserialize<Mod>(File.ReadAllText(modInfo));

            if (string.IsNullOrEmpty(mod.Id) || string.IsNullOrEmpty(mod.Name) ||
                string.IsNullOrEmpty(mod.Version) || string.IsNullOrEmpty(mod.GameVersion)) return false;

            var modArchive = Path.Combine(ModSystemConfig.ModDirectory, $"{mod.Id}_{mod.Version}-{mod.GameVersion}.amod");
            try
            {
                ZipFile.CreateFromDirectory(directory, modArchive, CompressionLevel.Optimal, false);
            }
            catch
            {
                File.Delete(modArchive);
                ZipFile.CreateFromDirectory(directory, modArchive, CompressionLevel.Optimal, false);
            }

            return true;
        }

        public static bool Unpack(string file)
        {
            CreateModDirectory();
            
            if (!Directory.Exists(ModSystemConfig.ModUnpackedDirectory))
            {
                Directory.CreateDirectory(ModSystemConfig.ModUnpackedDirectory);
            }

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

        #region Utilities
        
        private static void CreateModDirectory()
        {
            if (!Directory.Exists(ModSystemConfig.ModDirectory))
            {
                Directory.CreateDirectory(ModSystemConfig.ModDirectory);
            }
        }
        
        #endregion
    }
}