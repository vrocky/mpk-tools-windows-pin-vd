using System.Runtime.InteropServices;
using WindowPin.Interop;

namespace WindowPin.Services;

/// <summary>
/// Helper class for pinning/unpinning windows to all virtual desktops.
/// Wraps Windows Virtual Desktop COM interfaces.
/// </summary>
internal sealed class VirtualDesktopPinHelper
{
    private static readonly Guid CLSID_ImmersiveShell =
        new("C2F03A33-21F5-47FA-B4BB-156362A2F239");

    private static readonly Guid SID_IApplicationViewCollection =
        new("1841C6D7-4F9D-42C0-AF41-8747538F10E5");

    private static readonly Guid SID_SVirtualDesktopPinnedApps =
        new("B5A399E7-1C87-46B8-88E9-FC5747B171BD");
    private static readonly Guid IID_IVirtualDesktopPinnedApps =
        new("4CE81583-1E4C-4632-A621-07A53543148F");

    private readonly IApplicationViewCollection _viewCollection;
    private readonly IVirtualDesktopPinnedApps _pinnedApps;
    private readonly AppLogger? _log;

    /// <exception cref="InvalidOperationException">
    /// Thrown when the shell COM objects cannot be obtained (unsupported OS version).
    /// </exception>
    public VirtualDesktopPinHelper(AppLogger? log = null)
    {
        _log = log;

        var clsid = CLSID_ImmersiveShell;
        var iidServiceProvider = new Guid("6D5140C1-7436-11CE-8034-00AA006009FA");

        int hr = Ole32.CoCreateInstance(
            ref clsid,
            IntPtr.Zero,
            Ole32.CLSCTX_SERVER,
            ref iidServiceProvider,
            out object shellObj);

        if (hr != 0)
            throw new InvalidOperationException(
                $"CoCreateInstance failed for ImmersiveShell (HRESULT=0x{hr:X8})");

        IntPtr pShell = Marshal.GetIUnknownForObject(shellObj);
        try
        {
            Guid iid = new Guid("6D5140C1-7436-11CE-8034-00AA006009FA");
            IntPtr pServiceProvider;
            hr = Marshal.QueryInterface(pShell, ref iid, out pServiceProvider);
            if (hr != 0)
                throw new InvalidOperationException(
                    $"QueryInterface for IServiceProvider failed (HRESULT=0x{hr:X8})");

            try
            {
                var shell = (Interop.IServiceProvider)Marshal.GetObjectForIUnknown(pServiceProvider);

                var sidViews = SID_IApplicationViewCollection;
                var iidViews = SID_IApplicationViewCollection;
                _viewCollection = (IApplicationViewCollection)shell.QueryService(
                    ref sidViews, ref iidViews);

                var sidPin = SID_SVirtualDesktopPinnedApps;
                var iidPin = IID_IVirtualDesktopPinnedApps;
                _pinnedApps = (IVirtualDesktopPinnedApps)shell.QueryService(
                    ref sidPin, ref iidPin);
            }
            finally
            {
                Marshal.Release(pServiceProvider);
            }
        }
        finally
        {
            Marshal.Release(pShell);
        }
    }

    /// <summary>Returns true if the window is pinned to all desktops.</summary>
    public bool IsWindowPinned(IntPtr hwnd)
    {
        if (_viewCollection.GetViewForHwnd(hwnd, out object view) != 0 || view is null)
            return false;
        _pinnedApps.IsViewPinned(view, out bool pinned);
        return pinned;
    }

    public void PinWindow(IntPtr hwnd)
    {
        if (_viewCollection.GetViewForHwnd(hwnd, out object view) == 0 && view is not null)
            _pinnedApps.PinView(view);
    }

    public void UnpinWindow(IntPtr hwnd)
    {
        if (_viewCollection.GetViewForHwnd(hwnd, out object view) == 0 && view is not null)
            _pinnedApps.UnpinView(view);
    }

    /// <summary>
    /// Pins the window if unpinned; unpins it if already pinned.
    /// Returns the new pinned state.
    /// </summary>
    public bool TogglePinWindow(IntPtr hwnd)
    {
        int hr = _viewCollection.GetViewForHwnd(hwnd, out object view);
        _log?.Info($"  GetViewForHwnd: HRESULT=0x{hr:X8}, view={view?.GetType().Name ?? "null"}");

        if (hr != 0 || view is null)
        {
            _log?.Warn($"  GetViewForHwnd failed: HRESULT=0x{hr:X8}");
            return false;
        }

        hr = _pinnedApps.IsViewPinned(view, out bool pinned);
        _log?.Info($"  IsViewPinned: HRESULT=0x{hr:X8}, current state={pinned}");

        if (pinned)
        {
            hr = _pinnedApps.UnpinView(view);
            _log?.Info($"  UnpinView: HRESULT=0x{hr:X8}");
        }
        else
        {
            hr = _pinnedApps.PinView(view);
            _log?.Info($"  PinView: HRESULT=0x{hr:X8}");
        }

        hr = _pinnedApps.IsViewPinned(view, out bool newPinned);
        _log?.Info($"  Final IsViewPinned: HRESULT=0x{hr:X8}, new state={newPinned}");

        return newPinned;
    }
}
