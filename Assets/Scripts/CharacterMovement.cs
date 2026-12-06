
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterMovement : MonoBehaviour
{
    private CharacterController _controller;

    [Header("Gravity")]
    [SerializeField] private float _gravity = -20f;
    [SerializeField] private float _groundedGravity = -2f;
    [SerializeField] private float _terminalVelocity = -50f;

    private float _verticalVelocity;

    public bool IsGrounded => _controller.isGrounded;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public void Move(Vector3 direction, float speed)
    {
        // Убираем вертикальную составляющую направления
        direction.y = 0f;
        direction = Vector3.ClampMagnitude(direction, 1f);

        // Проверяем землю непосредственно перед движением
        if (_controller.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = _groundedGravity;
        }

        // Применяем гравитацию
        _verticalVelocity += _gravity * Time.deltaTime;

        // Ограничиваем скорость падения
        _verticalVelocity = Mathf.Max(
            _verticalVelocity,
            _terminalVelocity
        );

        // Горизонтальное движение
        Vector3 movement = direction * speed;

        // Вертикальное движение
        movement.y = _verticalVelocity;

        // Перемещение персонажа
        CollisionFlags flags = _controller.Move(
            movement * Time.deltaTime
        );

        // Если ударились о потолок
        if ((flags & CollisionFlags.Above) != 0 &&
            _verticalVelocity > 0f)
        {
            _verticalVelocity = 0f;
        }
    }
}
