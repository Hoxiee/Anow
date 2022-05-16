using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Core.ModSystem
{
    [CreateAssetMenu(menuName = "Anow/Mod System/Mod Storage", fileName = "ModStorage", order = 51)]
    public class ModStorageSo : ScriptableObject
    {
        [Foldout("MODS", false)] [SerializeField] private List<Mod> mods = new();

        public List<Mod> Mods => mods;
        public int ModCount => mods.Count;

        public Mod GetMod(string id)
        {
            return mods.Find(mod => string.Equals(mod.Id, id, StringComparison.CurrentCultureIgnoreCase));
        }

        public void AddMod(Mod mod)
        {
            if (mods.Contains(mod)) return;
            
            mods.Add(mod);
        }

        public void RemoveMod(Mod mod)
        {
            if (mods.Contains(mod) == false) return;
            
            mods.Remove(mod);
        }
    }
}