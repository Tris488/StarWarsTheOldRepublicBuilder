using SwtorCharBuilder.Models;

namespace SwtorCharBuilder.Services;

public interface IDataService
{
    IReadOnlyList<Species> LoadSpecies();
    IReadOnlyList<CharacterClass> LoadClasses();
    IReadOnlyList<EquipmentItem> LoadEquipment();
}
