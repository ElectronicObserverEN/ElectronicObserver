using System.Windows;
using System.Windows.Threading;
using Microsoft.Xaml.Behaviors;

namespace ElectronicObserver.Behaviors;

/// <summary>
/// Moves keyboard focus to <see cref="TargetObject"/>, or to <see cref="FallbackTarget"/> if the target isn't visible.
/// <see cref="CallMethodAction"/> can't be used for this as <see cref="UIElement.Focus"/> returns a bool.
/// Focus is applied after pending layout/binding updates, so a target that is being shown by the same trigger can receive it.
/// </summary>
public class FocusAction : TriggerAction<DependencyObject>
{
	public static readonly DependencyProperty TargetObjectProperty = DependencyProperty.Register(
		nameof(TargetObject), typeof(UIElement), typeof(FocusAction), new PropertyMetadata(default(UIElement)));

	public static readonly DependencyProperty FallbackTargetProperty = DependencyProperty.Register(
		nameof(FallbackTarget), typeof(UIElement), typeof(FocusAction), new PropertyMetadata(default(UIElement)));

	public UIElement? TargetObject
	{
		get => (UIElement?)GetValue(TargetObjectProperty);
		set => SetValue(TargetObjectProperty, value);
	}

	public UIElement? FallbackTarget
	{
		get => (UIElement?)GetValue(FallbackTargetProperty);
		set => SetValue(FallbackTargetProperty, value);
	}

	protected override void Invoke(object parameter)
	{
		UIElement? target = TargetObject;
		UIElement? fallback = FallbackTarget;

		Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
		{
			if (target is { IsVisible: true })
			{
				target.Focus();
				(target as System.Windows.Controls.TextBox)?.SelectAll();
			}
			else
			{
				fallback?.Focus();
			}
		});
	}
}
