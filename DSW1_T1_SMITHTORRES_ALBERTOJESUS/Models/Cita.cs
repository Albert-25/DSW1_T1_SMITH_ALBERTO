namespace DSW1_T1_SMITHTORRES_ALBERTOJESUS.Models
{
    public class Cita
    {
        public string IdCita { get; set; } = string.Empty;
        public DateOnly FecCita { get; set; }
        public TimeOnly HoraCita { get; set; }
        public decimal CostoConsulta { get; set; }
        public string Estado { get; set; } = string.Empty;
        public bool EsControl { get; set; }
        public string Observacion { get; set; } = string.Empty;
        public string IdPaciente { get; set; } = string.Empty;
        public string IdMedico { get; set; } = string.Empty;

        public string NomPaciente { get; set; } = string.Empty;
        public string NomMedico { get; set; } = string.Empty;
    }
}
