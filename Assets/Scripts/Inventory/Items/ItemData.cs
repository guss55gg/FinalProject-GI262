using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "RPG/Item")]
public class ItemData : ScriptableObject
{
    [Header("Item Information")]
    public string itemName;
    public string description;
    public Sprite icon;

    [Header("Item Settings")]
    public int maxStack = 99;
}