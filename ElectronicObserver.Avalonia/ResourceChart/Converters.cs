using Avalonia.Data.Converters;

namespace ElectronicObserver.Avalonia.ResourceChart;

public static class Converters
{
	private static string ToDisplay(ResourceChartType type) => type switch
	{
		ResourceChartType.Resource => ResourceChartResources.ResourceChartType_Resource,
		ResourceChartType.ResourceDiff => ResourceChartResources.ResourceChartType_ResourceDiff,
		ResourceChartType.Material => ResourceChartResources.ResourceChartType_Material,
		ResourceChartType.MaterialDiff => ResourceChartResources.ResourceChartType_MaterialDiff,
		ResourceChartType.Experience => ResourceChartResources.ResourceChartType_Experience,
		ResourceChartType.ExperienceDiff => ResourceChartResources.ResourceChartType_ExperienceDiff,

		_ => "???",
	};

	public static FuncValueConverter<ResourceChartType, string> ResourceChartTypeDisplayConverter { get; }
		= new(ToDisplay);
	
	private static string ToDisplay(ResourceChartSpan span) => span switch
	{
		ResourceChartSpan.Day => ResourceChartResources.ResourceChartSpan_Day,
		ResourceChartSpan.Week => ResourceChartResources.ResourceChartSpan_Week,
		ResourceChartSpan.Month => ResourceChartResources.ResourceChartSpan_Month,
		ResourceChartSpan.Season => ResourceChartResources.ResourceChartSpan_Season,
		ResourceChartSpan.Year => ResourceChartResources.ResourceChartSpan_Year,
		ResourceChartSpan.All => ResourceChartResources.ResourceChartSpan_All,
		ResourceChartSpan.WeekFirst => ResourceChartResources.ResourceChartSpan_WeekFirst,
		ResourceChartSpan.MonthFirst => ResourceChartResources.ResourceChartSpan_MonthFirst,
		ResourceChartSpan.SeasonFirst => ResourceChartResources.ResourceChartSpan_SeasonFirst,
		ResourceChartSpan.YearFirst => ResourceChartResources.ResourceChartSpan_YearFirst,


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
