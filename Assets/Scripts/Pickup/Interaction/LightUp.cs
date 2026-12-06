
using UnityEngine;

[CreateAssetMenu(
    fileName = "LightUp",
    menuName = "Interaction Actions/Light Up"
)]
public class LightUp : Interaction
{
    [SerializeField] private string _fireObjectName = "Fire_PSys";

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

        Transform fire = parent.Find(_fireObjectName);

        if (fire == null)
        {
            Debug.LogWarning($"Объект {_fireObjectName} не найден!");
            return;
        }

        fire.gameObject.SetActive(true);

        EnemyController enemy = Object.FindFirstObjectByType<EnemyController>();

        if (enemy != null)
        {
            enemy.Stun();
        }

        Destroy(parent.Find("default").GetComponent<ItemRequiredInteraction>());
        inventory.RemoveSelectedItem();
    }
}
