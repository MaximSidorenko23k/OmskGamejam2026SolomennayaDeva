
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Stamina _playerStamina;

    [Header("Stamina UI")]
    [SerializeField] private Image _staminaSlider;

    [Header("Enemy Warning")]
    [SerializeField] private Transform _enemy;
    [SerializeField] private Transform _player;

    [SerializeField] private Image _frostOverlay;

    [SerializeField] private float _warningDistance = 15f;
    [SerializeField] private float _criticalDistance = 3f;

    [SerializeField, Range(0f, 1f)]
    private float _maxFrostAlpha = 0.8f;

    [Header("Message")]
    [SerializeField] private TMP_Text _messageText;

    [Header("Interaction UI")]
    [SerializeField] private GameObject _interactionPanel;
    [SerializeField] private TMP_Text _interactionText;
    [SerializeField] private Image _interactionIcon;

    [Header("Note UI")]
    [SerializeField] private GameObject _notePanel;
    [SerializeField] private TMP_Text _noteText;

    private Coroutine _messageCoroutine;

    private bool _isNoteOpen;

    private void Start()
    {
        InitializeUI();
    }

    private void Update()
    {
        // Если записка открыта, проверяем только Escape
        if (_isNoteOpen)
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseNote();
            }

            return;
        }

        UpdateStamina();
        UpdateEnemyWarning();
    }

    private void InitializeUI()
    {
        if (_staminaSlider != null)
            _staminaSlider.fillAmount = 1f;

        if (_messageText != null)
            _messageText.gameObject.SetActive(false);

        if (_interactionPanel != null)
            _interactionPanel.SetActive(false);

        if (_notePanel != null)
            _notePanel.SetActive(false);

        if (_frostOverlay != null)
            SetFrostMagnitude(0f);
    }

    private void UpdateStamina()
    {
        if (_playerStamina == null || _staminaSlider == null)
            return;

        _staminaSlider.fillAmount =
            _playerStamina.GetStaminaNormalized();
    }

    private void UpdateEnemyWarning()
    {
        if (_frostOverlay == null ||
            _enemy == null ||
            _player == null)
            return;

        float distance = Vector3.Distance(
            _player.position,
            _enemy.position
        );

        float intensity = 1f - Mathf.InverseLerp(
            _criticalDistance,
            _warningDistance,
            distance
        );

        intensity = Mathf.Clamp01(intensity);

        float targetAlpha = intensity * _maxFrostAlpha;

        SetFrostMagnitude(targetAlpha);
    }

    private void SetFrostMagnitude(float alpha)
    {
        Color color = _frostOverlay.color;
        color.a = alpha;
        _frostOverlay.color = color;
    }

    public void ShowText(string message, float duration = 3f)
    {
        if (_messageText == null)
            return;

        if (_messageCoroutine != null)
            StopCoroutine(_messageCoroutine);

        _messageText.gameObject.SetActive(true);
        _messageText.text = message;

        if (duration > 0f)
        {
            _messageCoroutine = StartCoroutine(
                HideMessageAfterDelay(duration)
            );
        }
    }

    private IEnumerator HideMessageAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);

        _messageText.gameObject.SetActive(false);
        _messageCoroutine = null;
    }

    public void HideText()
    {
        if (_messageCoroutine != null)
        {
            StopCoroutine(_messageCoroutine);
            _messageCoroutine = null;
        }

        if (_messageText != null)
            _messageText.gameObject.SetActive(false);
    }

    public void ShowInteractionPrompt(string text = "Подобрать")
    {
        if (_interactionPanel == null)
            return;

        _interactionPanel.SetActive(true);

        if (_interactionText != null)
            _interactionText.text = text;

        if (_interactionIcon != null)
            _interactionIcon.enabled = true;
    }

    public void HideInteractionPrompt()
    {
        if (_interactionPanel != null)
            _interactionPanel.SetActive(false);
    }

    // Открытие записки
    public void ShowNote(string text)
    {
        if (_notePanel == null || _noteText == null)
            return;

        _noteText.text = text;
        _notePanel.SetActive(true);

        _isNoteOpen = true;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ShowText("Для закрытия записки нажмите Esc");
    }

    // Закрытие записки по Escape
    public void CloseNote()
    {
        if (!_isNoteOpen)
            return;

        _notePanel.SetActive(false);

        _isNoteOpen = false;

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ShowText("");
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
