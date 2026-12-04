using System.Collections.Generic;
using System.Globalization;

namespace BoletaNova.Modelos
{
    /// <summary>
    /// Datos tal como los escribe el usuario en el formulario (texto sin convertir).
    /// FluentValidation revisa esta clase antes de crear o modificar un alumno.
    /// </summary>
    public class AlumnoEntrada
    {
        public string Nombre { get; set; }

        public string Grupo { get; set; }

        public string Calificacion1 { get; set; }

        public string Calificacion2 { get; set; }

        public string Calificacion3 { get; set; }

        public string Calificacion4 { get; set; }

        public string Calificacion5 { get; set; }

        public IEnumerable<string> ObtenerCalificaciones()
        {
            yield return Calificacion1;
            yield return Calificacion2;
            yield return Calificacion3;
            yield return Calificacion4;
            yield return Calificacion5;
        }

        /// <summary>
        /// Convierte un texto a número aceptando punto o coma decimal.
        /// </summary>
        public static bool IntentarConvertir(string texto, out double valor)
        {
            valor = 0;
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            string normalizado = texto.Trim().Replace(',', '.');
            return double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out valor);
        }

        public Alumno CrearAlumno(int id)
        {
            Alumno alumno = new Alumno
            {
                Id = id,
                Nombre = Nombre.Trim(),
                Grupo = Grupo.Trim().ToUpperInvariant()
            };

            foreach (string texto in ObtenerCalificaciones())
            {
                double valor;
                IntentarConvertir(texto, out valor);
                alumno.Calificaciones.Add(valor);
            }

            return alumno;
        }
    }
}
