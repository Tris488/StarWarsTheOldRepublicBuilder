using System.Collections.ObjectModel;
using SwtorCharBuilder.Models;

namespace SwtorCharBuilder.ViewModels;

public class EquipmentSlotViewModel : ViewModelBase
{
    private EquipmentItem? _selectedItem;

    public EquipmentSlotViewModel(string slotName, IEnumerable<EquipmentItem> allItems)
    {
        SlotName = slotName;
        AvailableItems = new ObservableCollection<EquipmentItem>(
            allItems.Where(i => i.Slot == slotName));
    }

    public string SlotName { get; }

    public ObservableCollection<EquipmentItem> AvailableItems { get; }

    public EquipmentItem? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }
}
