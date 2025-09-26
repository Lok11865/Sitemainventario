using System;

namespace Stremainventario.Models
{
    public class Compra
    {
        public int Id_compra { get; set; }
        public int Id_cliente { get; set; }
        public DateTime Fecha_compra { get; set; }
        public string Nombre_cliente { get; set; }
        public decimal Total { get; set; }
    }
}