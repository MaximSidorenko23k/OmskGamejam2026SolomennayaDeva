
using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    [Header("Item Settings")]
    [SerializeField] private ItemData _itemData;

    [SerializeField] private string _interactionText = "Подобрать";

    public ItemData Data => _itemData;

    public string InteractionText => _interactionText;

    public void Initialize(ItemData data)
    {
        _itemData = data;
    }

    public bool CanInteract(Inventory inventory)
    {
        return inventory != null && _itemData != null;
    }

    public void Interact(Inventory inventory)
    {
        if (!CanInteract(inventory))
        {
            Debug.LogWarning(
                $"{gameObject.name}: нет ItemData или Inventory!"
            );
            return;
        }

        if (inventory.TryAddItem(_itemData))
        {
            Debug.Log($"Подобран предмет: {_itemData.itemName}");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Недостаточно места в инвентаре!");
        }
    }
}
