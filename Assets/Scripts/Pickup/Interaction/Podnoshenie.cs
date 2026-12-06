
using UnityEngine;

[CreateAssetMenu(
    fileName = "Podnoshenie",
    menuName = "Interactions/Podnoshenie"
)]
public class Podnoshenie : Interaction
{
    [Header("Settings")]
    [SerializeField] private string objectToActivateName;

    public override void Execute(GameObject target, Inventory inventory)
    {
        // Получаем PodnosheniaManager
        PodnosheniaManager manager = target.GetComponent<PodnosheniaManager>();

        if (manager != null)
        {
            manager.Podnos();
        }
        else
        {
            Debug.LogError("PodnosheniaManager не найден!");
        }

        // Ищем объект среди siblings
        Transform parent = target.transform.parent;

        if (parent == null)
        {
            Debug.LogError("У объекта нет родителя!");
            return;
        }

        Transform targetToActivate = parent.Find(objectToActivateName);

        if (targetToActivate != null)
        {
            targetToActivate.gameObject.SetActive(true);
            inventory.RemoveSelectedItem();
        }
        else
        {
            Debug.LogError(
                $"Объект {objectToActivateName} не найден среди siblings!"
            );
        }
    }
}
