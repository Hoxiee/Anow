using Sirenix.OdinInspector;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.ModSystem.Base
{
    public abstract class BaseGraphicComponent : BaseComponent
    {
        [field: FoldoutGroup("GRAPHIC"), YamlIgnore] 
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: FoldoutGroup("GRAPHIC"), ShowIf("$Icon == null"), YamlMember(Alias = "icon")] 
        [field: SerializeField] public string IconPath { get; private set; }
    }
}