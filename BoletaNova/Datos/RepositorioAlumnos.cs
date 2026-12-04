using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using BoletaNova.Modelos;

namespace BoletaNova.Datos
{
    /// <summary>
    /// Guarda y carga la lista de alumnos en un archivo XML dentro de la carpeta
    /// %AppData%\BoletaNova, para que los datos no se pierdan al cerrar la aplicación.
    /// Los errores se lanzan como excepciones para que el formulario los muestre (US14).
    /// </summary>
    public class RepositorioAlumnos
    {
        private readonly XmlSerializer serializador = new XmlSerializer(typeof(List<Alumno>));

        public RepositorioAlumnos()
            : this(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "BoletaNova",
                "alumnos.xml"))
        {
        }

        public RepositorioAlumnos(string rutaArchivo)
        {
            RutaArchivo = rutaArchivo;
        }

        public string RutaArchivo { get; private set; }

        public List<Alumno> Cargar()
        {
            if (!File.Exists(RutaArchivo))
            {
                return new List<Alumno>();
            }

            using (FileStream flujo = File.OpenRead(RutaArchivo))
            {
                List<Alumno> alumnos = serializador.Deserialize(flujo) as List<Alumno>;
                return alumnos ?? new List<Alumno>();
            }
        }

        public void Guardar(List<Alumno> alumnos)
        {
            string carpeta = Path.GetDirectoryName(RutaArchivo);
            if (!string.IsNullOrEmpty(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            string temporal = RutaArchivo + ".tmp";
            using (FileStream flujo = File.Create(temporal))
            {
                serializador.Serialize(flujo, alumnos);
            }

            if (File.Exists(RutaArchivo))
            {
                File.Delete(RutaArchivo);
            }

            File.Move(temporal, RutaArchivo);
        }
    }
}
