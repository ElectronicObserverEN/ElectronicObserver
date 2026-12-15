namespace ElectronicObserver.Avalonia.ResourceChart;

public sealed class ResourceChartRecord
{
	public required DateTime Date { get; init; }
	public required int Fuel { get; init; }
	public required int Ammo { get; init; }
	public required int Steel { get; init; }
	public required int Bauxite { get; init; }
	public required int InstantConstruction { get; init; }
	public required int InstantRepair { get; init; }
	public required int DevelopmentMaterial { get; init; }
	public required int ModdingMaterial { get; init; }
	public required int HqExp { get; init; }
}
