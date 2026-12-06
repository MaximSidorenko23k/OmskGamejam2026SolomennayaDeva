
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(Stamina))]
public class PlayerController : CharacterStats
{
    [Header("Run")]
    [SerializeField] private float _runSpeed = 7f;

    private CharacterMovement _movement;
    private Stamina _stamina;

    private void Awake()
    {
        _movement = GetComponent<CharacterMovement>();
        _stamina = GetComponent<Stamina>();
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                input.y += 1f;

            if (Keyboard.current.sKey.isPressed)
                input.y -= 1f;

            if (Keyboard.current.dKey.isPressed)
                input.x += 1f;

            if (Keyboard.current.aKey.isPressed)
                input.x -= 1f;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 direction =
            transform.right * input.x +
            transform.forward * input.y;

        bool wantsToRun =
            Keyboard.current != null &&
            (Keyboard.current.leftShiftKey.isPressed ||
             Keyboard.current.rightShiftKey.isPressed);

        bool isMoving = input.sqrMagnitude > 0.01f;

        bool isRunning = false;

        if (wantsToRun && isMoving && _stamina.CanRun)
        {
            isRunning = _stamina.UseStamina();
        }

        if (!isRunning)
        {
            _stamina.RecoverStamina();
        }

        float currentSpeed = isRunning ? _runSpeed : _moveSpeed;

        _movement.Move(direction, currentSpeed);
    }
}
