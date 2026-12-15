using CommunityToolkit.Mvvm.ComponentModel;

namespace ElectronicObserver.Avalonia.ResourceChart;

public sealed partial class ResourceChartViewModel : ObservableObject
{
	private List<ResourceChartRecord> Records { get; }

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(IsResourceChart))]
	[NotifyPropertyChangedFor(nameof(IsMaterialChart))]
	[NotifyPropertyChangedFor(nameof(IsExperienceChart))]
	public partial ResourceChartType SelectedChartType { get; set; }
	[ObservableProperty] public partial ResourceChartSpan SelectedChartSpan { get; set; }
	[ObservableProperty] public partial bool ShowFuel { get; set; } = true;
	[ObservableProperty] public partial bool ShowAmmo { get; set; } = true;
	[ObservableProperty] public partial bool ShowSteel { get; set; } = true;
	[ObservableProperty] public partial bool ShowBauxite { get; set; } = true;
	[ObservableProperty] public partial bool ShowInstantRepair { get; set; } = true;
	[ObservableProperty] public partial bool ShowInstantConstruction { get; set; } = true;
	[ObservableProperty] public partial bool ShowDevelopmentMaterial { get; set; } = true;
	[ObservableProperty] public partial bool ShowModdingMaterial { get; set; } = true;
	[ObservableProperty] public partial bool ShowExperience { get; set; } = true;
	[ObservableProperty] public partial bool DivideByDay { get; set; }
	[ObservableProperty] public partial bool ShowAllData { get; set; }
	[ObservableProperty] public partial DateTime DateBegin { get; set; }
	[ObservableProperty] public partial DateTime DateEnd { get; set; }

	public List<ResourceChartType> ChartTypes { get; } = [.. Enum.GetValues<ResourceChartType>()];
	public List<ResourceChartSpan> ChartSpans { get; } = [.. Enum.GetValues<ResourceChartSpan>()];
	public DateTime MinDate { get; }
	public DateTime MaxDate { get; }
	public bool IsResourceChart => SelectedChartType is ResourceChartType.Resource or ResourceChartType.ResourceDiff;
	public bool IsMaterialChart => SelectedChartType is ResourceChartType.Material or ResourceChartType.MaterialDiff;
	public bool IsExperienceChart => SelectedChartType is ResourceChartType.Experience or ResourceChartType.ExperienceDiff;


	public ResourceChartViewModel(IEnumerable<ResourceChartRecord> records)
	{
		Records = [.. records.OrderBy(record => record.Date)];

		MinDate = Records.FirstOrDefault()?.Date ?? DateTime.Now;
		MaxDate = DateTime.Today.AddDays(1);
		DateBegin = MinDate > DateTime.Now.AddMonths(-1) ? MinDate : DateTime.Now.AddMonths(-1);
		DateEnd = MaxDate;
		SelectedChartSpan = ResourceChartSpan.Month;
	}

	public List<ResourceChartRecord> GetDisplayedRecords()
	{
		if (DateEnd <= DateBegin) return [];

		List<ResourceChartRecord> inRange = [.. Records.Where(record => record.Date > DateBegin && record.Date < DateEnd)];

		if (inRange.Count < 2 || ShowAllData || SelectedChartSpan is ResourceChartSpan.Day or ResourceChartSpan.Week or ResourceChartSpan.WeekFirst)
		{
			return inRange;
		}

		List<ResourceChartRecord> sampled = [inRange[0]];
		foreach (ResourceChartRecord record in inRange.Skip(1))
		{
			TimeSpan interval = record.Date - sampled[^1].Date;
			bool skip = SelectedChartSpan switch
			{
				ResourceChartSpan.Month or ResourceChartSpan.MonthFirst => interval.TotalHours < 12,
				_ => interval.TotalDays < 1,
			};

			if (!skip)
			{
				sampled.Add(record);
			}
		}

		return sampled;
	}
}
