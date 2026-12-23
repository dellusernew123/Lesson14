namespace _Project.Scripts.Gameplay.Core.StateMachine
{
    public interface IUpdatableState : IState
    {
        void Update(float deltaTime);
    }
}