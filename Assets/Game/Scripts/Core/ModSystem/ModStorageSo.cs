using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Core.ModSystem
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = "Anow/Mod System/Mod Storage", fileName = "ModStorage", order = 51)]
    public class ModStorageSo : ScriptableObject
    {
        [field: Title("General")]
        [field: SerializeField] 
        public List<Mod> BuiltinMods { get; private set; } = new();
        [field: ShowInInspector, ReadOnly, HideInEditorMode, PropertySpace] 
        public List<Mod> LoadedMods { get; private set; } = new();

        [Title("All mods")]
        [ShowInInspector, ReadOnly, PropertySpace(SpaceBefore = 6), ShowIf("@BuiltinMods.Count > 0 || LoadedMods.Count > 0")]
        public List<Mod> Mods => BuiltinMods.Concat(LoadedMods).ToList();

        public int ModCount => Mods.Count;

        public Mod GetMod(string id)
        {
            return Mods.Find(mod => string.Equals(mod.Id, id, StringComparison.CurrentCultureIgnoreCase));
        }

        public void AddMod(Mod mod)
        {
            if (Mods.Contains(mod) || Mods.Select(m => m.Id).Contains(mod.Id))
            {
                #if SCRIPT_DEBUG
                Debug.LogWarning($"[MOD STORAGE] Unable to add \"{mod.Id}\" mod because a mod with similar ID has already been loaded");
                #endif
                
                return;
            }

            Mods.Add(mod);
        }

        public void RemoveMod(Mod mod)
        {
            if (Mods.Contains(mod) == false) return;
            
            Mods.Remove(mod);
        }

#if UNITY_EDITOR
        [PropertyOrder(-1), PropertySpace(4, 4)]
        [Button("Open Mods Folder", ButtonSizes.Large)]
        public void OpenModsFolder()
        {
            UnityEditor.EditorUtility.RevealInFinder(ModSystemConfig.ModDirectory);
        }
#endif
    }
}