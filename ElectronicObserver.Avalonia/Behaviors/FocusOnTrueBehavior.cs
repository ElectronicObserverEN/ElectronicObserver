using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace ElectronicObserver.Avalonia.Behaviors;

public class FocusOnTrueBehavior
{
	public static readonly AttachedProperty<bool> IsActiveProperty =
		AvaloniaProperty.RegisterAttached<FocusOnTrueBehavior, Control, bool>("IsActive");

	public static readonly AttachedProperty<Control?> ReturnFocusToProperty =
		AvaloniaProperty.RegisterAttached<FocusOnTrueBehavior, Control, Control?>("ReturnFocusTo");

	static FocusOnTrueBehavior()
	{
		IsActiveProperty.Changed.AddClassHandler<Control>((control, e) =>
		{
			if (e.NewValue is true)
			{
				Dispatcher.UIThread.Post(() =>
				{
					control.Focus();

					if (control is TextBox textBox)
					{
						textBox.SelectAll();
					}
				});
			}
			else
			{
				Control? target = GetReturnFocusTo(control);

				if (target is not null)
				{
					Dispatcher.UIThread.Post(() => target.Focus());
				}
			}
		});
	}

	public static bool GetIsActive(Control control)
		=> control.GetValue(IsActiveProperty);

	public static void SetIsActive(Control control, bool value)
		=> control.SetValue(IsActiveProperty, value);

	public static Control? GetReturnFocusTo(Control control)
		=> control.GetValue(ReturnFocusToProperty);

	public static void SetReturnFocusTo(Control control, Control? value)
		=> control.SetValue(ReturnFocusToProperty, value);
}
