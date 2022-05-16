using System.IO;
using EasyButtons;
using Game.Scripts.Core.ModSystem;
using UnityEditor;
using UnityEngine;

namespace Game.Scripts._Debug.EditorTools
{
    public class DebugModPacker : MonoBehaviour
    {
#if UNITY_EDITOR
        [Button(Spacing = ButtonSpacing.After | ButtonSpacing.Before)]
        private void OpenModsFolder()
        {
            EditorUtility.RevealInFinder(ModSystemConfig.ModDirectory);
        }
        
        [Button("Pack all mods")]
        private void PackAll()
        {
            ModPacker.PackAllMods();
        }
        
        [Button("Unpack all available mods")]
        private void UnpackAll()
        {
            ModPacker.UnpackAllAvailableMods();
        }
        
        [Button("Pack mod", Spacing = ButtonSpacing.Before)]
        private void PackMod(string modFileName)
        {
            if (ModPacker.Pack(modFileName))
            {
                EditorUtility.RevealInFinder(Path.Combine(ModSystemConfig.ModDirectory, modFileName));
            }
            else
            {
                Debug.LogError($"Mod <color=orange>{modFileName}</color> not contain in Source folder");
            }
        }
        
        [Button("Unpack mod", Spacing = ButtonSpacing.After)]
        private void UnpackMod(string modFileName)
        {
            if (ModPacker.Unpack(modFileName))
            {
                EditorUtility.RevealInFinder(Path.Combine(ModSystemConfig.ModUnpackedDirectory, modFileName));
            }
            else
            {
                Debug.LogError($"Mod <color=orange>{modFileName}</color> not contain in Mods folder");
            }
        }
#endif
    }
}
