using System.Runtime.InteropServices;

namespace POECraftMaster.Helper;

internal static partial class BackdropHelper
{
    // Accent blur is used because DwmEnableBlurBehindWindow no longer blurs on Windows 8+.
    // This optional Windows composition API may be unavailable; keep a tinted fallback.
    public static bool SetBlur(IntPtr windowHandle, bool enabled)
    {
        global::POECraftMaster.Helper.BackdropHelper.AccentPolicy policy = new AccentPolicy { State = enabled ? 3 : 0 }; // BLURBEHIND / DISABLED
        nint pointer = Marshal.AllocHGlobal(Marshal.SizeOf<AccentPolicy>());
        try
        {
            Marshal.StructureToPtr(policy, pointer, false);
            global::POECraftMaster.Helper.BackdropHelper.CompositionAttributeData data = new CompositionAttributeData
            {
                Attribute = 19, // WCA_ACCENT_POLICY
                Data = pointer,
                Size = (nuint)Marshal.SizeOf<AccentPolicy>()
            };
            return SetWindowCompositionAttribute(windowHandle, ref data);
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }
        finally
        {
            Marshal.FreeHGlobal(pointer);
        }
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowCompositionAttribute(IntPtr windowHandle,
        ref CompositionAttributeData data);
}
