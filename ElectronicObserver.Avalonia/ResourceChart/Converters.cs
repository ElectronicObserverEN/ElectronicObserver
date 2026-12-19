using Avalonia.Data.Converters;

namespace ElectronicObserver.Avalonia.ResourceChart;

public static class Converters
{
	private static string ToDisplay(ResourceChartType type) => type switch
	{
		ResourceChartType.Resource => ResourceChartResources.Instance.ResourceChartType_Resource,
		ResourceChartType.ResourceDiff => ResourceChartResources.Instance.ResourceChartType_ResourceDiff,
		ResourceChartType.Material => ResourceChartResources.Instance.ResourceChartType_Material,
		ResourceChartType.MaterialDiff => ResourceChartResources.Instance.ResourceChartType_MaterialDiff,
		ResourceChartType.Experience => ResourceChartResources.Instance.ResourceChartType_Experience,
		ResourceChartType.ExperienceDiff => ResourceChartResources.Instance.ResourceChartType_ExperienceDiff,

		_ => "???",
	};

	public static FuncValueConverter<ResourceChartType, string> ResourceChartTypeDisplayConverter { get; }
		= new(ToDisplay);
	
	private static string ToDisplay(ResourceChartSpan span) => span switch
	{
		ResourceChartSpan.Day => ResourceChartResources.Instance.ResourceChartSpan_Day,
		ResourceChartSpan.Week => ResourceChartResources.Instance.ResourceChartSpan_Week,
		ResourceChartSpan.Month => ResourceChartResources.Instance.ResourceChartSpan_Month,
		ResourceChartSpan.Season => ResourceChartResources.Instance.ResourceChartSpan_Season,
		ResourceChartSpan.Year => ResourceChartResources.Instance.ResourceChartSpan_Year,
		ResourceChartSpan.All => ResourceChartResources.Instance.ResourceChartSpan_All,
		ResourceChartSpan.WeekFirst => ResourceChartResources.Instance.ResourceChartSpan_WeekFirst,
		ResourceChartSpan.MonthFirst => ResourceChartResources.Instance.ResourceChartSpan_MonthFirst,
		ResourceChartSpan.SeasonFirst => ResourceChartResources.Instance.ResourceChartSpan_SeasonFirst,
		ResourceChartSpan.YearFirst => ResourceChartResources.Instance.ResourceChartSpan_YearFirst,


		_ => "???",
	};

	public static FuncValueConverter<ResourceChartSpan, string> ResourceChartSpanDisplayConverter { get; }
		= new(ToDisplay);
	
	public static FuncValueConverter<bool, double> ChartItemOpacityConverter { get; }
		= new(isChecked => isChecked switch
		{
			true => 1,
			_ => 0.2,
		});
}
