
using UnityEngine;

public interface IInteractable
{
    string InteractionText { get; }
    bool CanInteract(Inventory inventory);
    void Interact(Inventory inventory);
}
