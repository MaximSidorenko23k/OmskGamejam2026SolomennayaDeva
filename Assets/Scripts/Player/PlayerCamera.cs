
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Transform _cameraTransform;

    [Header("Mouse Settings")]
    [SerializeField] private float _sensitivity = 0.15f;
    [SerializeField] private float _minVerticalAngle = -85f;
    [SerializeField] private float _maxVerticalAngle = 85f;

    private float _verticalRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleCameraRotation();
    }

    private void HandleCameraRotation()
    {
        if (Mouse.current == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * _sensitivity;
        float mouseY = mouseDelta.y * _sensitivity;

        // Вращение тела персонажа по горизонтали
        transform.Rotate(Vector3.up * mouseX);

        // Вращение камеры по вертикали
        _verticalRotation -= mouseY;

        _verticalRotation = Mathf.Clamp(
            _verticalRotation,
            _minVerticalAngle,
            _maxVerticalAngle
        );

        _cameraTransform.localRotation =
            Quaternion.Euler(_verticalRotation, 0f, 0f);
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
