using _Project.Scripts.Gameplay.Core.EntitiesCore;
using _Project.Scripts.Gameplay.Core.StateMachine.AI.States.Player;

namespace _Project.Scripts.Gameplay.Core.StateMachine.AI
{
    public class BrainsFactory
    {
        public BrainsFactory()
        {
        }

        public PlayerStateMachine CreatePlayerStateMachine(Entity entity)
        {
            RandomTeleportationState randomTeleportationState = new RandomTeleportationState(entity, 5);
            SmartTeleportationState smartTeleportationState = new SmartTeleportationState(entity, 5);
            PlayerStateMachine stateMachine = new();

            stateMachine.AddState(randomTeleportationState);
            stateMachine.AddState(smartTeleportationState);

            return stateMachine;
        }
    }
}