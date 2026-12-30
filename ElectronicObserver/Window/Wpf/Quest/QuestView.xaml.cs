using System.Windows;
using System.Windows.Controls;
using Avalonia.Win32.Interoperability;
using ElectronicObserver.Avalonia.UseItemViewer;

namespace ElectronicObserver.Window.Wpf.Quest;
/// <summary>
/// Interaction logic for QuestView.xaml
/// </summary>
public partial class QuestView : UserControl
{
	public WpfAvaloniaHost WpfAvaloniaHost { get; }

	public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register
	(
		nameof(ViewModel),
		typeof(QuestViewModel),
		typeof(QuestView),
		new PropertyMetadata(default(QuestViewModel), PropertyChangedCallback)
	);

	private static void PropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is not QuestView { ViewModel: { } viewModel } view) return;

		view.WpfAvaloniaHost.Content!.DataContext = viewModel.AvaloniaQuestViewModel;
	}

	public QuestViewModel ViewModel
	{
		get => (QuestViewModel)GetValue(ViewModelProperty);
		set => SetValue(ViewModelProperty, value);
	}

	public QuestView()
	{
		WpfAvaloniaHost = new()
		{
			Content = new Avalonia.Views.Quest.QuestView(),
		};

		InitializeComponent();
	}
}
