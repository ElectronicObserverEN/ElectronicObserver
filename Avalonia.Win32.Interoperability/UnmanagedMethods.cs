using System;
using System.Runtime.InteropServices;

namespace Avalonia.Win32.Interoperability;

public delegate IntPtr SubclassProc(
	IntPtr hWnd,
	uint uMsg,
	IntPtr wParam,
	IntPtr lParam,
	UIntPtr uIdSubclass,
	UIntPtr dwRefData);

internal static partial class UnmanagedMethods
{
	[LibraryImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static partial bool SetParent(IntPtr hWnd, IntPtr hWndNewParent);

	[LibraryImport("user32.dll", EntryPoint = "SetWindowLongA", SetLastError = true)]
	public static partial uint SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

	[LibraryImport("comctl32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static partial bool SetWindowSubclass(
		IntPtr hWnd,
		SubclassProc callback,
		UIntPtr subclassId,
		UIntPtr refData);

	[LibraryImport("comctl32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static partial bool RemoveWindowSubclass(
		IntPtr hWnd,
		SubclassProc callback,
		UIntPtr subclassId);

	[LibraryImport("comctl32.dll")]
	public static partial IntPtr DefSubclassProc(
		IntPtr hWnd,
		uint uMsg,
		IntPtr wParam,
		IntPtr lParam);

	[LibraryImport("user32.dll")]
	public static partial uint GetDpiForWindow(IntPtr hWnd);
}
