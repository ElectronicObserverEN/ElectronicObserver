using CommunityToolkit.Mvvm.ComponentModel;

namespace ElectronicObserver.Avalonia.Translation;

public abstract class LocalizedResources<T> : ObservableObject, ILocalizedResources
	where T : LocalizedResources<T>, new()
{
	public static T Instance { get; } = new();

	public void NotifyLanguageChanged()
	{
		OnPropertyChanged(string.Empty);
	}
}
