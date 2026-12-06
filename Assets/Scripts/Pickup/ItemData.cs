
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "Game/Item Data"
)]
public class ItemData : ScriptableObject
{
    [Header("Basic Information")]
    public string itemName = "New Item";

    [Header("Inventory")]
    [Range(1, 3)]
    public int slotSize = 1;

    public Sprite itemIcon;

    [Header("World")]
    public GameObject worldPrefab;

    [Header("Interaction")]
    public string interactionText = "Подобрать";
}
