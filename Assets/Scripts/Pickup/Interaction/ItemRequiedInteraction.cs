
using UnityEngine;

public class ItemRequiredInteraction : MonoBehaviour, IInteractable
{
    [Header("Required Item")]
    [SerializeField] private ItemData _requiredItem;

    [Header("Interaction Action")]
    [SerializeField] public Interaction _interaction;

    public string InteractionText =>
        _interaction != null
            ? _interaction.InteractionText
            : string.Empty;

    public bool CanInteract(Inventory inventory)
    {
        if (_interaction == null)
            return false;

        if (_requiredItem == null)
            return true;

        if (inventory == null)
            return false;

        ItemData selectedItem = inventory.GetSelectedItem();

        return selectedItem == _requiredItem;
    }

    public void Interact(Inventory inventory)
    {
        if (!CanInteract(inventory))
            return;

        _interaction.Execute(gameObject, inventory);
    }
}
