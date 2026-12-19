using Microsoft.Extensions.DependencyInjection;

namespace ElectronicObserver.Avalonia.Translation;

public static class Extensions
{
	public static IServiceCollection AddTranslations(this IServiceCollection services, string culture)
	{
		TranslationService translationService = new(culture);

		services.AddSingleton(translationService);

		foreach (ILocalizedResources resource in translationService.Resources())
		{
			services.AddSingleton(resource.GetType(), resource);
		}

		return services;
	}
}
