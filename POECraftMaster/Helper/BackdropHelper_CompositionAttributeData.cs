using System.Runtime.InteropServices;

namespace POECraftMaster.Helper;
internal static partial class BackdropHelper
{
    [StructLayout(LayoutKind.Sequential)]
    private struct CompositionAttributeData
    {
        public int Attribute;
        public IntPtr Data;
        public nuint Size;
    }
}