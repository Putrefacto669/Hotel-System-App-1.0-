namespace RoomDesk.Models
{
    public class Reservacion
    {
        public int Id { get; set; }
        public int HuespedId { get; set; }
        public int HabitacionId { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public string Estado { get; set; } = "Activa";
        public decimal Total { get; set; }
        public string Notas { get; set; } = string.Empty;

        public string NombreHuesped { get; set; } = string.Empty;
        public string NumeroHabitacion { get; set; } = string.Empty;
    }
}
