namespace ElectronicObserver.Window.Tools.SortieRecordViewer.DataExport;

public sealed record SortieShipStatsExportModel
{
	public required int Firepower { get; init; }
	public required int Torpedo { get; init; }
	public required int AntiAir { get; init; }
	public required int Armor { get; init; }
	public required int Evasion { get; init; }
	public required int ASW { get; init; }
	public required int LOS { get; init; }
	public required int Luck { get; init; }
}
