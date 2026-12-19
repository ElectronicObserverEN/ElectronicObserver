using ElectronicObserver.Avalonia.Controls.EquipmentFilter;
using ElectronicObserver.Avalonia.Controls.ShipFilter;
using ElectronicObserver.Avalonia.Dialogs.EquipmentSelector;
using ElectronicObserver.Avalonia.Dialogs.ShipSelector;
using ElectronicObserver.Avalonia.ExpeditionCalculator;
using ElectronicObserver.Avalonia.QuestTrackerManager2;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Tasks;
using ElectronicObserver.Avalonia.ResourceChart;
using ElectronicObserver.Avalonia.ShipGroup;
using ElectronicObserver.Avalonia.UiBlocker.Resources;
using ElectronicObserver.Avalonia.UseItemViewer;

namespace ElectronicObserver.Avalonia.Translation;

public class TranslationService(string culture)
{
	private string Culture { get; set; } = culture;

	public void NotifyLanguageChanged(string culture)
	{
		if (culture == Culture) return;

		Culture = culture;

		foreach (ILocalizedResources resource in Resources())
		{
			resource.NotifyLanguageChanged();
		}
	}

	public IEnumerable<ILocalizedResources> Resources()
	{
		yield return EquipmentFilterResources.Instance;
		yield return ShipFilterResources.Instance;
		yield return EquipmentSelectorResources.Instance;
		yield return ShipSelectorResources.Instance;
		yield return ExpeditionCalculatorResources.Instance;
		yield return QuestTrackerManagerResources.Instance;
		yield return QuestTracking.Instance;
		yield return ResourceChartResources.Instance;
		yield return ShipGroupResources.Instance;
		yield return ConditionTypeResources.Instance;
		yield return DefaultUiBlockerResources.Instance;
		yield return PositionPresetResources.Instance;
		yield return UiBlockerResources.Instance;
		yield return UiBlockerTriggerResources.Instance;
		yield return UseItemResources.Instance;
	}
}
