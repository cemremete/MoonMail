using UnityEngine;

namespace Moonmail
{
    public readonly struct InteractionContext
    {
        public InteractionContext(GameObject interactor, Transform interactorTransform)
        {
            Interactor = interactor;
            InteractorTransform = interactorTransform;
        }

        public GameObject Interactor { get; }
        public Transform InteractorTransform { get; }
    }
}
