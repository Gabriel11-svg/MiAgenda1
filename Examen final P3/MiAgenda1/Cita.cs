namespace MiAgenda.Models
{
    public class Cita
    {
        public int Id { get; set; }
        public Paciente Paciente { get; set; }  // Relación con paciente
        public string Motivo { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
