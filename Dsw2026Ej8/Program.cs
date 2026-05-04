using Dsw2026Ej8.Problema1;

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
        }
    }
}
