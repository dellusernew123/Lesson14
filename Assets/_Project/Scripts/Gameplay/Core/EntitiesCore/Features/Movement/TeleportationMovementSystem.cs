using System;
using _Project.Scripts.Gameplay.Core.Conditions;
using _Project.Scripts.Gameplay.Core.ReactiveVariable;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Project.Scripts.Gameplay.Core.EntitiesCore.Features.Movement
{
    public class TeleportationMovementSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveVariable<float> _teleportationRadius;
        
        private ReactiveEvent _energyCheckRequest;
        private IDisposable _requestDisposable;
        
        private ReactiveEvent<Vector3> _teleportationEvent;
        private ICompositeCondition _canMakeTeleportation;

        private GameObject _gameObject;

        public void OnInit(Entity entity)
        {
            _gameObject = entity.GameObjectComponent;
            
            _teleportationEvent = entity.MakeTeleportationEvent;
            _teleportationRadius = entity.TeleportationRadius;
            
            _energyCheckRequest = entity.EnergyCheckRequest;
            _requestDisposable = _energyCheckRequest.Subscribe(OnEnergyCheckRequest);
        }

        private void OnEnergyCheckRequest()
        {
            Vector3 teleportationPosition = new Vector3
            (
                RandomTeleportationPosition(),
                0,
                RandomTeleportationPosition()
            );

            _gameObject.transform.position = teleportationPosition;
            _teleportationEvent.Invoke(teleportationPosition);
        }
        
        public void OnDispose()
        {
            _requestDisposable.Dispose();
        }

        private float RandomTeleportationPosition()
            => Random.Range(-_teleportationRadius.Value, _teleportationRadius.Value);
    }
}