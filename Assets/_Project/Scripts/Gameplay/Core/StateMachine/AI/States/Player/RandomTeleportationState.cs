using _Project.Scripts.Gameplay.Core.EntitiesCore;

namespace _Project.Scripts.Gameplay.Core.StateMachine.AI.States.Player
{
    public class RandomTeleportationState : State, IUpdatableState
    {
        private Entity _entity;

        private float _cooldownBetweenTeleportationRequests;
        private float _currentTime;

        public RandomTeleportationState
        (
            Entity entity,
            float cooldownBetweenTeleportationRequests
        )
        {
            _entity = entity;
            _cooldownBetweenTeleportationRequests = cooldownBetweenTeleportationRequests;
        }

        public override void Enter()
        {
            base.Enter();

            _entity.MakeTeleportationRequest.Invoke();
        }

        public override void Exit()
        {
            base.Exit();
        }

        public void Update(float deltaTime)
        {
            _currentTime += deltaTime;

            if (_currentTime >= _cooldownBetweenTeleportationRequests)
            {
                _entity.MakeTeleportationRequest.Invoke();
                _currentTime = 0f;
            }
        }
    }
}