
using UnityEngine;

[CreateAssetMenu(
    fileName = "OpenDoor",
    menuName = "Game/Interactions/Open Door"
)]
public class OpenDoorInteraction : Interaction
{
    public override void Execute(GameObject target, Inventory inventory)
    {
        if (target == null)
            return;

        Animator animator = target.GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogWarning(
                "На объекте двери отсутствует Animator!"
            );
            return;
        }

        animator.SetTrigger("Open");
    }
}
