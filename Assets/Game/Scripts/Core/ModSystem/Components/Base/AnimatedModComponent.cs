using System.Collections.Generic;
using Game.Scripts.Components.General.Animator;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Core.ModSystem.Components.Base
{
    public class AnimatedModComponent : BasicModComponent
    {
        [FoldoutGroup("DATA")]
        [field: SerializeField]
        public Dictionary<string, PxAnimation> Animations { get; protected set; }
        
        protected override bool OnInit()
        {
            if (!base.OnInit()) return false;
            
            

            return true;
        }
    }
}