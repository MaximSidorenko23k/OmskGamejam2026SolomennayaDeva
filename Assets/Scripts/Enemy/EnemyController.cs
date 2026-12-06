
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EnemyMovement))]
public class EnemyController : MonoBehaviour
{
    [Header("Stun")]
    [SerializeField] private float stunDuration = 30f;

    [Header("Player Detection")]
    [SerializeField] private float deathDistance = 2f;
    [SerializeField] private float deathDelay = 5f;

    private EnemyStats _stats;
    private EnemyMovement _movement;
    private NavMeshAgent _agent;

    private Transform _player;

    private bool _isStunned;
    private bool _isDead;

    private float _playerNearbyTimer;

    private void Awake()
    {
        _stats = GetComponent<EnemyStats>();
        _movement = GetComponent<EnemyMovement>();
        _agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (_stats.Config == null)
        {
            Debug.LogError("EnemyConfig не назначен!");
            enabled = false;
            return;
        }

        _movement.Initialize(_stats.Config);

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogError("Игрок с тегом Player не найден!");
            enabled = false;
            return;
        }

        _player = playerObject.transform;
    }

    private void Update()
    {
        if (_isDead || _player == null)
            return;

        CheckPlayerDistance();

        if (_isStunned)
            return;

        _movement.Follow(_player);
    }

    private void CheckPlayerDistance()
    {
        float distance = Vector3.Distance(
            transform.position,
            _player.position
        );

        if (distance <= deathDistance)
        {
            _playerNearbyTimer += Time.deltaTime;

            if (_playerNearbyTimer >= deathDelay)
            {
                Die();
            }
        }
        else
        {
            // Игрок отошёл — сбрасываем таймер.
            _playerNearbyTimer = 0f;
        }
    }

    public void Stun()
    {
        if (_isStunned || _isDead)
            return;

        StartCoroutine(StunRoutine());
    }

    private IEnumerator StunRoutine()
    {
        _isStunned = true;

        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = true;
            _agent.ResetPath();
        }

        yield return new WaitForSeconds(stunDuration);

        _isStunned = false;

        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = false;
        }
    }

    private void Die()
    {
        if (_isDead)
            return;

        _isDead = true;

        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = true;
            _agent.ResetPath();
        }

        Debug.Log("Игрок погиб! Противник находился рядом слишком долго.");

        // Загрузка начальной сцены через SceneLoader.
        SceneManager.LoadScene(1);
    }
}
