using System.Runtime.InteropServices;

namespace POECraftMaster.Helper;
internal static partial class BackdropHelper
{
    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy
    {
        public int State;
        public int Flags;
        public uint GradientColor;
        public int AnimationId;
    }
}