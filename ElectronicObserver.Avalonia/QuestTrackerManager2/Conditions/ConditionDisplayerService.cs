using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.Equipment;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.EquipmentPosition;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.Group;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.Not;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.Reference;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.ShipClass;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.ShipCount;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.ShipId;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.ShipLevel;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.ShipNationality;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.ShipPosition;
using ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.ShipType;
using ElectronicObserver.Avalonia.Translation;

namespace ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions;

public sealed class ConditionDisplayerService(DataService dataService)
{
	private ShipClassDisplayConverter ShipClassDisplayConverter { get; } = new() { DataService = dataService };

	public string ToDisplay(ConditionDisplayerViewModel? conditionDisplayer) => conditionDisplayer switch
	{
		GroupConditionViewModel g => string.Join(
			$" {Converters.ToDisplay(g.Operator)} ",
			g.Conditions.Select(ToSubConditionDisplay)),

		NotConditionViewModel n => $"!({ToDisplay(n.Condition)})",
		ShipIdConditionViewModel i => $"{i.Ship?.NameEN} ({Converters.ToDisplay(i.RemodelComparisonType)})",
		ShipTypeConditionViewModel t => Converters.ToDisplay(t.ShipType),
		
		ShipClassConditionViewModel c => ShipClassDisplayConverter.Convert(c.ShipClass),

		ShipPositionConditionViewModel p =>
			$"{ToSubConditionDisplay(p.Condition)} ({string.Join(
				$" {Converters.ToDisplay(LogicalOperator.And)} ",
				p.Positions.Where(pos => pos.IsChecked).Select(Converters.ToDisplay))})",

		ShipCountConditionViewModel c =>
			$"{ToSubConditionDisplay(c.Condition)} {Converters.ToDisplay(c.ComparisonOperator)} {c.Count}",

		ReferenceConditionViewModel r => r.Reference?.Name ?? string.Empty,
		ShipLevelConditionViewModel l => $"lv. >= {l.Level}",
		ShipNationalityConditionViewModel l => Converters.ToDisplay(l.Nationality),

		EquipmentPositionConditionViewModel p =>
			$"{ToSubConditionDisplay(p.Condition)} ({string.Join(
				$" {Converters.ToDisplay(LogicalOperator.And)} ",
				p.Positions.Where(pos => pos.IsChecked).Select(Converters.ToDisplay))})",
		EquipmentConditionViewModel e => ToEquipmentDisplay(e),

		UnknownConditionViewModel u => u.Display,

		_ => string.Empty,
	};

	private static string ToEquipmentDisplay(EquipmentConditionViewModel condition)
	{
		string name = condition.Equipment?.NameEN ?? string.Empty;

		if (condition.Level > 0)
		{
			name += $" {Converters.ToDisplayEquipmentLevel(condition.Level)}";
		}

		if (condition.AircraftLevel > 0)
		{
			name += $" {Converters.ToDisplayAircraftLevel(condition.AircraftLevel)}";
		}

		return name;
	}

	private string ToSubConditionDisplay(ConditionDisplayerViewModel? conditionDisplayer)
		=> conditionDisplayer switch
		{
			GroupConditionViewModel g => $"({ToDisplay(g)})",
			_ => ToDisplay(conditionDisplayer),
		};
}
