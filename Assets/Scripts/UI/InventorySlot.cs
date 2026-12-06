
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [Header("Slot UI")]
    [SerializeField] private Image _itemIcon;
    [SerializeField] private GameObject _selectionHighlight;

    public void UpdateSlot(
        Sprite icon,
        bool isOccupied,
        bool isSelected)
    {
        if (_itemIcon != null)
        {
            _itemIcon.sprite = icon;
            _itemIcon.enabled = isOccupied && icon != null;
        }

        if (_selectionHighlight != null)
        {
            _selectionHighlight.SetActive(isSelected);
        }
    }
}
