using System;
using System.IO;
using UnityEngine;

namespace Game.Scripts.Core.ModSystem
{
    [CreateAssetMenu(menuName = "Anow/Mod System/Mod System Settings", fileName = "ModSystemSettings", order = 51)]
    public class ModSystemConfig : ScriptableObject
    {
#if SCRIPT_DEBUG
        #if UNITY_EDITOR
            public static string ModDirectory => Path.Combine
                (Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Kato", "Anow", ".debug", "Mods");

            private void OnValidate()
            {
                if (Directory.Exists(ModDirectory)) return;
    
                Directory.CreateDirectory(ModDirectory);
            }
        #elif UNITY_STANDALONE
            public static string ModDirectory => Path.Combine
                (Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Kato", "Anow", ".debug", "Mods");
        #elif UNITY_ANDROID
            public static string ModDirectory => Path.Combine(Application.persistentDataPath, ".debug", "Mods");
        #endif
#else
        #if UNITY_STANDALONE
            public static string ModDirectory => Path.Combine(Application.dataPath, "Mods");
        #elif UNITY_ANDROID
            public static string ModDirectory => Path.Combine(Application.persistentDataPath, "Mods");
        #endif
#endif
        
        public static string ModSourcesDirectory => Path.Combine(ModDirectory, "Sources");
        public static string ModUnpackedDirectory => Path.Combine(ModDirectory, "Unpacked");

        private void OnEnable()
        {
            CreateModDirectoriesIfNeeded();
        }

        public static void CreateModDirectoriesIfNeeded()
        {
            if (Directory.Exists(ModSystemConfig.ModDirectory))
            {
                Directory.CreateDirectory(ModSystemConfig.ModDirectory);
            }

            if (Directory.Exists(ModSystemConfig.ModSourcesDirectory))
            {
                Directory.CreateDirectory(ModSystemConfig.ModSourcesDirectory);
            }

            if (Directory.Exists(ModSystemConfig.ModUnpackedDirectory))
            {
                Directory.CreateDirectory(ModSystemConfig.ModUnpackedDirectory);
            }
        }
    }
}