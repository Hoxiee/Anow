using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Scripts.Core.ModSystem.Utility;
using Sirenix.OdinInspector;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.ModSystem
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = "Anow/Mod System/Mod Storage", fileName = "ModStorage", order = 51)]
    public class ModStorageSo : SerializedScriptableObject
    {
        [field: Title("GENERAL")]
        [field: SerializeField] 
        public List<Mod> BuiltinMods { get; private set; } = new();
        [field: ShowInInspector, ReadOnly, HideInEditorMode, PropertySpace] 
        public List<Mod> LoadedMods { get; private set; } = new();

        [Title("INFO")]
        [ShowInInspector, ReadOnly, ShowIf("@BuiltinMods.Count > 0 || LoadedMods.Count > 0"), LabelText("All Mods"), PropertySpace(SpaceBefore = 6)]
        public List<Mod> Mods => new List<Mod>().Concat(BuiltinMods).Concat(LoadedMods).ToList();
        public List<Mod> EnabledMods => Mods.Where(m => m.Enabled).ToList();
        public List<Mod> DisabledMods => Mods.Where(m => !m.Enabled).ToList();

        public Mod GetModById(string id)
        {
            return LoadedMods.Find(mod => string.Equals(mod.Id, id, StringComparison.CurrentCultureIgnoreCase));
        }

        public void Add(Mod mod)
        {
            if (Mods.Contains(mod) || Mods.Select(m => m.Id).Contains(mod.Id))
            {
                #if SCRIPT_DEBUG
                Debug.LogWarning($"[MOD STORAGE] Unable to add \"{mod.Id}\" mod because a mod with similar ID has already been loaded");
                #endif

                return;
            }

            if (mod.Initialized == false) return;

            LoadedMods.Add(mod);
        }

        public void Remove(Mod mod)
        {
            mod.Disable();
            
            LoadedMods.Remove(mod);
        }

        public void Clear()
        {
            foreach (var mod in LoadedMods)
            {
                mod.Disable();
            }
            
            LoadedMods.Clear();
        }
        
        public void LoadBuiltinMods()
        {
            foreach (var mod in BuiltinMods)
            {
                mod.Enable();
            }
        }

#if UNITY_EDITOR
        [FoldoutGroup("MOD CONTROL"), PropertyOrder(-5), PropertySpace(4, 4)]
        [Button(ButtonSizes.Large)]
        public void OpenModsFolder()
        {
            UnityEditor.EditorUtility.RevealInFinder(ModSystemConfig.ModDirectory);
        }

        [FoldoutGroup("MOD CONTROL"), PropertyOrder(-2)]
        [Button(ButtonSizes.Medium)]
        public void PackMod(string modSource)
        {
            if (string.IsNullOrEmpty(modSource)) return;

            if (!Directory.Exists(Path.Combine(ModSystemConfig.ModSourcesDirectory, modSource))) return;

            var result = ModPacker.Pack(modSource);
            if (result)
            {
                Debug.Log($"[EDITOR][MOD SYSTEM] Mod <color=orange>\"{modSource}\"</color> successfully packed");
            }
            else
            {
                Debug.LogError($"[EDITOR][MOD SYSTEM] Mod <color=orange>\"{modSource}\"</color> is not packed due at error");
            }
        }

        [FoldoutGroup("MOD CONTROL"), PropertyOrder(-1)]
        [Button(ButtonSizes.Medium)]
        public void UnpackMod(string modFile)
        {
            if (string.IsNullOrEmpty(modFile)) return;
            
            if (!File.Exists(Path.Combine(ModSystemConfig.ModDirectory, modFile))) return;

            ModPacker.Unpack(modFile);
        }

        [ContextMenu("Clear Loaded Mods")]
        public void ClearLoadedMods()
        {
            Clear();
        }
#endif
    }
}