namespace SwtorCharBuilder.Models;

public class Character
{
    public string Name { get; set; } = string.Empty;
    public Species? Species { get; set; }
    public CharacterClass? CharacterClass { get; set; }
    public AdvancedClass? AdvancedClass { get; set; }
    public Discipline? Discipline { get; set; }
    public Dictionary<string, EquipmentItem?> Equipment { get; set; } = new();
}
