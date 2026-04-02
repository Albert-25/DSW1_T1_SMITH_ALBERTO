using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using DSW1_T1_SMITHTORRES_ALBERTOJESUS.Models;

namespace DSW1_T1_SMITHTORRES_ALBERTOJESUS.Controllers
{
    public class CitasController : Controller
    {
        private readonly string _connectionString;
        private readonly string _connectionString2;

        public CitasController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicaDB")!;
            _connectionString2 = configuration.GetConnectionString("BDCLINICA2026")!;
        }

        private IEnumerable<CitasAnio> ListarCitasAnio(int year)
        {
            var lista = new List<CitasAnio>();
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_ListarCitasAnio", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@year", year);
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new CitasAnio
                {
                    IdCita = reader.GetInt32(0),
                    FecCita = DateOnly.FromDateTime(reader.GetDateTime(1)),
                    HoraCita = TimeOnly.FromTimeSpan(reader.GetTimeSpan(2)),
                    NomPaciente = reader.GetString(3),
                    NomMedico = reader.GetString(4),
                    CostoConsulta = reader.GetDecimal(5),
                    Estado = reader.GetString(6),
                    EsControl = reader.GetBoolean(7)
                });
            }
            return lista;
        }

        public IActionResult Index(int year = 0, int page = 1)
        {
            if (year == 0)
                year = DateTime.Now.Year;

            const int pageSize = 10;

            var registros = ListarCitasAnio(year).ToList();
            int totalRegistros = registros.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);

            if (page < 1) page = 1;
            if (page > totalPaginas && totalPaginas > 0) page = totalPaginas;

            var registrosPagina = registros
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Year = year;
            ViewBag.Page = page;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;

            return View(registrosPagina);
        }

        private IEnumerable<Paciente> ListarPacientes()
        {
            var lista = new List<Paciente>();
            using var connection = new SqlConnection(_connectionString2);
            using var command = new SqlCommand("sp_ListarPacientes", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                lista.Add(new Paciente
                {
                    IdPaciente = reader.GetString(0).Trim(),
                    NomPaciente = reader.GetString(1)
                });
            return lista;
        }

        private IEnumerable<Medico> ListarMedicos()
        {
            var lista = new List<Medico>();
            using var connection = new SqlConnection(_connectionString2);
            using var command = new SqlCommand("sp_ListarMedicos", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                lista.Add(new Medico
                {
                    IdMedico = reader.GetString(0).Trim(),
                    NomMedico = reader.GetString(1),
                    Especialidad = reader.GetString(2)
                });
            return lista;
        }

        private IEnumerable<Cita> ListarCitas()
        {
            var lista = new List<Cita>();
            using var connection = new SqlConnection(_connectionString2);
            using var command = new SqlCommand("sp_ListarCitas", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                lista.Add(new Cita
                {
                    IdCita = reader.GetString(0).Trim(),
                    FecCita = DateOnly.FromDateTime(reader.GetDateTime(1)),
                    HoraCita = TimeOnly.FromTimeSpan(reader.GetTimeSpan(2)),
                    NomPaciente = reader.GetString(3),
                    NomMedico = reader.GetString(4),
                    CostoConsulta = reader.GetDecimal(5),
                    Estado = reader.GetString(6),
                    EsControl = reader.GetBoolean(7),
                    Observacion = reader.IsDBNull(8) ? "" : reader.GetString(8),
                    IdPaciente = reader.GetString(9).Trim(),
                    IdMedico = reader.GetString(10).Trim()
                });
            return lista;
        }

        private string InsertarCita(Cita cita)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString2);
                using var command = new SqlCommand("sp_InsertarCita", connection);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@id_cita", cita.IdCita.Trim());
                command.Parameters.AddWithValue("@fec_cita", cita.FecCita.ToDateTime(TimeOnly.MinValue));
                command.Parameters.AddWithValue("@hora_cita", cita.HoraCita.ToTimeSpan());
                command.Parameters.AddWithValue("@costo_consulta", cita.CostoConsulta);
                command.Parameters.AddWithValue("@estado", cita.Estado);
                command.Parameters.AddWithValue("@es_control", cita.EsControl);
                command.Parameters.AddWithValue("@observacion", cita.Observacion ?? "");
                command.Parameters.AddWithValue("@id_paciente", cita.IdPaciente.Trim());
                command.Parameters.AddWithValue("@id_medico", cita.IdMedico.Trim());
                connection.Open();
                command.ExecuteNonQuery();
                return "Cita registrada correctamente.";
            }
            catch (Exception ex)
            {
                return $"Error al registrar: {ex.Message}";
            }
        }

        public IActionResult Agregar()
        {
            ViewBag.Pacientes = new SelectList(ListarPacientes(), "IdPaciente", "NomPaciente");
            ViewBag.Medicos = new SelectList(ListarMedicos(), "IdMedico", "NomMedico");
            ViewBag.Citas = ListarCitas().ToList();
            ViewBag.Mensaje = "";
            return View();
        }

        [HttpPost]
        public IActionResult Agregar(Cita cita)
        {
            string mensaje = InsertarCita(cita);
            ViewBag.Pacientes = new SelectList(ListarPacientes(), "IdPaciente", "NomPaciente");
            ViewBag.Medicos = new SelectList(ListarMedicos(), "IdMedico", "NomMedico");
            ViewBag.Citas = ListarCitas().ToList();
            ViewBag.Mensaje = mensaje;
            return View();
        }
    }
}
