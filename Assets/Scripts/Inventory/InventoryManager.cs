using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int inventoryCapacity = 20;

    [Header("UI")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject itemImage;
    [SerializeField] private Transform itemSpace;

    [Header("Test Items")]
    [SerializeField] private ItemData[] testItems;

    private List<InventorySlot> items = new List<InventorySlot>();
    private List<InventoryItemUI> itemUIList = new List<InventoryItemUI>();

    private bool isOpen;

    public IReadOnlyList<InventorySlot> Items => items;

    private void Start()
    {
        inventoryPanel.SetActive(false);
        isOpen = false;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
            ToggleInventory();

        if (Keyboard.current.eKey.wasPressedThisFrame)
            AddRandomTestItem();

        if (Keyboard.current.tKey.wasPressedThisFrame)
            RemoveRandomItem();
    }
    private void AddRandomTestItem()
    {
        if (testItems == null || testItems.Length == 0)
            return;

        ItemData randomItem = testItems[Random.Range(0, testItems.Length)];
        AddItem(randomItem, 1);
    }
    private void RemoveRandomItem()
    {
        if (items.Count == 0)
            return;

        ItemData randomItem = items[Random.Range(0, items.Count)].itemData;
        RemoveItem(randomItem, 1);
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;
        inventoryPanel.SetActive(isOpen);
    }

    public void AddItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
            return;

        for (int i = 0; i < items.Count; i++)
        {
            InventorySlot slot = items[i];

            if (slot.itemData != item ||
                slot.quantity >= item.maxStack)
                continue;

            int available = item.maxStack - slot.quantity;
            int addAmount = Mathf.Min(amount, available);

            slot.quantity += addAmount;
            amount -= addAmount;

            itemUIList[i].UpdateQuantity(slot.quantity);

            if (amount <= 0)
                return;
        }

        while (amount > 0 && items.Count < inventoryCapacity)
        {
            int addAmount = Mathf.Min(amount, item.maxStack);

            InventorySlot newSlot = new InventorySlot(item, addAmount);
            items.Add(newSlot);

            GameObject newItem = Instantiate(itemImage, itemSpace);

            InventoryItemUI ui = newItem.GetComponent<InventoryItemUI>();
            ui.Setup(newSlot);

            itemUIList.Add(ui);

            amount -= addAmount;
        }

        if (amount > 0)
            Debug.Log("Inventory Full! Remaining: " + amount);
    }

    public void RemoveItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
            return;

        for (int i = items.Count - 1; i >= 0; i--)
        {
            InventorySlot slot = items[i];

            if (slot.itemData != item)
                continue;

            int removeAmount = Mathf.Min(amount, slot.quantity);

            slot.quantity -= removeAmount;
            amount -= removeAmount;

            if (slot.quantity <= 0)
            {
                Destroy(itemUIList[i].gameObject);

                itemUIList.RemoveAt(i);
                items.RemoveAt(i);
            }
            else
            {
                itemUIList[i].UpdateQuantity(slot.quantity);
            }

            if (amount <= 0)
                break;
        }
    }
}