using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text quantityText;

    public void Setup(InventorySlot slot)
    {
        if (slot == null || slot.itemData == null)
            return;

        if (itemIcon != null)
            itemIcon.sprite = slot.itemData.icon;

        if (itemNameText != null)
            itemNameText.text = slot.itemData.itemName;
        UpdateQuantity(slot.quantity);
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantityText != null)
            quantityText.text = quantity.ToString();
    }
}