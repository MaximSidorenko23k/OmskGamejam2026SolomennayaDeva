
using UnityEngine;

[CreateAssetMenu(fileName = "NewNote", menuName = "Interactions/Read Note")]
public class ReadNote : Interaction
{
    [Header("Note Content")]
    [TextArea(5, 15)]
    [SerializeField] private string _noteText;

    public override void Execute(GameObject target, Inventory inventory)
    {
        UIManager uiManager = FindFirstObjectByType<UIManager>();

        if (uiManager != null)
        {
            uiManager.ShowNote(_noteText);
        }
    }
}
