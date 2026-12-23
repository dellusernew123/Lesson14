using System;
using _Project.Scripts.Gameplay.Core.Conditions;
using _Project.Scripts.Gameplay.Core.ReactiveVariable;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Core.EntitiesCore.Features.DamageWhenTouched
{
    public class DamageWhenTouchedSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveEvent<float> _damageRequest;
        private ReactiveEvent<float> _damageEvent;

        private ReactiveVariable<float> _health;
        private ICompositeCondition _canApplyDamage;

        private IDisposable _requestDisposable;

        public void OnInit(Entity entity)
        {
            _damageRequest = entity.TakeDamageRequest;
            
            if (entity.HasComponent<TakeDamageRequest>() == false)
                throw new NullReferenceException("DamageRequest is null");
            
            _damageEvent = entity.TakeDamageEvent;

            _health = entity.CurrentHealth;

            _canApplyDamage = entity.CanApplyDamage;
            _requestDisposable = _damageRequest.Subscribe(OnDamageRequest);
        }

        public void OnDispose()
        {
            _requestDisposable.Dispose();
        }

        private void OnDamageRequest(float damage)
        {
            if (damage < 0)
                throw new ArgumentOutOfRangeException(nameof(damage), damage, "Value cannot be negative.");
            
            if (_damageRequest == null)
                throw new NullReferenceException("DamageRequest is null");

            if (_canApplyDamage.Evaluate() == false)
                return;

            float appliedDamage = Mathf.Min(damage, _health.Value);

            _health.Value -= appliedDamage;

            _damageEvent.Invoke(appliedDamage);
            Debug.Log("ApplyDamageSystem OnDamageRequest: " + damage);
        }
    }
}