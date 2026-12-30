using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.QuestTrackerManager2;

public sealed class QuestConditionDetails
{
	public required IFleetData Fleet { get; init; }
	public required bool Matches { get; init; }
	public required bool? HasUnknownCondition { get; init; }
}
