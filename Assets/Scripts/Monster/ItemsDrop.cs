using UnityEngine;

public class ItemsDrop : MonoBehaviour
{
    [System.Serializable]
    public class DropEntry
    {
        public ItemData item;
        [Range(0f, 100f)] public float dropChance = 100f;
        [Min(1)] public int minAmount = 1;
        [Min(1)] public int maxAmount = 1;
    }

    [Header("Drop Table")]
    [SerializeField] private DropEntry[] dropTable;


    public void Drop()
    {
        if (dropTable == null || dropTable.Length == 0)
            return;

        InventoryManager inventory = FindAnyObjectByType<InventoryManager>();

        if (inventory == null)
        {
            Debug.LogWarning("InventoryManager Not Found");
            return;
        }

        int randomIndex = Random.Range(0, dropTable.Length);
        DropEntry entry = dropTable[randomIndex];

        if (entry.item == null)
            return;

        if (Random.Range(0f, 100f) >= entry.dropChance)
            return;

        int min = Mathf.Max(1, entry.minAmount);
        int max = Mathf.Max(min, entry.maxAmount);

        int amount = Random.Range(min, max + 1);

        inventory.AddItem(entry.item, amount);

        Debug.Log($"Dropped {entry.item.itemName} x{amount}");
    }

}