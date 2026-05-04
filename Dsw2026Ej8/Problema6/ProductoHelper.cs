namespace Dsw2026Ej8.Problema6
{
    public class ProductoHelper
    {
        public string NormalizarCodigoProducto(string? code)
        {
            if (string.IsNullOrEmpty(code))
                return "SIN-CODIGO";
            return code.ToProductCode();
        }
    }
}