using System;
using _Project.Scripts.Gameplay.Core.ReactiveVariable;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Core.EntitiesCore.Features.Energy
{
    public class EnergySpendingSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveEvent _energyCheckRequest;
        private ReactiveEvent _teleportationRequest;
        private IDisposable _requestDisposable;
        
        private ReactiveVariable<float> _energy;
        private ReactiveVariable<float> _energyPriceForTeleportation;
        private ReactiveVariable<float> _minEnergyForTeleportation;

        public void OnInit(Entity entity)
        {
            _energy = entity.Energy;
            _energyPriceForTeleportation = entity.EnergyPriceForTeleportation;
            _minEnergyForTeleportation = entity.MinEnergyForTeleportation;
            
            _energyCheckRequest = entity.EnergyCheckRequest;
            _teleportationRequest = entity.MakeTeleportationRequest;
            _requestDisposable = _teleportationRequest.Subscribe(OnTeleportationRequest);
        }

        private void OnTeleportationRequest()
        {
            if (_energy.Value < _minEnergyForTeleportation.Value)
                return;

            _energy.Value = Mathf.Max(_energy.Value - _energyPriceForTeleportation.Value, 0);
            
            _energyCheckRequest.Invoke();
        }

        public void OnDispose()
        {
            _requestDisposable.Dispose();
        }
    }
}