using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Core.ModSystem
{
    [CreateAssetMenu(menuName = "Anow/Mod System/Mod Storage", fileName = "ModStorage", order = 51)]
    public class ModStorageSo : ScriptableObject
    {
        [FoldoutGroup("MODS"), ListDrawerSettings(DraggableItems = false)] 
        [SerializeField] private List<Mod> mods = new();

        public List<Mod> Mods => mods;
        public int ModCount => mods.Count;

        public Mod GetMod(string id)
        {
            return mods.Find(mod => string.Equals(mod.Id, id, StringComparison.CurrentCultureIgnoreCase));
        }

        public void AddMod(Mod mod)
        {
            if (mods.Contains(mod) || mods.Select(m => m.Id).Contains(mod.Id))
            {
                #if SCRIPT_DEBUG
                Debug.LogWarning($"[MOD STORAGE] Unable to add \"{mod.Id}\" mod because a mod with similar ID has already been loaded");
                #endif
                
                return;
            }

            mods.Add(mod);
        }

        public void RemoveMod(Mod mod)
        {
            if (mods.Contains(mod) == false) return;
            
            mods.Remove(mod);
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