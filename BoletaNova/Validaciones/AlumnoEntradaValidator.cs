using System;
using System.Linq.Expressions;
using BoletaNova.Modelos;
using FluentValidation;

namespace BoletaNova.Validaciones
{
    /// <summary>
    /// Reglas de validación de Boleta Nova (US11 y US12):
    /// ningún campo vacío y calificaciones numéricas entre 0 y 10.
    /// </summary>
    public class AlumnoEntradaValidator : AbstractValidator<AlumnoEntrada>
    {
        public const double CalificacionMinima = 0;
        public const double CalificacionMaxima = 10;

        public AlumnoEntradaValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del alumno es obligatorio.")
                .MaximumLength(80).WithMessage("El nombre no puede tener más de 80 caracteres.");

            RuleFor(x => x.Grupo)
                .NotEmpty().WithMessage("El grupo es obligatorio.")
                .MaximumLength(15).WithMessage("El grupo no puede tener más de 15 caracteres.");

            ReglaCalificacion(x => x.Calificacion1, 1);
            ReglaCalificacion(x => x.Calificacion2, 2);
            ReglaCalificacion(x => x.Calificacion3, 3);
            ReglaCalificacion(x => x.Calificacion4, 4);
            ReglaCalificacion(x => x.Calificacion5, 5);
        }

        private void ReglaCalificacion(Expression<Func<AlumnoEntrada, string>> propiedad, int numero)
        {
            RuleFor(propiedad)
                .NotEmpty().WithMessage(string.Format("La calificación {0} es obligatoria.", numero))
                .Must(EsNumero).WithMessage(string.Format("La calificación {0} debe ser un número.", numero))
                .Must(EstaEnRango).WithMessage(string.Format("La calificación {0} debe estar entre 0 y 10.", numero));
        }

        private static bool EsNumero(string texto)
        {
            double valor;
            return AlumnoEntrada.IntentarConvertir(texto, out valor);
        }

        private static bool EstaEnRango(string texto)
        {
            double valor;
            return AlumnoEntrada.IntentarConvertir(texto, out valor)
                && valor >= CalificacionMinima
                && valor <= CalificacionMaxima;
        }
    }
}
