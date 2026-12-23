using _Project.Scripts.Gameplay.Core.ReactiveVariable;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Core.EntitiesCore.Features.ContactDetection
{
    public class DetectContactsRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }
}