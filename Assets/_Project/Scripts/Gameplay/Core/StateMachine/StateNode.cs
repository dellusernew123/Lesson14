using System.Collections.Generic;

namespace _Project.Scripts.Gameplay.Core.StateMachine
{
    public class StateNode<TState> where TState : class, IState
    {
        private List<StateTransition<TState>> _transitions = new();

        public TState State { get; }

        public StateNode(TState state)
        {
            State = state;
        }

        public IReadOnlyList<StateTransition<TState>> Transitions => _transitions;

        public void AddTransition(StateTransition<TState> transition) => _transitions.Add(transition);
    }
}