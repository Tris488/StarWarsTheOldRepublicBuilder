namespace SwtorCharBuilder.Models;

public class CharacterClass
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Faction { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string WeaponType { get; set; } = string.Empty;
    public string PrimaryStat { get; set; } = string.Empty;
    public string LegacyPrimaryStat { get; set; } = string.Empty;
    public string MirrorClass { get; set; } = string.Empty;
    public List<string> DefaultSpecies { get; set; } = new();
    public List<AdvancedClass> AdvancedClasses { get; set; } = new();

    public override string ToString() => Name;
}

public class AdvancedClass
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Discipline> Disciplines { get; set; } = new();

    public override string ToString() => Name;
}

public class Discipline
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public override string ToString() => Name;
}
