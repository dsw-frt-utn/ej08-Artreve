namespace Dsw2026Ej8.Problema2
{
    public class VentaHelper
    {
        public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {
            var resumen = new
            {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                Total = (quantity > 0) ? quantity * unitPrice : 0m
            };
            return $"{resumen.Code}-{resumen.Description}-{resumen.Total}";
        }
    }
}