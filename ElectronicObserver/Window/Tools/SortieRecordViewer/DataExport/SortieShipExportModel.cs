using System.Collections.Generic;

namespace ElectronicObserver.Window.Tools.SortieRecordViewer.DataExport;

public sealed record SortieShipExportModel
{
	public required int Index { get; init; }
	public required int Id { get; init; }
	public required int Level { get; init; }
	public required int Condition { get; init; }
	public required int HpCurrent { get; init; }
	public required int HpMax { get; init; }
	public required string Speed { get; init; }
	public required string Range { get; init; }
	public required SortieShipStatsExportModel TotalStats { get; init; }
	public required SortieShipStatsExportModel BaseStats { get; init; }
	public required int Accuracy { get; init; }
	public required int Bombing { get; init; }
	public required List<SortieShipEquipmentExportModel> Equipment { get; init; }
	public required SortieShipEquipmentExportModel? ExpansionSlot { get; init; }
}
