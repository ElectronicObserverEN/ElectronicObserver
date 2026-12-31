using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using ElectronicObserver.Avalonia.UiBlocker;

namespace ElectronicObserver.Window.Dialog.UiBlocker;

public sealed partial class UiBlockerOverlayWindow
{
	private MouseHook? MouseHook { get; set; }
	private Dispatcher UiDispatcher { get; }
	private MouseFilterBounds _mouseFilterBounds = MouseFilterBounds.Hidden;

	public UiBlockerOverlayViewModel ViewModel { get; }

	public UiBlockerOverlayWindow(UiBlockerOverlayViewModel viewModel)
	{
		DataContext = viewModel;
		ViewModel = viewModel;
		UiDispatcher = Dispatcher;

		Top = viewModel.Top;
		Left = viewModel.Left;
		Height = viewModel.Height;
		Width = viewModel.Width;

		viewModel.PropertyChanged += UpdatePosition;
		IsVisibleChanged += OverlayIsVisibleChanged;
		LocationChanged += OverlayLocationChanged;
		SizeChanged += OverlaySizeChanged;
		Loaded += OverlayLoaded;

		InitializeComponent();
	}

	private void OverlayIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue is true)
		{
			UpdateMouseFilterState();
			MouseHook = new(MouseFilter);
			return;
		}

		Volatile.Write(ref _mouseFilterBounds, MouseFilterBounds.Hidden);
		MouseHook?.Dispose();
		MouseHook = null;
	}

	/// <summary>
	/// Binding doesn't seem to work for these properties so have to use this handler.
	/// </summary>
	private void UpdatePosition(object? sender, PropertyChangedEventArgs args)
	{
		if (sender is not UiBlockerOverlayViewModel viewModel) return;

		switch (args.PropertyName)
		{
			case nameof(viewModel.Top):
				Top = viewModel.Top;
				break;

			case nameof(viewModel.Left):
				Left = viewModel.Left;
				break;

			case nameof(viewModel.Height):
				Height = viewModel.Height;
				break;

			case nameof(viewModel.Width):
				Width = viewModel.Width;
				break;
		}

		UpdateMouseFilterState();
	}

	private void OverlayLocationChanged(object? sender, EventArgs e) => UpdateMouseFilterState();
	private void OverlaySizeChanged(object sender, SizeChangedEventArgs e) => UpdateMouseFilterState();
	private void OverlayLoaded(object sender, RoutedEventArgs e) => UpdateMouseFilterState();

	private void UpdateMouseFilterState()
	{
		if (!IsVisible || PresentationSource.FromVisual(this) is null)
		{
			Volatile.Write(ref _mouseFilterBounds, MouseFilterBounds.Hidden);
			return;
		}

		Point topLeft = PointToScreen(new Point(0, 0));
		Point bottomRight = PointToScreen(new Point(ActualWidth, ActualHeight));
		Volatile.Write(ref _mouseFilterBounds, new(true, topLeft.X, topLeft.Y, bottomRight.X, bottomRight.Y));
	}

	private bool MouseFilter(MouseMessage message, RawPoint point)
	{
		MouseFilterBounds state = Volatile.Read(ref _mouseFilterBounds);
		bool isClickWithinBlocker =
			state.IsVisible &&
			point.X >= state.Left &&
			point.X <= state.Right &&
			point.Y >= state.Top &&
			point.Y <= state.Bottom;

		if (!isClickWithinBlocker) return false;

		// hide overlay with ctrl + click
		if (IsCtrlDown())
		{
			_ = UiDispatcher.BeginInvoke(HideOverlay);
		}

		return true;
	}

	private void HideOverlay()
	{
		if (IsVisible)
		{
			Hide();
		}
	}

	private static bool IsCtrlDown()
	{
		const int VK_CONTROL = 0x11;
		return (GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;
	}

	protected override void OnClosed(EventArgs e)
	{
		// Detach the view model handler before the overlay is recreated for another host window.
		if (DataContext is UiBlockerViewModel viewModel)
		{
			viewModel.PropertyChanged -= UpdatePosition;
		}

		Volatile.Write(ref _mouseFilterBounds, MouseFilterBounds.Hidden);
		MouseHook?.Dispose();
		IsVisibleChanged -= OverlayIsVisibleChanged;
		LocationChanged -= OverlayLocationChanged;
		SizeChanged -= OverlaySizeChanged;
		Loaded -= OverlayLoaded;
		base.OnClosed(e);
	}

	[LibraryImport("user32.dll")]
	private static partial short GetAsyncKeyState(int nVirtKey);
}
