
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _interactionDistance = 3f;
    [SerializeField] private Camera _playerCamera;
    [SerializeField] private Inventory _inventory;

    [Header("UI")]
    [SerializeField] private GameObject _interactionPanel;
    [SerializeField] private TMP_Text _interactionText;

    private readonly List<IInteractable> _currentInteractables =
        new List<IInteractable>();

    private void Update()
    {
        FindInteractable();

        if (_currentInteractables.Count > 0 &&
            Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            // Выполняем все доступные взаимодействия
            foreach (IInteractable interactable in _currentInteractables)
            {
                if (interactable.CanInteract(_inventory))
                    interactable.Interact(_inventory);
            }

            // Обновляем UI после взаимодействия
            FindInteractable();
        }
    }

    private void FindInteractable()
    {
        _currentInteractables.Clear();

        if (_playerCamera == null)
        {
            UpdateUI();
            return;
        }

        Ray ray = new Ray(
            _playerCamera.transform.position,
            _playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            _interactionDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide))
        {
            IInteractable[] interactables =
                hit.collider.GetComponentsInParent<IInteractable>();

            foreach (IInteractable interactable in interactables)
            {
                if (interactable.CanInteract(_inventory))
                    _currentInteractables.Add(interactable);
            }
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        bool canInteract = _currentInteractables.Count > 0;

        if (_interactionPanel != null)
            _interactionPanel.SetActive(canInteract);

        if (_interactionText != null)
        {
            if (canInteract)
                _interactionText.text =
                    _currentInteractables[0].InteractionText;
            else
                _interactionText.text = "";
        }
    }
}
