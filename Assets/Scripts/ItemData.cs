using UnityEngine;

public enum ItemKind { Cabbage, Repair }

[CreateAssetMenu(menuName = "Cabbage Rescue/Item")]
public sealed class ItemData : ScriptableObject
{
    [SerializeField] private string displayName = "Капуста";
    [SerializeField] private ItemKind kind;
    [SerializeField, Min(1)] private int amount = 1;
    public string DisplayName => displayName;
    public ItemKind Kind => kind;
    public int Amount => Mathf.Max(1, amount);

    public void Configure(string itemName, ItemKind itemKind, int itemAmount)
    {
        displayName = itemName;
        kind = itemKind;
        amount = Mathf.Max(1, itemAmount);
    }
}
