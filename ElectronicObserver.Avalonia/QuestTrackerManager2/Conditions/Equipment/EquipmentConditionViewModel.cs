using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ElectronicObserver.Avalonia.Dialogs;
using ElectronicObserver.Avalonia.Dialogs.EquipmentSelector;
using ElectronicObserver.Core.Types;
using ElectronicObserver.Core.Types.Data;

namespace ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.Equipment;

public sealed partial class EquipmentConditionViewModel : ConditionViewModel
{
	private IKCDatabase KcDatabase { get; }
	private ConditionDisplayerService ConditionDisplayerService { get; }
	private DialogServiceBase DialogService { get; }
	private EquipmentSelectorFactory EquipmentSelectorFactory { get; }
	private EquipmentSelectorViewModel EquipmentSelectorViewModel => EquipmentSelectorFactory.QuestTrackerManager;
	public override EquipmentCondition Model { get; }

	public IEquipmentDataMaster? Equipment
	{
		get => KcDatabase.MasterEquipments[(int)Model.EquipmentId];
		set
		{
			if (value is null) return;

			Model.EquipmentId = value.EquipmentId;
			OnPropertyChanged();
			RaiseConditionChanged();
		}
	}

	public List<int> Levels { get; } = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
	public List<int> AircraftLevels { get; } = [0, 1, 2, 3, 4, 5, 6, 7];

	[ObservableProperty] public partial int Level { get; set; }
	[ObservableProperty] public partial int AircraftLevel { get; set; }

	public override string Display => ConditionDisplayerService.ToDisplay(this);

	public EquipmentConditionViewModel(
		IKCDatabase kcDatabase,
		ConditionDisplayerService conditionDisplayerService,
		DialogServiceBase dialogService,
		EquipmentSelectorFactory equipmentSelectorFactory,
		EquipmentCondition model)
	{
		KcDatabase = kcDatabase;
		ConditionDisplayerService = conditionDisplayerService;
		DialogService = dialogService;
		EquipmentSelectorFactory = equipmentSelectorFactory;
		Model = model;

		Level = Model.Level;
		AircraftLevel = Model.AircraftLevel;

		ConditionChanged += RaiseDisplayChanged;
	}

	partial void OnLevelChanged(int value)
	{
		Model.Level = value;
		RaiseConditionChanged();
	}

	partial void OnAircraftLevelChanged(int value)
	{
		Model.AircraftLevel = value;
		RaiseConditionChanged();
	}

	[RelayCommand]
	private async Task AddEquipment()
	{
		await DialogService.ShowDialogAsync(EquipmentSelectorViewModel);

		if (EquipmentSelectorViewModel.SelectedEquipment is null) return;

		Equipment = EquipmentSelectorViewModel.SelectedEquipment.MasterEquipment;
	}
}
