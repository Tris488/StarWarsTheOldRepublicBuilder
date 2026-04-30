using System.IO;
using System.Text.Json;
using SwtorCharBuilder.Models;

namespace SwtorCharBuilder.Data;

public class JsonSeedLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public IReadOnlyList<Species> Species { get; }
    public IReadOnlyList<CharacterClass> Classes { get; }
    public IReadOnlyList<EquipmentItem> Equipment { get; }

    public JsonSeedLoader(string? dataFolder = null)
    {
        var folder = dataFolder ?? Path.Combine(AppContext.BaseDirectory, "Data");
        Species = Read<SpeciesWrapper>(folder, "species.json")?.Species ?? new List<Species>();
        Classes = Read<ClassesWrapper>(folder, "classes.json")?.Classes ?? new List<CharacterClass>();
        Equipment = Read<EquipmentWrapper>(folder, "equipment.json")?.Equipment ?? new List<EquipmentItem>();
    }

    private static T? Read<T>(string folder, string fileName)
    {
        var json = File.ReadAllText(Path.Combine(folder, fileName));
        return JsonSerializer.Deserialize<T>(json, Options);
    }

    private sealed class SpeciesWrapper
    {
        public List<Species> Species { get; set; } = new();
    }

    private sealed class ClassesWrapper
    {
        public List<CharacterClass> Classes { get; set; } = new();
    }

    private sealed class EquipmentWrapper
    {
        public List<EquipmentItem> Equipment { get; set; } = new();
    }
}
