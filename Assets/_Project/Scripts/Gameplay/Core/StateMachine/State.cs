using _Project.Scripts.Gameplay.Core.ReactiveVariable;

namespace _Project.Scripts.Gameplay.Core.StateMachine
{
    public abstract class State : IState
    {
        private ReactiveEvent _entered = new();
        private ReactiveEvent _exited = new();
        
        public IReadonlyEvent Entered => _entered;
        public IReadonlyEvent Exited => _exited;
        
        public virtual void Enter() => _entered.Invoke();
        
        public virtual void Exit() => _exited.Invoke();
    }
}