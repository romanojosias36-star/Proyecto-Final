using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace CentroMedico.Repositories
{
    public static class JsonHelper
    {
        private static readonly string BaseFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

        static JsonHelper()
        {
            Directory.CreateDirectory(BaseFolder);
        }

        // Rutas de archivos
        public static string PacientesPath => Path.Combine(BaseFolder, "pacientes.json");
        public static string MedicosPath => Path.Combine(BaseFolder, "medicos.json");
        public static string FichasPath => Path.Combine(BaseFolder, "fichas.json");
        public static string TurnosPath => Path.Combine(BaseFolder, "turnos.json");


        // lectura/escritura
        public static List<T> LeerLista<T>(string path)
        {
            if (!File.Exists(path)) return new List<T>();
            var json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json)) return new List<T>();
            var data = JsonConvert.DeserializeObject<List<T>>(json);
            return data ?? new List<T>();
        }

        public static void GuardarLista<T>(string path, List<T> items)
        {
            var json = JsonConvert.SerializeObject(items, (Newtonsoft.Json.Formatting)System.Xml.Formatting.Indented);
            File.WriteAllText(path, json);
        }
    }
}
