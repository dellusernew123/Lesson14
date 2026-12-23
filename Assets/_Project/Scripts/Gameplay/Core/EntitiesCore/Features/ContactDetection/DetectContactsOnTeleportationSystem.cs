using System;
using _Project.Scripts.Gameplay.Core.ReactiveVariable;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Core.EntitiesCore.Features.ContactDetection
{
    public class DetectContactsOnTeleportationSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveEvent _detectContactsRequest;

        private ReactiveEvent<Vector3> _teleportationEvent;
        private IDisposable _teleportationDisposable;

        public void OnInit(Entity entity)
        {
            _detectContactsRequest = entity.DetectContactsRequest;
            _teleportationEvent = entity.MakeTeleportationEvent;
            _teleportationDisposable = _teleportationEvent.Subscribe(OnTeleportation);
        }

        private void OnTeleportation(Vector3 obj)
        {
            _detectContactsRequest.Invoke();
        }

        public void OnDispose()
        {
            _teleportationDisposable?.Dispose();
        }
    }
}