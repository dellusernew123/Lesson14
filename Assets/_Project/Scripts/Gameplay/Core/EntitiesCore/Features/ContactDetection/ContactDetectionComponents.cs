using _Project.Scripts.Gameplay.Core.ReactiveVariable;

namespace _Project.Scripts.Gameplay.Core.EntitiesCore.Features.ContactDetection
{
    public class DetectContactsRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }
}