
using UnityEngine;

public class EnemyStats : CharacterStats
{
    [SerializeField] private EnemyConfig _config;

    public EnemyConfig Config => _config;

    private void Awake()
    {
        ApplyConfig();
    }

    public void ApplyConfig()
    {
        if (_config == null)
            return;

        _moveSpeed = _config.maxMoveSpeed;
    }
}
