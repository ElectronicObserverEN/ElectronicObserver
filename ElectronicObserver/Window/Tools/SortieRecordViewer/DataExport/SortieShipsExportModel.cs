using System;
using System.Collections.Generic;

namespace ElectronicObserver.Window.Tools.SortieRecordViewer.DataExport;

public sealed record SortieShipsExportModel
{
	public required int SortieId { get; init; }
	public required DateTime Date { get; init; }
	public required int World { get; init; }
	public required int Map { get; init; }
	public required string MapName { get; init; }
	public required List<SortieShipExportModel> Ships { get; init; }
}
