namespace SwtorCharBuilder.Models;

public class Species
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> DefaultClasses { get; set; } = new();

    public override string ToString() => Name;
}
