using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using ScottPlot.Plottables;

namespace ElectronicObserver.Avalonia.ResourceChart;

public partial class ResourceChartView : UserControl
{
	private ResourceChartViewModel ViewModel { get; }
	private ScottPlot.Plot Plot { get; } = new();
	private Tooltip Tooltip { get; set; } = new();
	private Dictionary<ResourceChartItem, ScatterSeries> Series { get; } = [];
	private List<ResourceChartRecord> DisplayedRecords { get; set; } = [];

	private bool IsDarkTheme => ActualThemeVariant == ThemeVariant.Dark;

	private Color FigureBackgroundColor => IsDarkTheme switch
	{
		true => Color.FromRgb(0, 0, 0),
		_ => Color.FromRgb(0xFF, 0xFF, 0xFF),
	};

	private Color DataBackgroundColor => IsDarkTheme switch
	{
		true => Color.FromRgb(0, 0, 0),
		_ => Color.FromRgb(0xFF, 0xFF, 0xFF),
	};

	private Color MajorLineColor => IsDarkTheme switch
	{
		true => Color.FromRgb(0x40, 0x40, 0x40),
		_ => Color.FromRgb(0xDD, 0xDD, 0xDD),
	};

	private Color AxesColor => IsDarkTheme switch
	{
		true => Color.FromRgb(0xD7, 0xD7, 0xD7),
		_ => Color.FromRgb(0x40, 0x40, 0x40),
	};

	public ResourceChartView(ResourceChartViewModel viewModel)
	{
		InitializeComponent();

		ViewModel = viewModel;
		DataContext = ViewModel;
	}

	protected override void OnLoaded(RoutedEventArgs e)
	{
		base.OnLoaded(e);

		ChartArea.Reset(Plot);
		UpdateChart(ViewModel);
		ViewModel.PropertyChanged += ViewModel_PropertyChanged;
		ChartArea.PointerMoved += ChartArea_PointerMoved;
		ChartArea.Refresh();

		ApplyTooltipTheme(Tooltip);
	}

	private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (sender is not ResourceChartViewModel viewModel) return;

		switch (e.PropertyName)
		{
			case nameof(ResourceChartViewModel.SelectedChartType) or
				nameof(ResourceChartViewModel.DateBegin) or
				nameof(ResourceChartViewModel.DateEnd) or
				nameof(ResourceChartViewModel.DivideByDay) or
				nameof(ResourceChartViewModel.ShowAllData):
				
				UpdateChart(viewModel);
				break;
			
			case nameof(ResourceChartViewModel.SelectedChartSpan):
				
				SetDateRange(viewModel);
				break;
			
			case nameof(ResourceChartViewModel.ShowFuel) or
				nameof(ResourceChartViewModel.ShowAmmo) or
				nameof(ResourceChartViewModel.ShowSteel) or
				nameof(ResourceChartViewModel.ShowBauxite) or
				nameof(ResourceChartViewModel.ShowInstantRepair) or
				nameof(ResourceChartViewModel.ShowInstantConstruction) or
				nameof(ResourceChartViewModel.ShowDevelopmentMaterial) or
				nameof(ResourceChartViewModel.ShowModdingMaterial) or
				nameof(ResourceChartViewModel.ShowExperience):
				
				UpdateVisibility(viewModel);
				break;
		}
	}

	private void UpdateChart(ResourceChartViewModel viewModel)
	{
		Plot.Clear();
		Series.Clear();
		Plot.FigureBackground.Color = GetScottPlotColor(FigureBackgroundColor);
		Plot.DataBackground.Color = GetScottPlotColor(DataBackgroundColor);
		Plot.Grid.MajorLineColor = GetScottPlotColor(MajorLineColor);
		Plot.Axes.DateTimeTicksBottom();
		Plot.Axes.Color(GetScottPlotColor(AxesColor));

		Tooltip = Plot.Add.Tooltip(new(), string.Empty, new());
		ApplyTooltipTheme(Tooltip);

		DisplayedRecords = viewModel.GetDisplayedRecords();
		if (viewModel.DateEnd <= viewModel.DateBegin || DisplayedRecords.Count is 0)
		{
			ChartArea.Refresh();
			return;
		}

		bool useDifferences = viewModel.SelectedChartType is ResourceChartType.ResourceDiff or ResourceChartType.MaterialDiff or ResourceChartType.ExperienceDiff;

		if (viewModel.IsResourceChart)
		{
			AddSeries(ResourceChartItem.Fuel, record => record.Fuel, ColorKeys.Fuel, useDifferences);
			AddSeries(ResourceChartItem.Ammo, record => record.Ammo, ColorKeys.Ammo, useDifferences);
			AddSeries(ResourceChartItem.Steel, record => record.Steel, ColorKeys.Steel, useDifferences);
			AddSeries(ResourceChartItem.Bauxite, record => record.Bauxite, ColorKeys.Bauxite, useDifferences);
			AddSeries(ResourceChartItem.InstantRepair, record => record.InstantRepair, ColorKeys.InstantRepair, useDifferences, true);
		}
		else if (viewModel.IsMaterialChart)
		{
			AddSeries(ResourceChartItem.InstantConstruction, record => record.InstantConstruction, ColorKeys.InstantConstruction, useDifferences);
			AddSeries(ResourceChartItem.InstantRepair, record => record.InstantRepair, ColorKeys.InstantRepair, useDifferences);
			AddSeries(ResourceChartItem.DevelopmentMaterial, record => record.DevelopmentMaterial, ColorKeys.DevelopmentMaterial, useDifferences);
			AddSeries(ResourceChartItem.ModdingMaterial, record => record.ModdingMaterial, ColorKeys.ModdingMaterial, useDifferences);
		}
		else
		{
			AddSeries(ResourceChartItem.Experience, record => record.HqExp, ColorKeys.Experience, useDifferences);
		}

		UpdateVisibility(viewModel);
	}

	private void AddSeries(
		ResourceChartItem key,
		Func<ResourceChartRecord, int> value,
		string colorKey,
		bool difference,
		bool useRightAxis = false)
	{
		if (DisplayedRecords.Count is 0) return;

		List<double> xValues = [.. DisplayedRecords.Select(record => record.Date.ToOADate())];
		List<double> yValues = [with(DisplayedRecords.Count)];
		for (int i = 0; i < DisplayedRecords.Count; i++)
		{
			double current = value(DisplayedRecords[i]);
			if (difference)
			{
				double previous = i switch
				{
					0 => current,
					_ => value(DisplayedRecords[i - 1]),
				};
				current -= previous;
				if (ViewModel.DivideByDay && i > 0)
				{
					double days = (DisplayedRecords[i].Date - DisplayedRecords[i - 1].Date).TotalDays;
					current /= Math.Max(days, 1.0 / 1440.0);
				}
			}

			yValues.Add(current);
		}

		Scatter scatter = Plot.Add.Scatter(xValues, yValues);
		scatter.LineColor = GetScottPlotColor(colorKey) ?? ScottPlot.Color.FromARGB(0);
		scatter.LineWidth = 1.5f;
		scatter.MarkerSize = 0;

		if (useRightAxis)
		{
			scatter.Axes.YAxis = Plot.Axes.Right;
		}

		Series.Add(key, new(scatter, xValues, yValues, useRightAxis));
	}

	private void SetDateRange(ResourceChartViewModel viewModel)
	{
		DateTime now = DateTime.Now;
		DateTime end = DateTime.Today.AddDays(1);
		DateTime begin = viewModel.SelectedChartSpan switch
		{
			ResourceChartSpan.Day => now.AddDays(-1),
			ResourceChartSpan.Week => now.AddDays(-7),
			ResourceChartSpan.Month => now.AddMonths(-1),
			ResourceChartSpan.Season => now.AddMonths(-3),
			ResourceChartSpan.Year => now.AddYears(-1),
			ResourceChartSpan.WeekFirst => now.AddDays(now.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)now.DayOfWeek),
			ResourceChartSpan.MonthFirst => new DateTime(now.Year, now.Month, 1),
			ResourceChartSpan.SeasonFirst => GetSeasonStart(now),
			ResourceChartSpan.YearFirst => new DateTime(now.Year, 1, 1),
			ResourceChartSpan.All => viewModel.MinDate,
			_ => viewModel.DateBegin,
		};

		viewModel.DateBegin = begin;
		viewModel.DateEnd = end;
		UpdateChart(viewModel);

		static DateTime GetSeasonStart(DateTime now)
		{
			int month = (now.Month / 3 * 3) switch
			{
				0 => 12,
				int i => i,
			};

			int year = now.Month switch
			{
				< 3 => now.Year - 1,
				_ => now.Year,
			};

			return new DateTime(year, month, 1);
		}
	}

	private void UpdateVisibility(ResourceChartViewModel viewModel)
	{
		foreach ((ResourceChartItem key, ScatterSeries scatterSeries) in Series)
		{
			scatterSeries.Scatter.IsVisible = key switch
			{
				ResourceChartItem.Fuel => viewModel.ShowFuel,
				ResourceChartItem.Ammo => viewModel.ShowAmmo,
				ResourceChartItem.Steel => viewModel.ShowSteel,
				ResourceChartItem.Bauxite => viewModel.ShowBauxite,
				ResourceChartItem.InstantRepair => viewModel.ShowInstantRepair,
				ResourceChartItem.InstantConstruction => viewModel.ShowInstantConstruction,
				ResourceChartItem.DevelopmentMaterial => viewModel.ShowDevelopmentMaterial,
				ResourceChartItem.ModdingMaterial => viewModel.ShowModdingMaterial,
				ResourceChartItem.Experience => viewModel.ShowExperience,
				_ => true,
			};
		}

		UpdateAxisLimits();

		Plot.MoveToTop(Tooltip);
		ChartArea.Refresh();
	}

	private void UpdateAxisLimits()
	{
		double xMin = ViewModel.DateBegin.ToOADate();
		double xMax = ViewModel.DateEnd.ToOADate();

		Plot.Axes.SetLimitsX(xMin, xMax);

		SetYAxisLimits(false, Plot.Axes.Left, xMin, xMax);
		bool hasRightData = SetYAxisLimits(true, Plot.Axes.Right, xMin, xMax);

		Plot.Axes.Right.IsVisible = hasRightData;

		Plot.MoveToTop(Tooltip);
		ChartArea.Refresh();
	}

	private bool SetYAxisLimits(
		bool useRightAxis,
		ScottPlot.IYAxis axis,
		double xMin,
		double xMax)
	{
		List<double> values = Series.Values
			.Where(s => s.Scatter.IsVisible && s.UseRightAxis == useRightAxis)
			.SelectMany(s => s.XValues.Select((x, i) => new { X = x, Y = s.YValues[i] }))
			.Where(p => p.X >= xMin && p.X <= xMax && double.IsFinite(p.Y))
			.Select(p => p.Y)
			.ToList();

		if (values.Count is 0) return false;

		double min = values.Min();
		double max = values.Max();

		double padding = (max - min) * 0.05;

		if (padding is 0)
		{
			padding = Math.Max(Math.Abs(min) * 0.05, 0.1);
		}

		Plot.Axes.SetLimitsY(min - padding, max + padding, yAxis: axis);

		return true;
	}

	private void ChartArea_PointerMoved(object? sender, PointerEventArgs e)
	{
		Point position = e.GetPosition(ChartArea);
		ScottPlot.Coordinates coordinates = ChartArea.Plot.GetCoordinates(new ScottPlot.Pixel(position.X, position.Y));

		ScottPlot.Pixel mousePixel = ChartArea.Plot.GetPixel(coordinates);
		ScottPlot.Pixel labelPixel = mousePixel.WithOffset(25, 25);

		Tooltip.LabelLocation = ChartArea.Plot.GetCoordinates(labelPixel);
		Tooltip.LabelText = GetTooltip(coordinates.X) ?? string.Empty;
		Tooltip.IsVisible = !string.IsNullOrEmpty(Tooltip.LabelText);

		ChartArea.Refresh();
	}

	private string? GetTooltip(double x)
	{
		if (!double.IsFinite(x)) return null;
		if (x < 0) return null;
		if (DisplayedRecords.Count == 0) return null;
		if (x > DateTime.MaxValue.ToOADate()) return null;

		DateTime date = DateTime.FromOADate(x);
		int index = 0;
		for (int i = 1; i < DisplayedRecords.Count; i++)
		{
			if (Math.Abs((DisplayedRecords[i].Date - date).Ticks) < Math.Abs((DisplayedRecords[index].Date - date).Ticks))
			{
				index = i;
			}
		}

		ResourceChartRecord record = DisplayedRecords[index];
		List<(string Name, double Value)> values = GetTooltipValues(index);
		string timestamp = record.Date.ToString("yyyy/MM/dd HH:mm", CultureInfo.CurrentCulture);
		bool isDifference = ViewModel.SelectedChartType is ResourceChartType.ResourceDiff or ResourceChartType.MaterialDiff or ResourceChartType.ExperienceDiff;
		bool showSign = isDifference && (ViewModel.DivideByDay || ViewModel.SelectedChartType is ResourceChartType.ExperienceDiff);
		string suffix = isDifference && ViewModel.DivideByDay ? " /day" : "";

		return timestamp + "\n" + string.Join("\n", values.Select(value => $"{value.Name}: {FormatValue(value.Value, showSign)}{suffix}"));
	}

	private List<(string Name, double Value)> GetTooltipValues(int index)
	{
		bool difference = ViewModel.SelectedChartType is ResourceChartType.ResourceDiff or ResourceChartType.MaterialDiff or ResourceChartType.ExperienceDiff;

		return ViewModel.SelectedChartType switch
		{
			ResourceChartType.Resource or ResourceChartType.ResourceDiff =>
			[
				(ResourceChartResources.Instance.Fuel, Value(record => record.Fuel)),
				(ResourceChartResources.Instance.Ammo, Value(record => record.Ammo)),
				(ResourceChartResources.Instance.Steel, Value(record => record.Steel)),
				(ResourceChartResources.Instance.Baux, Value(record => record.Bauxite)),
				(ResourceChartResources.Instance.Bucket, Value(record => record.InstantRepair)),
			],
			ResourceChartType.Material or ResourceChartType.MaterialDiff =>
			[
				(ResourceChartResources.Instance.Flamethrower, Value(record => record.InstantConstruction)),
				(ResourceChartResources.Instance.Bucket, Value(record => record.InstantRepair)),
				(ResourceChartResources.Instance.DevMat, Value(record => record.DevelopmentMaterial)),
				(ResourceChartResources.Instance.ImpMat, Value(record => record.ModdingMaterial)),
			],
			_ => [(ResourceChartResources.Instance.Experience, Value(record => record.HqExp))],
		};

		double Value(Func<ResourceChartRecord, int> selector)
		{
			double current = selector(DisplayedRecords[index]);
			
			if (!difference) return current;

			double previous = index == 0 ? current : selector(DisplayedRecords[index - 1]);
			current -= previous;
			
			if (!ViewModel.DivideByDay || index <= 0) return current;
			
			double days = (DisplayedRecords[index].Date - DisplayedRecords[index - 1].Date).TotalDays;
			current /= Math.Max(days, 1.0 / 1440.0);

			return current;
		}
	}

	private static string FormatValue(double value, bool showSign) =>
		value.ToString(showSign ? "+0;-0;±0" : "0", CultureInfo.CurrentCulture);

	private void ApplyTooltipTheme(Tooltip tooltip)
	{
		tooltip.TailWidthPercentage = 0;
		tooltip.LineWidth = 0;
		tooltip.LabelAlignment = ScottPlot.Alignment.UpperLeft;
		tooltip.LabelPadding = 5;

		tooltip.FillColor = GetScottPlotColor("ToolTipBackground") ?? GetScottPlotColor(Colors.Gray);
		tooltip.LabelFontColor = GetScottPlotColor("ToolTipForeground") ?? GetScottPlotColor(Colors.White);

		if (this.TryFindResource("ContentControlThemeFontFamily", ActualThemeVariant, out object? fontFamilyResource))
		{
			if (fontFamilyResource is not FontFamily fontFamily) return;

			tooltip.LabelFontName = fontFamily.FamilyNames.FirstOrDefault() ?? "Meiryo UI";
		}

		if (this.TryFindResource("ControlContentThemeFontSize", ActualThemeVariant, out object? fontSizeResource))
		{
			if (fontSizeResource is not double fontSize) return;

			tooltip.LabelFontSize = (float)fontSize;
		}
	}

	private ScottPlot.Color? GetScottPlotColor(string resourceKey)
	{
		if (!this.TryFindResource(resourceKey, ActualThemeVariant, out object? resource)) return null;
		if (resource is not SolidColorBrush brush) return null;

		return GetScottPlotColor(brush.Color);
	}

	private static ScottPlot.Color GetScottPlotColor(Color color)
	{
		uint argb =
			((uint)color.A << 24) |
			((uint)color.R << 16) |
			((uint)color.G << 8) |
			color.B;

		return ScottPlot.Color.FromARGB(argb);
	}

	private async void SaveImage_Click(object? sender, RoutedEventArgs e)
	{
		try
		{
			if (TopLevel.GetTopLevel(this) is not TopLevel topLevel) return;

			IStorageFile? file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
			{
				Title = ResourceChartResources.Instance.SaveImageDialog,
				SuggestedFileName = "ResourceChart.png",
				DefaultExtension = "png",
				FileTypeChoices =
				[
					new FilePickerFileType("PNG") { Patterns = ["*.png"] },
					new FilePickerFileType("JPG") { Patterns = ["*.jpg", "*.jpeg"] },
					new FilePickerFileType("BMP") { Patterns = ["*.bmp"] },
				],
			});

			if (file?.TryGetLocalPath() is string path)
			{
				Tooltip.IsVisible = false;
				Plot.Save(path, 1200, 800);
			}
		}
		catch
		{
			// log?
		}
	}

	private void ChartArea_OnPointerExited(object? sender, PointerEventArgs e)
	{
		Tooltip.IsVisible = false;
	}
}
