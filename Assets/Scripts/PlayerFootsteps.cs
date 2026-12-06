
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _footstepSound;

    [Header("Movement")]
    [SerializeField] private float _walkStepInterval = 0.5f;
    [SerializeField] private float _runStepInterval = 0.3f;

    [SerializeField] private float _movementThreshold = 0.1f;

    private float _stepTimer;

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (_audioSource == null || _footstepSound == null)
            return;

        // Проверяем движение игрока
        Vector3 velocity = GetComponent<CharacterController>().velocity;
        velocity.y = 0f;

        bool isMoving = velocity.magnitude > _movementThreshold;

        if (!isMoving)
        {
            _stepTimer = 0f;
            return;
        }

        // Определяем бег
        bool isRunning = Keyboard.current != null &&
                         Keyboard.current.leftShiftKey.isPressed;

        float stepInterval = isRunning
            ? _runStepInterval
            : _walkStepInterval;

        _stepTimer += Time.deltaTime;

        if (_stepTimer >= stepInterval)
        {
            _audioSource.PlayOneShot(_footstepSound);
            _stepTimer = 0f;
        }
    }
}
