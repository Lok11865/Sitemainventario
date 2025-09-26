using System;

namespace Sistemainventario.Models
{
    public class Cliente
    {
        public int Id_cliente { get; set; }
        public string NIT { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime Fecha_registro { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
    }
}