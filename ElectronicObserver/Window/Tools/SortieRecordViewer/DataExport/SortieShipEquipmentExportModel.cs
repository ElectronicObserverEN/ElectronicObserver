using System.Text.Json.Serialization;

namespace ElectronicObserver.Window.Tools.SortieRecordViewer.DataExport;

public sealed record SortieShipEquipmentExportModel
{
	public required int? Id { get; init; }
	public required int? Level { get; init; }

	/// <summary>
	/// Only set when <see cref="Aircraft"/> is set.
	/// </summary>
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? AircraftLevel { get; init; }

	/// <summary>
	/// Null when the slot has no aircraft.
	/// </summary>
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? Aircraft { get; init; }
}
