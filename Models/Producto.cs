namespace Sistemainventario.Models
{
    public class Producto
    {
        public int Id_producto { get; set; }
        public int Id_categoria { get; set; }
        public string Nombre { get; set; }
        public int Stock { get; set; }
        public decimal Precio_actual { get; set; }
        public string Nombre_categoria { get; set; }
    }
}