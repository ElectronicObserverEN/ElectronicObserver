using Avalonia.Data.Converters;
using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Avalonia.UseItemViewer;

public static class Converters
{
	public static FuncValueConverter<UseItemId, string> ItemDisplayConverter { get; } =
		new(i => i.NameTranslated());
}
