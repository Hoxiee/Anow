using Game.Scripts.Core.ModSystem.Components.Base;

namespace Game.Scripts.Core.ModSystem.Components
{
    public sealed class EnemyComponent : AnimatedModComponent
    {
        protected override bool OnInit()
        {
            if (!base.OnInit()) return false;

            
            
            return true;
        }
    }
}