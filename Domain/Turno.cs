using System;

namespace Proyecto_Final.Domain
{
    public class Turno
    {
        public string DniPaciente { get; set; }
        public string MatriculaMedico { get; set; }
        public DateTime FechaHora { get; set; }
        public string Motivo { get; set; }
        public string Estado { get; set; } = "Pendiente";
    }
}
