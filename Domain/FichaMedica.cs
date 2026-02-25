using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Final.Domain
{
    public class FichaMedica
    {
        public string DniPaciente { get; set; }
        public List<string> HistorialConsultas { get; set; } = new List<string>();
        public List<string> Diagnosticos { get; set; } = new List<string>();
        public List<string> Prescripciones { get; set; } = new List<string>();
        public string Observaciones { get; set; } = "";
    }
}
