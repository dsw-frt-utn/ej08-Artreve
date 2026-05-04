namespace Dsw2026Ej8.Problema5
{
    public class SaleHelper
    {
        public decimal ObtenerImporteFinal(Sale sale)
        {
            return sale.CalculateTotal();
        }
    }
}