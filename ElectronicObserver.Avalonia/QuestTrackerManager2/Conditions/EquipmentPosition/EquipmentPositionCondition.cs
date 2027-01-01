namespace ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.EquipmentPosition;

public class EquipmentPositionCondition : FleetCondition
{
	public List<int> Positions { get; set; } = [];
	public FleetCondition? Condition { get; set; }
}
