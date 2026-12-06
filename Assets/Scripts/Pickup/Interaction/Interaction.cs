
using UnityEngine;

public abstract class Interaction : ScriptableObject
{
    [Header("Interaction Prompt")]
    [SerializeField] private string _interactionText = "Использовать";
    public string InteractionText => _interactionText;
    public abstract void Execute(GameObject target, Inventory inventory);
}
