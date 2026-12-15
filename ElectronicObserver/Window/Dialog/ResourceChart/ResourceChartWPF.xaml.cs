using Avalonia.Win32.Interoperability;
using ElectronicObserver.Avalonia.ResourceChart;

namespace ElectronicObserver.Window.Dialog.ResourceChart;

public partial class ResourceChartWPF
{
	public WpfAvaloniaHost WpfAvaloniaHost { get; }
	
	public ResourceChartWPF(ResourceChartViewModel viewModel) : base(viewModel)
	{
		WpfAvaloniaHost = new()
		{
			Content = new ResourceChartView(ViewModel),
		};
		
		InitializeComponent();
	}
}
