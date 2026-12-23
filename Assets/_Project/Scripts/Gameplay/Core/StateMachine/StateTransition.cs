using _Project.Scripts.Gameplay.Core.Conditions;

namespace _Project.Scripts.Gameplay.Core.StateMachine
{
    public class StateTransition<TState> where TState : class, IState
    {
        public StateNode<TState> ToState { get; }
        public ICondition Condition { get; }

        public StateTransition(StateNode<TState> toState, ICondition condition)
        {
            ToState = toState;
            Condition = condition;
        }
    }
}