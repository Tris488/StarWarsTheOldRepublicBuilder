using System.IO;
using System.Text.Json;
using SwtorCharBuilder.Models;

namespace SwtorCharBuilder.Services;

public class DataService : IDataService
{
    private readonly string _dataFolder;
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public DataService(string? dataFolder = null)
    {
        _dataFolder = dataFolder ?? Path.Combine(AppContext.BaseDirectory, "Data");
    }

    public IReadOnlyList<Species> LoadSpecies()
    {
        var json = File.ReadAllText(Path.Combine(_dataFolder, "species.json"));
        var wrapper = JsonSerializer.Deserialize<SpeciesWrapper>(json, _options);
        return wrapper?.Species ?? new List<Species>();
    }

    public IReadOnlyList<CharacterClass> LoadClasses()
    {
        var json = File.ReadAllText(Path.Combine(_dataFolder, "classes.json"));
        var wrapper = JsonSerializer.Deserialize<ClassesWrapper>(json, _options);
        return wrapper?.Classes ?? new List<CharacterClass>();
    }

    public IReadOnlyList<EquipmentItem> LoadEquipment()
    {
        var json = File.ReadAllText(Path.Combine(_dataFolder, "equipment.json"));
        var wrapper = JsonSerializer.Deserialize<EquipmentWrapper>(json, _options);
        return wrapper?.Equipment ?? new List<EquipmentItem>();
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
