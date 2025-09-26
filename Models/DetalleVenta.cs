namespace Sistemainventario.Models
{
    public class DetalleVenta
    {
        public int Id_detalle { get; set; }
        public int Id_compra { get; set; }
        public int Id_producto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio_unitario { get; set; }
        public string Nombre_producto { get; set; }
        public decimal Subtotal { get; set; }
    }
}