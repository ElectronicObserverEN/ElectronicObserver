using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ElectronicObserver.Avalonia.Views.Quest;

public class QuestBackgroundConverter : IMultiValueConverter
{
	public object Convert(
		IList<object?> values,
		Type targetType,
		object? parameter,
		CultureInfo culture)
	{
		if (values.FirstOrDefault() is not bool showRunningOnly) return Brushes.Transparent;
		if (values.Skip(1).FirstOrDefault() is not int pageNumber) return Brushes.Transparent;
		if (values.Skip(2).FirstOrDefault() is not QuestColorProvider colorProvider) return Brushes.Transparent;

		IBrush? brush = (showRunningOnly, pageNumber % 2) switch
		{
			(false, 1) => colorProvider.SubBackgroundBrush,
			_ => colorProvider.BackgroundBrush,
		};

		return brush ?? Brushes.Transparent;
	}
}
