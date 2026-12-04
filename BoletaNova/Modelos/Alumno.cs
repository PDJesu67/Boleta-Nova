using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace BoletaNova.Modelos
{
    /// <summary>
    /// Alumno registrado en Boleta Nova con sus cinco calificaciones.
    /// </summary>
    [Serializable]
    public class Alumno
    {
        public const int NumeroCalificaciones = 5;

        public Alumno()
        {
            Calificaciones = new List<double>();
        }

        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Grupo { get; set; }

        public List<double> Calificaciones { get; set; }

        [XmlIgnore]
        public double Promedio
        {
            get { return CalculadoraCalificaciones.CalcularPromedio(Calificaciones); }
        }

        [XmlIgnore]
        public string Estado
        {
            get { return CalculadoraCalificaciones.ObtenerEstado(Promedio); }
        }
    }

    /// <summary>
    /// Reglas de negocio para el promedio y el estado del alumno.
    /// </summary>
    public static class CalculadoraCalificaciones
    {
        public const string EstadoReprobado = "Reprobado";
        public const string EstadoAprobado = "Aprobado";
        public const string EstadoExcelente = "Excelente";

        public static double CalcularPromedio(IEnumerable<double> calificaciones)
        {
            if (calificaciones == null)
            {
                return 0;
            }

            List<double> lista = calificaciones.ToList();
            if (lista.Count == 0)
            {
                return 0;
            }

            return Math.Round(lista.Average(), 2, MidpointRounding.AwayFromZero);
        }

        public static string ObtenerEstado(double promedio)
        {
            if (promedio < 6)
            {
                return EstadoReprobado;
            }

            if (promedio < 9)
            {
                return EstadoAprobado;
            }

            return EstadoExcelente;
        }
    }
}
