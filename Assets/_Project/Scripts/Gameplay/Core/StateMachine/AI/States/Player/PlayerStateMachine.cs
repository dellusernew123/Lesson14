using System;
using System.Collections.Generic;

namespace _Project.Scripts.Gameplay.Core.StateMachine.AI.States.Player
{
    public class PlayerStateMachine : StateMachine<IUpdatableState>
    {
        public PlayerStateMachine(List<IDisposable> disposables) : base(disposables)
        {
        }

        public PlayerStateMachine() : base(new List<IDisposable>())
        {
        }

        protected override void UpdateLogic(float deltaTime)
        {
            base.UpdateLogic(deltaTime);

            CurrentState.Update(deltaTime);
        }
    }
}