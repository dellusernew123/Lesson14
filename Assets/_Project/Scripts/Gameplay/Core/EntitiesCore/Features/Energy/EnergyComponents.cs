using _Project.Scripts.Gameplay.Core.ReactiveVariable;

namespace _Project.Scripts.Gameplay.Core.EntitiesCore.Features.Energy
{
    public class EnergyCheckRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }
    
    public class Energy : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
    
    public class MaxEnergy : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
    
    public class MinEnergyForTeleportation : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
    
    public class EnergyPriceForTeleportation : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
    
    public class EnergyRegenerationTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}