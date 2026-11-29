using System.Runtime.InteropServices;

namespace POECraftMaster.Helper;
/// <summary>
/// 窗口类,与窗口相关的所有方法
/// </summary>
public static partial class ScreenHelper
{
    [StructLayout(LayoutKind.Sequential)]
    public struct U32Point
    {
        public int x;
        public int y;
    }
}