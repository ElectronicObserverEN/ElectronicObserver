using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ElectronicObserver.Avalonia.Views.Quest;

public class QuestProgressColorConverter : IMultiValueConverter
{
	public object Convert(
		IList<object?> values,
		Type targetType,
		object? parameter,
		CultureInfo culture)
	{
		if (values.FirstOrDefault() is not double percentage) return Brushes.Transparent;
		if (values.Skip(1).FirstOrDefault() is not QuestColorProvider colorProvider) return Brushes.Transparent;

		IBrush? brush = percentage switch
		{
			< 0.5 => colorProvider.QuestProgressUnder50Brush,
			< 0.8 => colorProvider.QuestProgressUnder80Brush,
			< 1 => colorProvider.QuestProgressUnder100Brush,
			_ => colorProvider.QuestProgressDefaultBrush,
		};

		return brush ?? Brushes.Transparent;
	}
}
