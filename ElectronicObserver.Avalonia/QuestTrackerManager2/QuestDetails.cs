namespace ElectronicObserver.Avalonia.QuestTrackerManager2;

public sealed class QuestDetails
{
	public required string? ClearCondition { get; init; }
	public required string? ConditionDisplay { get; init; }
	public required DateTime? EndTime { get; init; }
	public required string? ProgressDisplay { get; init; }
	public required double? ProgressPercentage { get; init; }
	public required List<QuestConditionDetails> ConditionDetails { get; init; }
}
