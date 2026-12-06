
using UnityEngine;

public class Stamina : MonoBehaviour
{
    [Header("Stamina")]
    [SerializeField] private float _maxStamina = 100f;

    [SerializeField] private float _drainRate = 25f;

    [SerializeField] private float _recoveryRate = 20f;

    [SerializeField, Range(0f, 1f)]
    private float _recoveryThreshold = 0.4f;

    private float _currentStamina;

    private bool _canRun = true;

    public float CurrentStamina => _currentStamina;

    public float MaxStamina => _maxStamina;

    public bool CanRun => _canRun && _currentStamina > 0f;

    private void Awake()
    {
        _currentStamina = _maxStamina;
    }

    public bool UseStamina()
    {
        if (!CanRun)
            return false;

        _currentStamina -= _drainRate * Time.deltaTime;

        _currentStamina = Mathf.Max(0f, _currentStamina);

        if (_currentStamina <= 0f)
        {
            _canRun = false;
            return false;
        }

        return true;
    }

    public void RecoverStamina()
    {
        _currentStamina += _recoveryRate * Time.deltaTime;

        _currentStamina = Mathf.Min(_currentStamina, _maxStamina);

        if (!_canRun &&
            _currentStamina >= _maxStamina * _recoveryThreshold)
        {
            _canRun = true;
        }
    }

    public float GetStaminaNormalized()
    {
        return _currentStamina / _maxStamina;
    }
}
