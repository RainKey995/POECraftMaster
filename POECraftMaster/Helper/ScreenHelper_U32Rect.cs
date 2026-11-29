using System.Runtime.InteropServices;

namespace POECraftMaster.Helper;
/// <summary>
/// 窗口类,与窗口相关的所有方法
/// </summary>
public static partial class ScreenHelper
{
    [StructLayout(LayoutKind.Sequential)]
    public struct U32Rect
    {
        public int left;
        public int top;
        public int right;
        public int bottom;
        public int Width => right - left;
        public int Height => bottom - top;
    }
}