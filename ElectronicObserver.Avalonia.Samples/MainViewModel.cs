using CommunityToolkit.Mvvm.ComponentModel;
using ElectronicObserver.Avalonia.ExpeditionCalculator;
using ElectronicObserver.Avalonia.QuestTrackerManager2;
using ElectronicObserver.Avalonia.Samples.AntiAirCutInUpdater;
using ElectronicObserver.Avalonia.Samples.ShipGroup;
using ElectronicObserver.Avalonia.UiBlocker;
using ElectronicObserver.Avalonia.UseItemViewer;

namespace ElectronicObserver.Avalonia.Samples;

public class MainViewModel(
	QuestTrackerManager2ViewModel questTrackerManager2,
	UiBlockerManagerViewModel uiBlockerManager,
	UseItemViewerViewModel useItemViewer) : ObservableObject
{
	public ShipGroupSampleViewModel ShipGroup { get; } = new();
	public ExpeditionCalculatorViewModel ExpeditionCalculator { get; } = new();
	public AntiAirCutInUpdaterViewModel AntiAirCutInUpdater { get; } = new();
	public QuestTrackerManager2ViewModel QuestTrackerManager2 { get; } = questTrackerManager2;
	public UiBlockerManagerViewModel UiBlockerManager { get; } = uiBlockerManager;
	public UseItemViewerViewModel UseItemViewer { get; } = useItemViewer;
}
