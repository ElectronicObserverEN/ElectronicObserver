using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Threading;
using ElectronicObserver.Avalonia.UiBlocker.Resources;

namespace ElectronicObserver.Window.Dialog.UiBlocker;

public sealed partial class MouseHook : IDisposable
{
	private const int WH_MOUSE_LL = 14;

	private ManualResetEventSlim HookReady { get; } = new();
	private Thread HookThread { get; }
	private Dispatcher? HookDispatcher { get; set; }
	private IntPtr HookId { get; set; } = IntPtr.Zero;
	private LowLevelMouseProc Proc { get; }

	private Func<MouseMessage, RawPoint, bool> Filter { get; }
	private Win32Exception? HookStartupException { get; set; }
	private int _isDisposed;

	public MouseHook(Func<MouseMessage, RawPoint, bool> filter)
	{
		Proc = HookCallback;
		Filter = filter;

		HookThread = new(InstallAndRun)
		{
			IsBackground = true,
			Name = "UI blocker mouse hook",
		};

		HookThread.Start();
		HookReady.Wait();

		if (HookStartupException is not null)
		{
			HookReady.Dispose();
			Utility.Logger.Add(2, UiBlockerResources.Instance.MouseHookInstallFailed, HookStartupException);
		}
	}

	private void InstallAndRun()
	{
		Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
		HookId = SetWindowsHookExW(WH_MOUSE_LL, Proc, IntPtr.Zero, 0);
		if (HookId == IntPtr.Zero)
		{
			HookStartupException = new(Marshal.GetLastWin32Error());
			HookReady.Set();
			return;
		}

		HookDispatcher = dispatcher;
		HookReady.Set();

		try
		{
			Dispatcher.Run();
		}
		finally
		{
			Uninstall();
		}
	}

	private void Uninstall()
	{
		if (HookId == IntPtr.Zero) return;

		_ = UnhookWindowsHookEx(HookId);
		HookId = IntPtr.Zero;
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _isDisposed, 1) != 0) return;

		HookDispatcher?.BeginInvokeShutdown(DispatcherPriority.Send);
		if (Thread.CurrentThread != HookThread)
		{
			HookThread.Join();
		}

		HookReady.Dispose();
	}

	private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
	{
		if (nCode < 0)
		{
			return CallNextHookEx(HookId, nCode, wParam, lParam);
		}

		MouseMessage message = (MouseMessage)wParam;
		if (message is not (
			MouseMessage.WM_LBUTTONUP or
			MouseMessage.WM_LBUTTONDOWN or
			MouseMessage.WM_RBUTTONUP or
			MouseMessage.WM_RBUTTONDOWN or
			MouseMessage.WM_MBUTTONUP or
			MouseMessage.WM_MBUTTONDOWN or
			MouseMessage.WM_XBUTTONUP or
			MouseMessage.WM_XBUTTONDOWN))
		{
			return CallNextHookEx(HookId, nCode, wParam, lParam);
		}

		MsllHookStruct mouseInfo = Marshal.PtrToStructure<MsllHookStruct>(lParam);
		if (Filter(message, mouseInfo.Point))
		{
			// swallow event
			return 1;
		}

		return CallNextHookEx(HookId, nCode, wParam, lParam);
	}

	[LibraryImport("user32.dll", EntryPoint = "SetWindowsHookExW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	private static partial IntPtr SetWindowsHookExW(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

	[LibraryImport("user32.dll", EntryPoint = "UnhookWindowsHookEx")]
	[UnmanagedCallConv(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static partial bool UnhookWindowsHookEx(IntPtr hhk);

	[LibraryImport("user32.dll")]
	[UnmanagedCallConv(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
	private static partial IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

	private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);
}
