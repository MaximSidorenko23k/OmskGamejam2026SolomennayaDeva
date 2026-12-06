
using UnityEngine;
using UnityEngine.AI;

public class EnemyRepel : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private EnemyConfig config;
    [SerializeField] private EnemyMovement movement;

    public void SetPlayer(Transform target)
    {
        player = target;
    }

    public void Repel()
    {
        TryRepel();
    }

    public bool TryRepel()
    {
        if (player == null ||
            config == null ||
            movement == null)
        {
            Debug.LogWarning("EnemyRepel: отсутствуют ссылки!");
            return false;
        }

        NavMeshPath path = new NavMeshPath();

        for (int i = 0; i < config.repelAttempts; i++)
        {
            Vector2 randomCircle =
                Random.insideUnitCircle * config.repelRadius;

            Vector3 randomPosition = player.position +
                new Vector3(randomCircle.x, 0f, randomCircle.y);

            if (!NavMesh.SamplePosition(
                randomPosition,
                out NavMeshHit hit,
                config.repelSampleDistance,
                NavMesh.AllAreas))
            {
                continue;
            }

            bool pathFound = NavMesh.CalculatePath(
                hit.position,
                player.position,
                NavMesh.AllAreas,
                path
            );

            if (!pathFound ||
                path.status != NavMeshPathStatus.PathComplete)
            {
                continue;
            }

            if (movement.Teleport(hit.position))
            {
                Debug.Log("Противник успешно телепортирован!");
                return true;
            }
        }

        Debug.LogWarning(
            "Не удалось найти точку с полным маршрутом до игрока!"
        );

        return false;
    }
}
