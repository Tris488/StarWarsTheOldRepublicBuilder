using System.Collections.ObjectModel;
using SwtorCharBuilder.Models;
using SwtorCharBuilder.Services;

namespace SwtorCharBuilder.ViewModels;

public class MainViewModel : ViewModelBase
{
    private static readonly string[] SlotOrder =
    {
        "Head", "Chest", "Hands", "Waist", "Legs", "Feet",
        "MainHand", "OffHand",
        "Implant1", "Implant2", "Earpiece",
        "Relic1", "Relic2"
    };

    private readonly IDataService _dataService;
    private readonly IReadOnlyList<EquipmentItem> _allEquipment;

    private string _characterName = string.Empty;
    private Species? _selectedSpecies;
    private CharacterClass? _selectedClass;
    private AdvancedClass? _selectedAdvancedClass;
    private Discipline? _selectedDiscipline;

    public MainViewModel(IDataService dataService)
    {
        _dataService = dataService;

        AllSpecies = new ObservableCollection<Species>(_dataService.LoadSpecies());
        AllClasses = new ObservableCollection<CharacterClass>(_dataService.LoadClasses());
        _allEquipment = _dataService.LoadEquipment();

        AvailableClasses = new ObservableCollection<CharacterClass>(AllClasses);
        AvailableAdvancedClasses = new ObservableCollection<AdvancedClass>();
        AvailableDisciplines = new ObservableCollection<Discipline>();

        EquipmentSlots = new ObservableCollection<EquipmentSlotViewModel>(
            SlotOrder.Select(slot => new EquipmentSlotViewModel(slot, _allEquipment)));

        ResetBuildCommand = new RelayCommand(_ => ResetBuild());
    }

    public ObservableCollection<Species> AllSpecies { get; }
    public ObservableCollection<CharacterClass> AllClasses { get; }
    public ObservableCollection<CharacterClass> AvailableClasses { get; }
    public ObservableCollection<AdvancedClass> AvailableAdvancedClasses { get; }
    public ObservableCollection<Discipline> AvailableDisciplines { get; }
    public ObservableCollection<EquipmentSlotViewModel> EquipmentSlots { get; }

    public RelayCommand ResetBuildCommand { get; }

    public string CharacterName
    {
        get => _characterName;
        set => SetProperty(ref _characterName, value);
    }

    public Species? SelectedSpecies
    {
        get => _selectedSpecies;
        set
        {
            if (SetProperty(ref _selectedSpecies, value))
                FilterClassesForSpecies();
        }
    }

    public CharacterClass? SelectedClass
    {
        get => _selectedClass;
        set
        {
            if (!SetProperty(ref _selectedClass, value))
                return;

            AvailableAdvancedClasses.Clear();
            if (value != null)
            {
                foreach (var ac in value.AdvancedClasses)
                    AvailableAdvancedClasses.Add(ac);
            }
            SelectedAdvancedClass = null;
        }
    }

    public AdvancedClass? SelectedAdvancedClass
    {
        get => _selectedAdvancedClass;
        set
        {
            if (!SetProperty(ref _selectedAdvancedClass, value))
                return;

            AvailableDisciplines.Clear();
            if (value != null)
            {
                foreach (var d in value.Disciplines)
                    AvailableDisciplines.Add(d);
            }
            SelectedDiscipline = null;
        }
    }

    public Discipline? SelectedDiscipline
    {
        get => _selectedDiscipline;
        set => SetProperty(ref _selectedDiscipline, value);
    }

    private void FilterClassesForSpecies()
    {
        AvailableClasses.Clear();

        if (_selectedSpecies == null)
        {
            foreach (var c in AllClasses)
                AvailableClasses.Add(c);
        }
        else
        {
            foreach (var c in AllClasses.Where(c => c.DefaultSpecies.Contains(_selectedSpecies.Id)))
                AvailableClasses.Add(c);
        }

        if (_selectedClass != null && !AvailableClasses.Contains(_selectedClass))
            SelectedClass = null;
    }

    private void ResetBuild()
    {
        CharacterName = string.Empty;
        SelectedSpecies = null;
        SelectedClass = null;
        SelectedAdvancedClass = null;
        SelectedDiscipline = null;

        foreach (var slot in EquipmentSlots)
            slot.SelectedItem = null;
    }
}
