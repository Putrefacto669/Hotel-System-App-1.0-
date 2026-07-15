namespace RoomDesk.Models
{
    public class Habitacion
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Estado { get; set; } = "Disponible";
        public int Piso { get; set; }
        public int Capacidad { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}
