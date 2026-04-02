namespace DSW1_T1_SMITHTORRES_ALBERTOJESUS.Models
{
    public class CitasAnio
    {
        public int IdCita { get; set; }
        public DateOnly FecCita { get; set; }
        public TimeOnly HoraCita { get; set; }
        public string NomPaciente { get; set; } = string.Empty;
        public string NomMedico { get; set; } = string.Empty;
        public decimal CostoConsulta { get; set; }
        public string Estado { get; set; } = string.Empty;
        public bool EsControl { get; set; }
    }
}
