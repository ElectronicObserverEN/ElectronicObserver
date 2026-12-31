using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.QuestTrackerManager2.Conditions.Equipment;

public class EquipmentCondition : FleetCondition
{
	public EquipmentId EquipmentId { get; set; } = EquipmentId.MainGunSmall_12cmSingleGun;
	public int Level { get; set; }
	public int AircraftLevel { get; set; }
}
