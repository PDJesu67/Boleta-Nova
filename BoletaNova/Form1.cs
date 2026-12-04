using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BoletaNova.Datos;
using BoletaNova.Exportacion;
using BoletaNova.Modelos;
using BoletaNova.Validaciones;

namespace BoletaNova
{
    /// <summary>
    /// Pantalla principal de Boleta Nova: registro de calificaciones (US11 a US18).
    /// </summary>
    public partial class Form1 : Form
    {
        // US11 y US12: FluentValidation valida los datos antes de registrar o modificar.
        private readonly IValidator<AlumnoEntrada> validador = new AlumnoEntradaValidator();

        private readonly RepositorioAlumnos repositorio = new RepositorioAlumnos();
        private readonly Dictionary<string, Control> controlesPorPropiedad;
        private List<Alumno> alumnos = new List<Alumno>();
        private bool cargandoSeleccion;
        private Font fuenteEstado;

        private static readonly Color ColorReprobado = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorAprobado = Color.FromArgb(15, 118, 110);
        private static readonly Color ColorExcelente = Color.FromArgb(245, 158, 11);
        private static readonly Color ColorSinCalcular = Color.FromArgb(148, 163, 184);

        public Form1()
        {
            InitializeComponent();

            controlesPorPropiedad = new Dictionary<string, Control>
            {
                { "Nombre", txtNombre },
                { "Grupo", txtGrupo },
                { "Calificacion1", txtCal1 },
                { "Calificacion2", txtCal2 },
                { "Calificacion3", txtCal3 },
                { "Calificacion4", txtCal4 },
                { "Calificacion5", txtCal5 }
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarAlumnos();
            MostrarAlumnos(alumnos);
            LimpiarFormulario();
        }

        // ------------------------------------------------------------------
        // Botones
        // ------------------------------------------------------------------

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            AlumnoEntrada entrada = LeerEntrada();
            ValidationResult resultado = validador.Validate(entrada);

            if (!resultado.IsValid)
            {
                MostrarErrores(resultado);
                return;
            }

            errorProvider.Clear();
            int siguienteId = alumnos.Count == 0 ? 1 : alumnos.Max(a => a.Id) + 1;
            Alumno alumno = entrada.CrearAlumno(siguienteId);

            if (alumnos.Any(a => string.Equals(a.Nombre, alumno.Nombre, StringComparison.OrdinalIgnoreCase)
                              && string.Equals(a.Grupo, alumno.Grupo, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    "Ya existe un alumno con ese nombre en el grupo " + alumno.Grupo + ".",
                    "Alumno repetido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            alumnos.Add(alumno);
            if (GuardarAlumnos())
            {
                MostrarAlumnos(alumnos);
                SeleccionarAlumno(alumno.Id);
                MessageBox.Show(
                    string.Format(CultureInfo.CurrentCulture,
                        "Alumno registrado correctamente.\n\nPromedio: {0:0.00}\nEstado: {1}",
                        alumno.Promedio, alumno.Estado),
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            else
            {
                alumnos.Remove(alumno);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            Alumno seleccionado = ObtenerAlumnoSeleccionado();
            if (seleccionado == null)
            {
                MessageBox.Show(
                    "Selecciona en la tabla al alumno que quieres modificar.",
                    "Ningún alumno seleccionado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            AlumnoEntrada entrada = LeerEntrada();
            ValidationResult resultado = validador.Validate(entrada);
            if (!resultado.IsValid)
            {
                MostrarErrores(resultado);
                return;
            }

            errorProvider.Clear();
            Alumno actualizado = entrada.CrearAlumno(seleccionado.Id);
            int indice = alumnos.IndexOf(seleccionado);
            alumnos[indice] = actualizado;

            if (GuardarAlumnos())
            {
                MostrarAlumnos(alumnos);
                SeleccionarAlumno(actualizado.Id);
                MessageBox.Show(
                    "Los datos de " + actualizado.Nombre + " se modificaron correctamente.",
                    "Modificación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                alumnos[indice] = seleccionado;
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            Alumno seleccionado = ObtenerAlumnoSeleccionado();
            if (seleccionado == null)
            {
                MessageBox.Show(
                    "Selecciona en la tabla al alumno que quieres eliminar.",
                    "Ningún alumno seleccionado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // US13: confirmación antes de eliminar.
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar a " + seleccionado.Nombre + " (grupo " + seleccionado.Grupo + ")?\n\n"
                + "Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            int indice = alumnos.IndexOf(seleccionado);
            alumnos.RemoveAt(indice);
            if (GuardarAlumnos())
            {
                MostrarAlumnos(alumnos);
                LimpiarFormulario();
                MessageBox.Show(
                    "El alumno se eliminó correctamente.",
                    "Alumno eliminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                alumnos.Insert(indice, seleccionado);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void BtnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            MostrarAlumnos(alumnos);
        }

        private void TxtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Buscar();
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            if (alumnos.Count == 0)
            {
                MessageBox.Show(
                    "No hay alumnos registrados para exportar.",
                    "Exportar a Excel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Title = "Exportar calificaciones a Excel";
                dialogo.Filter = "Libro de Excel (*.xlsx)|*.xlsx";
                dialogo.FileName = "Calificaciones_BoletaNova_" + DateTime.Now.ToString("yyyy-MM-dd") + ".xlsx";
                dialogo.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (dialogo.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                // US14: manejo de excepciones al exportar.
                try
                {
                    ExportadorExcel.Exportar(dialogo.FileName, alumnos);
                    MessageBox.Show(
                        "Se exportaron " + alumnos.Count + " alumnos a:\n" + dialogo.FileName,
                        "Exportación exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (IOException ex)
                {
                    MessageBox.Show(
                        "No se pudo crear el archivo. Si está abierto en Excel, ciérralo e intenta de nuevo.\n\nDetalle: " + ex.Message,
                        "Error al exportar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException ex)
                {
                    MessageBox.Show(
                        "No tienes permiso para guardar en esa carpeta. Elige otra ubicación.\n\nDetalle: " + ex.Message,
                        "Error al exportar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ocurrió un error inesperado al exportar.\n\nDetalle: " + ex.Message,
                        "Error al exportar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // ------------------------------------------------------------------
        // Tabla
        // ------------------------------------------------------------------

        private void DgvAlumnos_SelectionChanged(object sender, EventArgs e)
        {
            if (cargandoSeleccion)
            {
                return;
            }

            Alumno seleccionado = ObtenerAlumnoSeleccionado();
            if (seleccionado == null)
            {
                return;
            }

            errorProvider.Clear();
            txtNombre.Text = seleccionado.Nombre;
            txtGrupo.Text = seleccionado.Grupo;
            TextBox[] cajas = CajasDeCalificacion();
            for (int i = 0; i < cajas.Length; i++)
            {
                double valor = i < seleccionado.Calificaciones.Count ? seleccionado.Calificaciones[i] : 0;
                cajas[i].Text = valor.ToString("0.##", CultureInfo.InvariantCulture);
            }
        }

        private void DgvAlumnos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvAlumnos.Columns[e.ColumnIndex].Name != colEstado.Name || e.Value == null)
            {
                return;
            }

            Color color = ColorDeEstado(e.Value.ToString());
            e.CellStyle.ForeColor = color;
            e.CellStyle.SelectionForeColor = color;
            if (fuenteEstado == null)
            {
                fuenteEstado = new Font(dgvAlumnos.Font, FontStyle.Bold);
            }

            e.CellStyle.Font = fuenteEstado;
        }

        private void TxtCalificacion_TextChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }

        // ------------------------------------------------------------------
        // Métodos de apoyo
        // ------------------------------------------------------------------

        private AlumnoEntrada LeerEntrada()
        {
            return new AlumnoEntrada
            {
                Nombre = txtNombre.Text,
                Grupo = txtGrupo.Text,
                Calificacion1 = txtCal1.Text,
                Calificacion2 = txtCal2.Text,
                Calificacion3 = txtCal3.Text,
                Calificacion4 = txtCal4.Text,
                Calificacion5 = txtCal5.Text
            };
        }

        private TextBox[] CajasDeCalificacion()
        {
            return new[] { txtCal1, txtCal2, txtCal3, txtCal4, txtCal5 };
        }

        /// <summary>
        /// US15 y US16: ícono rojo junto a cada campo con error y MessageBox de advertencia.
        /// </summary>
        private void MostrarErrores(ValidationResult resultado)
        {
            errorProvider.Clear();
            Control primero = null;

            foreach (ValidationFailure error in resultado.Errors)
            {
                Control control;
                if (controlesPorPropiedad.TryGetValue(error.PropertyName, out control))
                {
                    errorProvider.SetError(control, error.ErrorMessage);
                    if (primero == null)
                    {
                        primero = control;
                    }
                }
            }

            string mensaje = string.Join("\n", resultado.Errors.Select(er => "• " + er.ErrorMessage));
            MessageBox.Show(
                "Revisa los siguientes datos:\n\n" + mensaje,
                "Datos incompletos o incorrectos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            if (primero != null)
            {
                primero.Focus();
            }
        }

        private void ActualizarVistaPrevia()
        {
            List<double> valores = new List<double>();
            foreach (TextBox caja in CajasDeCalificacion())
            {
                double valor;
                if (AlumnoEntrada.IntentarConvertir(caja.Text, out valor)
                    && valor >= AlumnoEntradaValidator.CalificacionMinima
                    && valor <= AlumnoEntradaValidator.CalificacionMaxima)
                {
                    valores.Add(valor);
                }
            }

            if (valores.Count < Alumno.NumeroCalificaciones)
            {
                lblPromedio.Text = "0.00";
                lblEstado.Text = "Sin calcular";
                lblEstado.BackColor = ColorSinCalcular;
                return;
            }

            double promedio = CalculadoraCalificaciones.CalcularPromedio(valores);
            string estado = CalculadoraCalificaciones.ObtenerEstado(promedio);
            lblPromedio.Text = promedio.ToString("0.00", CultureInfo.InvariantCulture);
            lblEstado.Text = estado;
            lblEstado.BackColor = ColorDeEstado(estado);
        }

        private static Color ColorDeEstado(string estado)
        {
            if (estado == CalculadoraCalificaciones.EstadoReprobado)
            {
                return ColorReprobado;
            }

            if (estado == CalculadoraCalificaciones.EstadoExcelente)
            {
                return ColorExcelente;
            }

            if (estado == CalculadoraCalificaciones.EstadoAprobado)
            {
                return ColorAprobado;
            }

            return ColorSinCalcular;
        }

        private void Buscar()
        {
            string texto = txtBuscar.Text.Trim();
            if (texto.Length == 0)
            {
                MostrarAlumnos(alumnos);
                return;
            }

            List<Alumno> encontrados = alumnos
                .Where(a => a.Nombre.IndexOf(texto, StringComparison.CurrentCultureIgnoreCase) >= 0
                         || a.Grupo.IndexOf(texto, StringComparison.CurrentCultureIgnoreCase) >= 0)
                .ToList();

            MostrarAlumnos(encontrados);

            if (encontrados.Count == 0)
            {
                MessageBox.Show(
                    "No se encontraron alumnos que coincidan con \"" + texto + "\".",
                    "Búsqueda",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void MostrarAlumnos(IEnumerable<Alumno> lista)
        {
            cargandoSeleccion = true;
            try
            {
                dgvAlumnos.Rows.Clear();
                int total = 0;
                foreach (Alumno alumno in lista)
                {
                    object[] celdas = new object[9];
                    celdas[0] = alumno.Nombre;
                    celdas[1] = alumno.Grupo;
                    for (int i = 0; i < Alumno.NumeroCalificaciones; i++)
                    {
                        double valor = i < alumno.Calificaciones.Count ? alumno.Calificaciones[i] : 0;
                        celdas[2 + i] = valor.ToString("0.##", CultureInfo.InvariantCulture);
                    }
                    celdas[7] = alumno.Promedio.ToString("0.00", CultureInfo.InvariantCulture);
                    celdas[8] = alumno.Estado;

                    int fila = dgvAlumnos.Rows.Add(celdas);
                    dgvAlumnos.Rows[fila].Tag = alumno.Id;
                    total++;
                }

                dgvAlumnos.ClearSelection();
                lblTotal.Text = total == alumnos.Count
                    ? "Total de alumnos: " + total
                    : "Mostrando " + total + " de " + alumnos.Count + " alumnos";
            }
            finally
            {
                cargandoSeleccion = false;
            }
        }

        private void SeleccionarAlumno(int id)
        {
            foreach (DataGridViewRow fila in dgvAlumnos.Rows)
            {
                if (fila.Tag is int && (int)fila.Tag == id)
                {
                    cargandoSeleccion = true;
                    fila.Selected = true;
                    dgvAlumnos.FirstDisplayedScrollingRowIndex = fila.Index;
                    cargandoSeleccion = false;
                    return;
                }
            }
        }

        private Alumno ObtenerAlumnoSeleccionado()
        {
            if (dgvAlumnos.SelectedRows.Count == 0)
            {
                return null;
            }

            object tag = dgvAlumnos.SelectedRows[0].Tag;
            if (!(tag is int))
            {
                return null;
            }

            int id = (int)tag;
            return alumnos.FirstOrDefault(a => a.Id == id);
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtGrupo.Clear();
            foreach (TextBox caja in CajasDeCalificacion())
            {
                caja.Clear();
            }

            errorProvider.Clear();
            cargandoSeleccion = true;
            dgvAlumnos.ClearSelection();
            cargandoSeleccion = false;
            ActualizarVistaPrevia();
            txtNombre.Focus();
        }

        /// <summary>
        /// US14: manejo de excepciones al cargar los datos guardados.
        /// </summary>
        private void CargarAlumnos()
        {
            try
            {
                alumnos = repositorio.Cargar();
            }
            catch (InvalidOperationException ex)
            {
                alumnos = new List<Alumno>();
                MessageBox.Show(
                    "El archivo de datos está dañado y no se pudo leer. Se iniciará con una lista vacía.\n\n"
                    + "Archivo: " + repositorio.RutaArchivo + "\nDetalle: " + ex.Message,
                    "Error al cargar los datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                alumnos = new List<Alumno>();
                MessageBox.Show(
                    "No se pudieron cargar los alumnos guardados.\n\nDetalle: " + ex.Message,
                    "Error al cargar los datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// US14: manejo de excepciones al guardar los datos.
        /// </summary>
        private bool GuardarAlumnos()
        {
            try
            {
                repositorio.Guardar(alumnos);
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    "No hay permiso para guardar los datos en:\n" + repositorio.RutaArchivo + "\n\nDetalle: " + ex.Message,
                    "Error al guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    "No se pudo escribir el archivo de datos. Verifica que haya espacio en el disco.\n\nDetalle: " + ex.Message,
                    "Error al guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error inesperado al guardar.\n\nDetalle: " + ex.Message,
                    "Error al guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return false;
        }
    }
}
