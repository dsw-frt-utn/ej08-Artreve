using Dsw2026Ej8.Problema1;
using Dsw2026Ej8.Problema2;
using Dsw2026Ej8.Problema3;
using Dsw2026Ej8.Problema4;
using Dsw2026Ej8.Problema5;

namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var helper = new ProductHelper();
            long code = 12345;
            string description = "Producto";
            decimal price = 1999.99m;
            string etiqueta = helper.ObtenerEtiquetaProducto(code, description, price);
            Console.WriteLine(etiqueta);

            var ventaHelper = new VentaHelper();
            long productCode = 1001;
            string productDescription = "Lapicera";
            int quantity = 3;
            decimal unitPrice = 50.5m;
            string resumen = ventaHelper.CrearResumenVenta(productCode, productDescription, quantity, unitPrice);
            Console.WriteLine(resumen);

            var producto = new Producto("Cuaderno");
            int valorOriginal = 10;
            var comparador = new Comparador();
            string resultado = comparador.CompararCopias(valorOriginal, producto);
            Console.WriteLine(resultado);

            var promedioHelper = new PromedioHelper();
            double promedio = promedioHelper.CalcularPromedio(8, null, 10);
            Console.WriteLine($"Promedio: {promedio}");

            var saleHelper = new SaleHelper();
            Sale retail = new RetailSale(1000m);
            Sale wholesale = new WholesaleSale(1000m);
            Console.WriteLine($"Importe final Retail: {saleHelper.ObtenerImporteFinal(retail)}");
            Console.WriteLine($"Importe final Wholesale: {saleHelper.ObtenerImporteFinal(wholesale)}");
        }
    }
}
