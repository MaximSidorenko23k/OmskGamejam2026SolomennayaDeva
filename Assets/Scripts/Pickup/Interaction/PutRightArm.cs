
using UnityEngine;

[CreateAssetMenu(
    fileName = "PutRightArm",
    menuName = "Interactions/Put Right Arm"
)]
public class PutRightArm : Interaction
{
    [Header("Right Arm")]
    [SerializeField] private string _rightArmObjectName = "right arm";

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

        Transform rightArm = parent.Find(_rightArmObjectName);

        if (rightArm == null)
        {
            Debug.LogWarning($"Объект {_rightArmObjectName} не найден!");
            return;
        }

        rightArm.gameObject.SetActive(true);

        inventory.RemoveSelectedItem();
    }
}
