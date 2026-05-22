using System.Runtime.InteropServices;

namespace WindowPin.Interop;

// ──────────────────────────────────────────────────────────────────────────────
//  Windows Virtual-Desktop COM interfaces (undocumented API)
//  Tested on Windows 10 1809+ and Windows 11.
// ──────────────────────────────────────────────────────────────────────────────

/// <summary>COM infrastructure for OLE32 operations.</summary>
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
/// Provides GetViewForHwnd to obtain the IApplicationView for a HWND.
/// SID and IID: {1841C6D7-4F9D-42C0-AF41-8747538F10E5}
/// </summary>
[ComImport]
[Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IApplicationViewCollection
{
    [PreserveSig] int GetViews([MarshalAs(UnmanagedType.IUnknown)] out object views);
    [PreserveSig] int GetViewsByZOrder([MarshalAs(UnmanagedType.IUnknown)] out object views);
    [PreserveSig] int GetViewsByAppUserModelId(
        [MarshalAs(UnmanagedType.LPWStr)] string id,
        [MarshalAs(UnmanagedType.IUnknown)] out object views);
    [PreserveSig] int GetViewForHwnd(
        IntPtr hwnd,
        [MarshalAs(UnmanagedType.IUnknown)] out object view);
}

/// <summary>
/// Pins/unpins an IApplicationView to/from all virtual desktops.
/// IID: {4CE81583-1E4C-4632-A621-07A53543148F}
/// SID: {B5A399E7-1C87-46B8-88E9-FC5747B171BD}
/// </summary>
[ComImport]
[Guid("4CE81583-1E4C-4632-A621-07A53543148F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IVirtualDesktopPinnedApps
{
    [PreserveSig] int IsAppIdPinned(
        [MarshalAs(UnmanagedType.LPWStr)] string appId,
        [MarshalAs(UnmanagedType.Bool)] out bool isPinned);
    [PreserveSig] int PinAppID([MarshalAs(UnmanagedType.LPWStr)] string appId);
    [PreserveSig] int UnpinAppID([MarshalAs(UnmanagedType.LPWStr)] string appId);
    [PreserveSig] int IsViewPinned(
        [MarshalAs(UnmanagedType.IUnknown)] object view,
        [MarshalAs(UnmanagedType.Bool)] out bool isPinned);
    [PreserveSig] int PinView([MarshalAs(UnmanagedType.IUnknown)] object view);
    [PreserveSig] int UnpinView([MarshalAs(UnmanagedType.IUnknown)] object view);
}
