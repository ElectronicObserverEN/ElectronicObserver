using CommunityToolkit.Mvvm.ComponentModel;

namespace ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.EquipmentPosition;

public sealed partial class EquipmentPositionViewModel : ObservableObject
{
	[ObservableProperty] public partial bool IsChecked { get; set; }
	public int Position { get; init; }
}
