using _Project.Scripts.Gameplay.Core.ReactiveVariable;

namespace _Project.Scripts.Gameplay.Core.StateMachine
{
    public interface IState
    {
        IReadonlyEvent Entered { get; }
        IReadonlyEvent Exited { get; }

        void Enter();

        void Exit();
    }
}