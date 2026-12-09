using ElectronicObserver.Avalonia.UseItemViewer;
using Microsoft.Extensions.DependencyInjection;

namespace ElectronicObserver.Window.Wpf.Headquarters;

public static class Extensions
{
	public static IServiceCollection AddUseItemViewer(this IServiceCollection services) => services
		.AddSingleton<IUseItemProvider, UseItemProvider>()
		.AddTransient<UseItemViewerViewModel>();
}
