namespace Dsw2026Ej8.Problema6
{
    public static class Extensions
    {
        public static string ToProductCode(this string code)
        {
            if (code == null)
                return "SIN-CODIGO";
            var trimmed = code.Trim();
            var upper = trimmed.ToUpper();
            var normalized = System.Text.RegularExpressions.Regex.Replace(upper, "\\s+", "-");
            return normalized;
        }
    }
}