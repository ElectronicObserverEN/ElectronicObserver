using ScottPlot.Plottables;

namespace ElectronicObserver.Avalonia.ResourceChart;

public sealed class ScatterSeries(
	Scatter scatter,
	List<double> xValues,
	List<double> yValues,
	bool useRightAxis)
{
	public Scatter Scatter { get; } = scatter;
	public List<double> XValues { get; } = xValues;
	public List<double> YValues { get; } = yValues;
	public bool UseRightAxis { get; } = useRightAxis;
}
