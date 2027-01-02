using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using Avalonia.Controls;
using Avalonia.Controls.Embedding;
using AvaloniaControl = Avalonia.Controls.Control;

namespace Avalonia.Win32.Interoperability;

/// <summary>
/// An element that allows you to host an Avalonia control on a WPF page.
/// </summary>
/// <see href="https://github.com/maxkatz6/AvaloniaHwndHostSample"/>
[ContentProperty("Content")]
public class WpfAvaloniaHost : HwndHost
{
	private const uint WM_DPICHANGED_AFTERPARENT = 0x02E3;
	private const uint SUBCLASS_ID = 1;
	private SubclassProc? SubclassProc { get; set; }

	private EmbeddableControlRoot? _root;
	private AvaloniaControl? _content;

	/// <summary>
	/// Initializes a new instance of the <see cref="WpfAvaloniaHost"/> class.
	/// </summary>
	public WpfAvaloniaHost()
	{
		DataContextChanged += AvaloniaHwndHost_DataContextChanged;
	}

	private void AvaloniaHwndHost_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (Content != null)
		{
			// todo: need to figure out what the best way is for setting the DataContext
			// Content.DataContext = e.NewValue;
		}
	}

	/// <summary>
	/// Gets or sets the Avalonia control hosted by the <see cref="WpfAvaloniaHost"/> element.
	/// </summary>
	public AvaloniaControl? Content
	{
		get => _content;
		set
		{
			if (_content != value)
			{
				_content = value;

				if (_root is not null)
				{
					_root.Content = value;
				}

				if (value != null)
				{
					// todo: need to figure out what the best way is for setting the DataContext
					// value.DataContext = DataContext;
				}
			}
		}
	}

	/// <inheritdoc />
	protected override HandleRef BuildWindowCore(HandleRef hwndParent)
	{
		_root = new EmbeddableControlRoot
		{
			Content = _content,
		};

		_root.Prepare();
		_root.StartRendering();

		IntPtr handle = _root.TryGetPlatformHandle()?.Handle
			?? throw new InvalidOperationException("WpfAvaloniaHost is unable to create EmbeddableControlRoot.");

		SubclassProc = WndProc;

		if (!UnmanagedMethods.SetWindowSubclass(handle, SubclassProc, new UIntPtr(SUBCLASS_ID), UIntPtr.Zero))
		{
			// guess we can just ignore for now?
		}

		if (PresentationSource.FromVisual(this) is HwndSource source)
		{
			const int GWL_STYLE = -16;
			const int WS_CHILD = 0x40000000;

			_ = UnmanagedMethods.SetWindowLong(handle, GWL_STYLE, WS_CHILD);

			_ = UnmanagedMethods.SetParent(handle, source.Handle);
		}

		return new HandleRef(_root, handle);
	}

	/// <inheritdoc />
	protected override void DestroyWindowCore(HandleRef hwnd)
	{
		if (SubclassProc != null)
		{
			UnmanagedMethods.RemoveWindowSubclass(hwnd.Handle, SubclassProc, new UIntPtr(SUBCLASS_ID));

			SubclassProc = null;
		}

		_root?.Dispose();
		_root = null;
	}

	private IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, UIntPtr subclassId, UIntPtr refData)
	{
		if (msg is WM_DPICHANGED_AFTERPARENT)
		{
			UpdateAvaloniaDpi(hWnd);
		}

		return UnmanagedMethods.DefSubclassProc(hWnd, msg, wParam, lParam);
	}

	private void UpdateAvaloniaDpi(IntPtr hwnd)
	{
		if (_root?.PlatformImpl is not { } impl) return;

		uint dpi = UnmanagedMethods.GetDpiForWindow(hwnd);
		double scaling = dpi / 96.0;

		Type type = impl.GetType().BaseType!;

		FieldInfo? dpiField = type.GetField("_dpi", BindingFlags.Instance | BindingFlags.NonPublic);
		FieldInfo? scalingField = type.GetField("_scaling", BindingFlags.Instance | BindingFlags.NonPublic);
		PropertyInfo? scalingChangedProperty = type.GetProperty("ScalingChanged", BindingFlags.Instance | BindingFlags.Public);
		PropertyInfo? resizedProperty = type.GetProperty("Resized", BindingFlags.Instance | BindingFlags.Public);

		if (dpiField == null || scalingField == null || scalingChangedProperty == null || resizedProperty == null)
		{
			// ignore
			return;
		}

		double currentScaling = (double)scalingField.GetValue(impl)!;

		if (Math.Abs(currentScaling - scaling) < 0.001) return;

		// Update Win32 DPI state.
		dpiField.SetValue(impl, dpi);
		scalingField.SetValue(impl, scaling);

		// Notify Avalonia about the scaling change.
		Action<double>? scalingChanged = scalingChangedProperty.GetValue(impl) as Action<double>;

		scalingChanged?.Invoke(scaling);

		// IMPORTANT: Notify Avalonia about the new client size.
		Size clientSize = (Size)type
			.GetProperty("ClientSize", BindingFlags.Instance | BindingFlags.Public)!
			.GetValue(impl)!;

		Action<Size, WindowResizeReason>? resized = resizedProperty.GetValue(impl) as Action<Size, WindowResizeReason>;

		resized?.Invoke(clientSize, WindowResizeReason.DpiChange);
	}
}
