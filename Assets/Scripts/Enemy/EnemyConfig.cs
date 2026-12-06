
using UnityEngine;

[CreateAssetMenu(
    fileName = "EnemyConfig",
    menuName = "Game/Enemy Config"
)]
public class EnemyConfig : ScriptableObject
{
    [Header("Movement")]
    public float maxMoveSpeed = 6f;
    public float acceleration = 8f;

    [Header("Slowdown")]
    public float minMoveSpeed = 2.5f;
    public float nearDistance = 2f;
    public float farDistance = 8f;

    [Header("Repel")]
    public float repelRadius = 120f;
    public int repelAttempts = 30;
    public float repelSampleDistance = 3f;
}
