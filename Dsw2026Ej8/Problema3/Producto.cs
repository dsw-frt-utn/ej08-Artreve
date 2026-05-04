namespace Dsw2026Ej8.Problema3
{
    public class Producto
    {
        public string Descripcion { get; private set; }
        public Producto(string descripcion)
        {
            Descripcion = descripcion;
        }
        public void CambiarDescripcion(string nuevaDescripcion)
        {
            Descripcion = nuevaDescripcion;
        }
    }
}