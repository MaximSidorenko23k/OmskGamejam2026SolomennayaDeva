
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    private class InventoryEntry
    {
        public ItemData Data;

        public InventoryEntry(ItemData data)
        {
            Data = data;
        }
    }

    private const int SLOT_COUNT = 3;

    [Header("References")]
    [SerializeField] private Transform _playerCamera;
    [SerializeField] private InventorySlot[] _slotUI = new InventorySlot[SLOT_COUNT];

    [Header("Drop Settings")]
    [SerializeField] private float _dropDistance = 1.5f;
    [SerializeField] private float _dropForce = 2f;

    private InventoryEntry[] _slots = new InventoryEntry[SLOT_COUNT];
    private int _selectedSlot;

    public int SelectedSlot => _selectedSlot;
    public int SlotCount => SLOT_COUNT;

    private void Start()
    {
        RefreshUI();
    }

    private void Update()
    {
        HandleSlotSelection();
        HandleDropInput();
    }

    // Добавление предмета
    public bool TryAddItem(ItemData data)
    {
        if (data == null)
            return false;

        if (data.worldPrefab == null)
        {
            Debug.LogError($"У предмета {data.itemName} не назначен World Prefab!");
            return false;
        }

        int requiredSlots = Mathf.Clamp(data.slotSize, 1, SLOT_COUNT);
        int freeStartIndex = FindFreeSpace(requiredSlots);

        if (freeStartIndex == -1)
        {
            Debug.Log("Недостаточно свободного места!");
            return false;
        }

        InventoryEntry newEntry = new InventoryEntry(data);

        // Заполняем слоты предметом
        for (int i = 0; i < requiredSlots; i++)
        {
            _slots[freeStartIndex + i] = newEntry;
        }

        // Если текущий выбранный слот занят новым предметом,
        // выбираем первый слот этого предмета
        if (_slots[_selectedSlot] == newEntry)
        {
            _selectedSlot = freeStartIndex;
        }

        RefreshUI();

        Debug.Log($"Добавлен предмет: {data.itemName}");

        return true;
    }

    // Поиск свободного места
    private int FindFreeSpace(int requiredSlots)
    {
        for (int i = 0; i <= SLOT_COUNT - requiredSlots; i++)
        {
            bool isSpaceFree = true;

            for (int j = 0; j < requiredSlots; j++)
            {
                if (_slots[i + j] != null)
                {
                    isSpaceFree = false;
                    break;
                }
            }

            if (isSpaceFree)
                return i;
        }

        return -1;
    }

    // Получение первого слота предмета
    private int GetFirstSlot(InventoryEntry entry)
    {
        if (entry == null)
            return -1;

        for (int i = 0; i < SLOT_COUNT; i++)
        {
            if (_slots[i] == entry)
                return i;
        }

        return -1;
    }

    // Нормализация выбранного слота
    private void NormalizeSelectedSlot()
    {
        _selectedSlot = Mathf.Clamp(_selectedSlot, 0, SLOT_COUNT - 1);

        InventoryEntry entry = _slots[_selectedSlot];

        if (entry == null)
            return;

        int firstSlot = GetFirstSlot(entry);

        if (firstSlot != -1)
            _selectedSlot = firstSlot;
    }

    // Обработка колесика мыши
    private void HandleSlotSelection()
    {
        if (Mouse.current == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll > 0f)
            SelectNextSlot();
        else if (scroll < 0f)
            SelectPreviousSlot();
    }

    public void SelectNextSlot()
    {
        ChangeSelectedSlot(1);
    }

    public void SelectPreviousSlot()
    {
        ChangeSelectedSlot(-1);
    }

    // Переключение без циклического перехода
    private void ChangeSelectedSlot(int direction)
    {
        NormalizeSelectedSlot();

        int nextIndex = _selectedSlot + direction;

        while (nextIndex >= 0 && nextIndex < SLOT_COUNT)
        {
            InventoryEntry entry = _slots[nextIndex];

            // Пустой слот доступен для выбора
            if (entry == null)
            {
                _selectedSlot = nextIndex;
                RefreshUI();
                return;
            }

            int firstSlot = GetFirstSlot(entry);

            // Если это первый слот предмета — выбираем его
            if (nextIndex == firstSlot)
            {
                _selectedSlot = nextIndex;
                RefreshUI();
                return;
            }

            // Если это продолжение предмета,
            // пропускаем все его ячейки
            nextIndex += direction;
        }
    }

    // Выбрасывание предмета по Q
    private void HandleDropInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
            DropSelectedItem();
    }

    public void DropSelectedItem()
    {
        NormalizeSelectedSlot();

        InventoryEntry entry = _slots[_selectedSlot];

        if (entry == null)
            return;

        ItemData data = entry.Data;

        if (data == null || data.worldPrefab == null)
            return;

        Transform dropOrigin = _playerCamera != null
            ? _playerCamera
            : transform;

        Vector3 spawnPosition =
            dropOrigin.position + dropOrigin.forward * _dropDistance;

        GameObject droppedObject = Instantiate(
            data.worldPrefab,
            spawnPosition,
            data.worldPrefab.transform.rotation
        );

        ItemPickup pickup = droppedObject.GetComponent<ItemPickup>();

        if (pickup != null)
        {
            pickup.Initialize(data);
        }
        else
        {
            Debug.LogError($"У префаба {data.itemName} отсутствует ItemPickup!");
        }

        Rigidbody rb = droppedObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(
                dropOrigin.forward * _dropForce + Vector3.up * 1.5f,
                ForceMode.Impulse
            );
        }

        // Освобождаем все ячейки предмета
        for (int i = 0; i < SLOT_COUNT; i++)
        {
            if (_slots[i] == entry)
                _slots[i] = null;
        }

        NormalizeSelectedSlot();
        RefreshUI();

        Debug.Log($"Выброшен предмет: {data.itemName}");
    }

    // Обновление интерфейса
    private void RefreshUI()
    {
        NormalizeSelectedSlot();

        InventoryEntry selectedEntry = _slots[_selectedSlot];

        for (int i = 0; i < SLOT_COUNT; i++)
        {
            if (_slotUI == null ||
                i >= _slotUI.Length ||
                _slotUI[i] == null)
                continue;

            InventoryEntry currentEntry = _slots[i];

            Sprite icon = currentEntry != null
                ? currentEntry.Data.itemIcon
                : null;

            bool isOccupied = currentEntry != null;

            // Все слоты выбранного предмета подсвечиваются
            bool isSelected = selectedEntry != null
                ? currentEntry == selectedEntry
                : i == _selectedSlot;

            _slotUI[i].UpdateSlot(icon, isOccupied, isSelected);
        }
    }

    public ItemData GetSelectedItem()
    {
        NormalizeSelectedSlot();
        return _slots[_selectedSlot]?.Data;
    }


    public void RemoveSelectedItem()
    {
        InventoryEntry selectedEntry = _slots[_selectedSlot];

        if (selectedEntry == null)
            return;

        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] == selectedEntry)
                _slots[i] = null;
        }

        NormalizeSelectedSlot();
        RefreshUI();
    }

}
