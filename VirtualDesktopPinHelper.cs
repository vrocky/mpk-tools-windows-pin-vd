using System.Runtime.InteropServices;

namespace WindowPin;

// ──────────────────────────────────────────────────────────────────────────────
//  Internal Windows Virtual-Desktop COM interfaces (private / undocumented API)
//  Tested on Windows 10 1809+ and Windows 11.
//  The IApplicationView pointer is treated as opaque – we never call methods on
//  it directly, so no vtable layout is needed for that interface.
// ──────────────────────────────────────────────────────────────────────────────

// ── COM infrastructure ────────────────────────────────────────────────────────
internal static class Ole32
{
    [DllImport("ole32.dll")]
    public static extern int CoCreateInstance(
        ref Guid rclsid,
        IntPtr pUnkOuter,
        uint dwClsContext,
        ref Guid riid,
        [MarshalAs(UnmanagedType.Interface)] out object ppv);

    public const uint CLSCTX_INPROC_SERVER = 0x1;
    public const uint CLSCTX_LOCAL_SERVER = 0x4;
    public const uint CLSCTX_SERVER = CLSCTX_INPROC_SERVER | CLSCTX_LOCAL_SERVER;
}

/// <summary>Generic service provider interface (IServiceProvider).</summary>
[ComImport]
[Guid("6D5140C1-7436-11CE-8034-00AA006009FA")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IServiceProvider
{
    [return: MarshalAs(UnmanagedType.Interface)]
    object QueryService(ref Guid guidService, ref Guid riid);
}

/// <summary>
/// Provides GetViewForHwnd so we can obtain the IApplicationView for a HWND.
/// SID and IID are THE SAME: {1841C6D7-4F9D-42C0-AF41-8747538F10E5}
/// </summary>
[ComImport]
[Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IApplicationViewCollection
{
    // vtable slot 0
    [PreserveSig] int GetViews([MarshalAs(UnmanagedType.IUnknown)] out object views);
    // vtable slot 1
    [PreserveSig] int GetViewsByZOrder([MarshalAs(UnmanagedType.IUnknown)] out object views);
    // vtable slot 2
    [PreserveSig] int GetViewsByAppUserModelId(
        [MarshalAs(UnmanagedType.LPWStr)] string id,
        [MarshalAs(UnmanagedType.IUnknown)] out object views);
    // vtable slot 3  ← the one we actually use
    [PreserveSig] int GetViewForHwnd(
        IntPtr hwnd,
        [MarshalAs(UnmanagedType.IUnknown)] out object view);
}

/// <summary>
/// Pins / unpins an IApplicationView to/from all virtual desktops.
/// IID: {4CE81583-1E4C-4632-A621-07A53543148F}
/// SID: {B5A399E7-1C87-46B8-88E9-FC5747B171BD}
/// </summary>
[ComImport]
[Guid("4CE81583-1E4C-4632-A621-07A53543148F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IVirtualDesktopPinnedApps
{
    // vtable slot 0
    [PreserveSig] int IsAppIdPinned(
        [MarshalAs(UnmanagedType.LPWStr)] string appId,
        [MarshalAs(UnmanagedType.Bool)] out bool isPinned);
    // vtable slot 1
    [PreserveSig] int PinAppID([MarshalAs(UnmanagedType.LPWStr)] string appId);
    // vtable slot 2
    [PreserveSig] int UnpinAppID([MarshalAs(UnmanagedType.LPWStr)] string appId);
    // vtable slot 3  ← used
    [PreserveSig] int IsViewPinned(
        [MarshalAs(UnmanagedType.IUnknown)] object view,
        [MarshalAs(UnmanagedType.Bool)] out bool isPinned);
    // vtable slot 4  ← used
    [PreserveSig] int PinView([MarshalAs(UnmanagedType.IUnknown)] object view);
    // vtable slot 5  ← used
    [PreserveSig] int UnpinView([MarshalAs(UnmanagedType.IUnknown)] object view);
}

// ──────────────────────────────────────────────────────────────────────────────

internal sealed class VirtualDesktopPinHelper
{
    private static readonly Guid CLSID_ImmersiveShell =
        new("C2F03A33-21F5-47FA-B4BB-156362A2F239");

    // For IApplicationViewCollection: SID and IID are THE SAME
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
        
        // CoCreateInstance matching AHK: CLSID + IServiceProvider IID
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

        // Use Marshal.GetComInterfaceForObject to properly marshal to IServiceProvider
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
                var shell = (IServiceProvider)Marshal.GetObjectForIUnknown(pServiceProvider);

                // Static readonly fields cannot be passed as ref; copy to locals first.
                // For IApplicationViewCollection: SID and IID are identical
                var sidViews = SID_IApplicationViewCollection;
                var iidViews = SID_IApplicationViewCollection; // SAME as SID!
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

    /// <summary>Returns true if <paramref name="hwnd"/> is pinned to all desktops.</summary>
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

        // Re-check the actual new state instead of assuming !pinned
        hr = _pinnedApps.IsViewPinned(view, out bool newPinned);
        _log?.Info($"  Final IsViewPinned: HRESULT=0x{hr:X8}, new state={newPinned}");

        return newPinned;
    }
}
