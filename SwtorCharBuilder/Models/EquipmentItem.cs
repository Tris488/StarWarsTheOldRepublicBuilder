namespace SwtorCharBuilder.Models;

public class EquipmentItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slot { get; set; } = string.Empty;
    public string Rarity { get; set; } = string.Empty;
    public int Level { get; set; }
    public int Rating { get; set; }
    public string? WeaponType { get; set; }
    public Dictionary<string, int> Stats { get; set; } = new();

    public override string ToString() => Name;
}
