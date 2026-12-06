
using UnityEngine;

[CreateAssetMenu(
    fileName = "PutLeftArm",
    menuName = "Interactions/Put Left Arm"
)]
public class PutLeftArm: Interaction
{
    [Header("Left Arm")]
    [SerializeField] private string _leftArmObjectName = "left arm";

    public override void Execute(GameObject target, Inventory inventory)
    {
        if (target == null || inventory == null)
            return;

        Transform parent = target.transform.parent;

        if (parent == null)
        {
            Debug.LogWarning("У объекта взаимодействия нет родителя!");
            return;
        }

        Transform leftArm = parent.Find(_leftArmObjectName);

        if (leftArm == null)
        {
            Debug.LogWarning($"Объект {_leftArmObjectName} не найден!");
            return;
        }

        leftArm.gameObject.SetActive(true);

        inventory.RemoveSelectedItem();
    }
}
