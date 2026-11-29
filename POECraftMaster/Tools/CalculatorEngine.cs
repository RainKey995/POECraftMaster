using System.Globalization;

namespace POECraftMaster.Tools;

internal static partial class CalculatorEngine
{
    public static bool TryEvaluate(string expression, out decimal result, out string error)
    {
        result = 0;
        try
        {
            if (string.IsNullOrWhiteSpace(expression)) throw new FormatException("请输入算式。");
            if (expression.Length > 256) throw new FormatException("算式最多支持 256 个字符。");
            result = new Parser(expression.Replace('×', '*').Replace('÷', '/').Replace('−', '-')).Evaluate();
            error = "";
            return true;
        }
        catch (FormatException e) { error = e.Message; }
        catch (DivideByZeroException) { error = "不能除以零。"; }
        catch (OverflowException) { error = "计算结果超出范围。"; }
        return false;
    }

    public static string Format(decimal value) => value.ToString("G29", CultureInfo.InvariantCulture);
}
