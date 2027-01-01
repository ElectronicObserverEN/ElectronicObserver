namespace ElectronicObserver.Window.Dialog.UiBlocker;

public sealed class MouseFilterBounds(bool isVisible, double left, double top, double right, double bottom)
{
	public static MouseFilterBounds Hidden { get; } = new(false, 0, 0, 0, 0);

	public bool IsVisible { get; } = isVisible;
	public double Left { get; } = left;
	public double Top { get; } = top;
	public double Right { get; } = right;
	public double Bottom { get; } = bottom;
}
