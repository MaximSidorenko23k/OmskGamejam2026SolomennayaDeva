
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    private NavMeshAgent _agent;
    private EnemyConfig _config;

    private NavMeshPath _path;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _path = new NavMeshPath();
    }

    public void Initialize(EnemyConfig config)
    {
        if (config == null)
        {
            Debug.LogError("EnemyConfig не назначен!");
            return;
        }

        _config = config;

        _agent.speed = config.maxMoveSpeed;
        _agent.acceleration = config.acceleration;
    }

    public void Follow(Transform target)
    {
        if (target == null ||
            _config == null ||
            !_agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position,
            target.position
        );

        float multiplier = Mathf.InverseLerp(
            _config.nearDistance,
            _config.farDistance,
            distance
        );

        float currentSpeed = Mathf.Lerp(
            _config.minMoveSpeed,
            _config.maxMoveSpeed,
            multiplier
        );

        _agent.speed = currentSpeed;
        _agent.isStopped = false;

        _agent.SetDestination(target.position);
    }

    // Проверка существования полного пути до игрока.
    public bool CanReach(Transform target)
    {
        if (target == null || !_agent.isOnNavMesh)
            return false;

        bool pathFound = _agent.CalculatePath(
            target.position,
            _path
        );

        return pathFound &&
               _path.status == NavMeshPathStatus.PathComplete;
    }

    public bool Teleport(Vector3 position)
    {
        if (!_agent.isOnNavMesh)
            return false;

        _agent.isStopped = true;
        _agent.ResetPath();

        bool success = _agent.Warp(position);

        _agent.isStopped = false;

        return success;
    }
}
