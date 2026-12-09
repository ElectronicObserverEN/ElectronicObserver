using Avalonia.Win32.Interoperability;
using ElectronicObserver.Avalonia.UseItemViewer;

namespace ElectronicObserver.Window.Wpf.Headquarters;

public partial class UseItemViewerWindow
{
	public WpfAvaloniaHost WpfAvaloniaHost { get; }

	public UseItemViewerWindow(UseItemViewerViewModel viewModel) : base(viewModel)
	{
		WpfAvaloniaHost = new()
		{
			Content = new UseItemViewerView
			{
				DataContext = viewModel,
			},
		};

		InitializeComponent();
	}
}
