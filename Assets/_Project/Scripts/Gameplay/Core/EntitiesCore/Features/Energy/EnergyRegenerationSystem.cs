using System;
using _Project.Scripts.Gameplay.Core.ReactiveVariable;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Core.EntitiesCore.Features.Energy
{
    public class EnergyRegenerationSystem : IInitializableSystem, IUpdatableSystem
    {
        private IDisposable _requestDisposable;
        
        private ReactiveVariable<float> _energy;
        private ReactiveVariable<float> _maxEnergy;
        
        private ReactiveVariable<float> _energyRegenerationTime;
        private float _currentTime;

        public void OnInit(Entity entity)
        {
            _energy = entity.Energy;
            _maxEnergy = entity.MaxEnergy;
            
            _energyRegenerationTime = entity.EnergyRegenerationTime;
            _currentTime = _energyRegenerationTime.Value;
        }

        public void OnUpdate(float deltaTime)
        {
            _currentTime -= deltaTime;

            if (_currentTime <= 0)
            {
                _energy.Value = Mathf.Min(_energy.Value + _maxEnergy.Value * 0.1f, _maxEnergy.Value);
                Debug.Log(_energy.Value);
                _currentTime = _energyRegenerationTime.Value;
            }
        }
    }
}