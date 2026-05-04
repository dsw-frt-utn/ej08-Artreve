namespace Dsw2026Ej8.Problema3
{
    public class Comparador
    {
        public string CompararCopias(int originalValue, Producto product)
        {
            int copiaValor = originalValue;
            copiaValor++;
            var copiaProducto = product;
            copiaProducto.CambiarDescripcion(product.Descripcion + " (modificado)");
            return $"{originalValue}-{copiaValor}-{copiaProducto.Descripcion}";
        }
    }
}