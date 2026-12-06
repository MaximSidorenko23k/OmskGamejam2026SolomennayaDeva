
using UnityEngine;

public abstract class CharacterStats : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] protected float _moveSpeed = 4f;

    public float MoveSpeed => _moveSpeed;

    public virtual void SetMoveSpeed(float value)
    {
        _moveSpeed = Mathf.Max(0f, value);
    }
}
