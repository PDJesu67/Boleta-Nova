namespace BoletaNova
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle estiloEncabezado = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloCeldas = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAlterno = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloNumero = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelEncabezado = new System.Windows.Forms.Panel();
            this.picLogoColibri = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.picBoletaNova = new System.Windows.Forms.PictureBox();
            this.panelAcento = new System.Windows.Forms.Panel();
            this.panelPie = new System.Windows.Forms.Panel();
            this.lblPie = new System.Windows.Forms.Label();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblGrupo = new System.Windows.Forms.Label();
            this.txtGrupo = new System.Windows.Forms.TextBox();
            this.lblCalificaciones = new System.Windows.Forms.Label();
            this.lblCal1 = new System.Windows.Forms.Label();
            this.txtCal1 = new System.Windows.Forms.TextBox();
            this.lblCal2 = new System.Windows.Forms.Label();
            this.txtCal2 = new System.Windows.Forms.TextBox();
            this.lblCal3 = new System.Windows.Forms.Label();
            this.txtCal3 = new System.Windows.Forms.TextBox();
            this.lblCal4 = new System.Windows.Forms.Label();
            this.txtCal4 = new System.Windows.Forms.TextBox();
            this.lblCal5 = new System.Windows.Forms.Label();
            this.txtCal5 = new System.Windows.Forms.TextBox();
            this.panelResultado = new System.Windows.Forms.Panel();
            this.lblPromedioTitulo = new System.Windows.Forms.Label();
            this.lblPromedio = new System.Windows.Forms.Label();
            this.lblEstadoTitulo = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.grpLista = new System.Windows.Forms.GroupBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnMostrarTodos = new System.Windows.Forms.Button();
            this.dgvAlumnos = new System.Windows.Forms.DataGridView();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCal1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCal2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCal3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCal4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCal5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromedio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.panelEncabezado.SuspendLayout();
            this.panelPie.SuspendLayout();
            this.grpDatos.SuspendLayout();
            this.panelResultado.SuspendLayout();
            this.grpLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoColibri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoletaNova)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlumnos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            estiloNumero.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            // 
            // panelEncabezado
            // 
            this.panelEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.panelEncabezado.Controls.Add(this.picBoletaNova);
            this.panelEncabezado.Controls.Add(this.lblSubtitulo);
            this.panelEncabezado.Controls.Add(this.lblTitulo);
            this.panelEncabezado.Controls.Add(this.picLogoColibri);
            this.panelEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEncabezado.Location = new System.Drawing.Point(0, 0);
            this.panelEncabezado.Name = "panelEncabezado";
            this.panelEncabezado.Size = new System.Drawing.Size(1184, 96);
            this.panelEncabezado.TabIndex = 0;
            // 
            // picLogoColibri
            // 
            this.picLogoColibri.Image = global::BoletaNova.Properties.Resources.ColibriCodeBlanco;
            this.picLogoColibri.Location = new System.Drawing.Point(20, 14);
            this.picLogoColibri.Name = "picLogoColibri";
            this.picLogoColibri.Size = new System.Drawing.Size(224, 68);
            this.picLogoColibri.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoColibri.TabIndex = 0;
            this.picLogoColibri.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(268, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(196, 41);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Boleta Nova";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(230)))), ((int)(((byte)(138)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(273, 58);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(345, 20);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Registro de calificaciones  •  Equipo Colibrí Code";
            // 
            // picBoletaNova
            // 
            this.picBoletaNova.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picBoletaNova.Image = global::BoletaNova.Properties.Resources.BoletaNovaIcono;
            this.picBoletaNova.Location = new System.Drawing.Point(1096, 12);
            this.picBoletaNova.Name = "picBoletaNova";
            this.picBoletaNova.Size = new System.Drawing.Size(72, 72);
            this.picBoletaNova.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoletaNova.TabIndex = 3;
            this.picBoletaNova.TabStop = false;
            // 
            // panelAcento
            // 
            this.panelAcento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.panelAcento.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcento.Location = new System.Drawing.Point(0, 96);
            this.panelAcento.Name = "panelAcento";
            this.panelAcento.Size = new System.Drawing.Size(1184, 5);
            this.panelAcento.TabIndex = 1;
            // 
            // panelPie
            // 
            this.panelPie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.panelPie.Controls.Add(this.lblPie);
            this.panelPie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPie.Location = new System.Drawing.Point(0, 667);
            this.panelPie.Name = "panelPie";
            this.panelPie.Size = new System.Drawing.Size(1184, 34);
            this.panelPie.TabIndex = 4;
            // 
            // lblPie
            // 
            this.lblPie.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPie.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPie.ForeColor = System.Drawing.Color.White;
            this.lblPie.Location = new System.Drawing.Point(0, 0);
            this.lblPie.Name = "lblPie";
            this.lblPie.Size = new System.Drawing.Size(1184, 34);
            this.lblPie.TabIndex = 0;
            this.lblPie.Text = "© 2026 Colibrí Code • Boleta Nova versión 1.0 • Autores: Pedro Jesus, Maday, Bryan Usiel e Idali";
            this.lblPie.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpDatos
            // 
            this.grpDatos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpDatos.BackColor = System.Drawing.Color.White;
            this.grpDatos.Controls.Add(this.btnExportar);
            this.grpDatos.Controls.Add(this.btnLimpiar);
            this.grpDatos.Controls.Add(this.btnEliminar);
            this.grpDatos.Controls.Add(this.btnModificar);
            this.grpDatos.Controls.Add(this.btnRegistrar);
            this.grpDatos.Controls.Add(this.panelResultado);
            this.grpDatos.Controls.Add(this.txtCal5);
            this.grpDatos.Controls.Add(this.txtCal4);
            this.grpDatos.Controls.Add(this.txtCal3);
            this.grpDatos.Controls.Add(this.txtCal2);
            this.grpDatos.Controls.Add(this.txtCal1);
            this.grpDatos.Controls.Add(this.lblCal5);
            this.grpDatos.Controls.Add(this.lblCal4);
            this.grpDatos.Controls.Add(this.lblCal3);
            this.grpDatos.Controls.Add(this.lblCal2);
            this.grpDatos.Controls.Add(this.lblCal1);
            this.grpDatos.Controls.Add(this.lblCalificaciones);
            this.grpDatos.Controls.Add(this.txtGrupo);
            this.grpDatos.Controls.Add(this.lblGrupo);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDatos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.grpDatos.Location = new System.Drawing.Point(20, 116);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Padding = new System.Windows.Forms.Padding(12);
            this.grpDatos.Size = new System.Drawing.Size(360, 536);
            this.grpDatos.TabIndex = 2;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del alumno";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNombre.Location = new System.Drawing.Point(16, 32);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(119, 17);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre completo:";
            // 
            // txtNombre
            // 
            this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(16, 52);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(316, 27);
            this.txtNombre.TabIndex = 1;
            this.txtNombre.MaxLength = 80;
            this.toolTip.SetToolTip(this.txtNombre, "Escribe el nombre completo del alumno.");
            // 
            // lblGrupo
            // 
            this.lblGrupo.AutoSize = true;
            this.lblGrupo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrupo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblGrupo.Location = new System.Drawing.Point(16, 90);
            this.lblGrupo.Name = "lblGrupo";
            this.lblGrupo.Size = new System.Drawing.Size(48, 17);
            this.lblGrupo.TabIndex = 2;
            this.lblGrupo.Text = "Grupo:";
            // 
            // txtGrupo
            // 
            this.txtGrupo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrupo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGrupo.Location = new System.Drawing.Point(16, 110);
            this.txtGrupo.Name = "txtGrupo";
            this.txtGrupo.Size = new System.Drawing.Size(140, 27);
            this.txtGrupo.TabIndex = 3;
            this.txtGrupo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrupo.MaxLength = 15;
            this.toolTip.SetToolTip(this.txtGrupo, "Por ejemplo: 3A, 5B o ISC-301.");
            // 
            // lblCalificaciones
            // 
            this.lblCalificaciones.AutoSize = true;
            this.lblCalificaciones.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalificaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCalificaciones.Location = new System.Drawing.Point(16, 148);
            this.lblCalificaciones.Name = "lblCalificaciones";
            this.lblCalificaciones.Size = new System.Drawing.Size(176, 17);
            this.lblCalificaciones.TabIndex = 4;
            this.lblCalificaciones.Text = "Calificaciones (de 0 a 10):";
            // 
            // lblCal1
            // 
            this.lblCal1.AutoSize = true;
            this.lblCal1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCal1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(89)))));
            this.lblCal1.Location = new System.Drawing.Point(32, 172);
            this.lblCal1.Name = "lblCal1";
            this.lblCal1.Size = new System.Drawing.Size(22, 17);
            this.lblCal1.TabIndex = 5;
            this.lblCal1.Text = "C1";
            // 
            // txtCal1
            // 
            this.txtCal1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCal1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCal1.Location = new System.Drawing.Point(16, 192);
            this.txtCal1.Name = "txtCal1";
            this.txtCal1.Size = new System.Drawing.Size(54, 27);
            this.txtCal1.TabIndex = 6;
            this.txtCal1.MaxLength = 5;
            this.txtCal1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCal1.TextChanged += new System.EventHandler(this.TxtCalificacion_TextChanged);
            // 
            // lblCal2
            // 
            this.lblCal2.AutoSize = true;
            this.lblCal2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCal2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(89)))));
            this.lblCal2.Location = new System.Drawing.Point(96, 172);
            this.lblCal2.Name = "lblCal2";
            this.lblCal2.Size = new System.Drawing.Size(22, 17);
            this.lblCal2.TabIndex = 7;
            this.lblCal2.Text = "C2";
            // 
            // txtCal2
            // 
            this.txtCal2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCal2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCal2.Location = new System.Drawing.Point(80, 192);
            this.txtCal2.Name = "txtCal2";
            this.txtCal2.Size = new System.Drawing.Size(54, 27);
            this.txtCal2.TabIndex = 8;
            this.txtCal2.MaxLength = 5;
            this.txtCal2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCal2.TextChanged += new System.EventHandler(this.TxtCalificacion_TextChanged);
            // 
            // lblCal3
            // 
            this.lblCal3.AutoSize = true;
            this.lblCal3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCal3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(89)))));
            this.lblCal3.Location = new System.Drawing.Point(160, 172);
            this.lblCal3.Name = "lblCal3";
            this.lblCal3.Size = new System.Drawing.Size(22, 17);
            this.lblCal3.TabIndex = 9;
            this.lblCal3.Text = "C3";
            // 
            // txtCal3
            // 
            this.txtCal3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCal3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCal3.Location = new System.Drawing.Point(144, 192);
            this.txtCal3.Name = "txtCal3";
            this.txtCal3.Size = new System.Drawing.Size(54, 27);
            this.txtCal3.TabIndex = 10;
            this.txtCal3.MaxLength = 5;
            this.txtCal3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCal3.TextChanged += new System.EventHandler(this.TxtCalificacion_TextChanged);
            // 
            // lblCal4
            // 
            this.lblCal4.AutoSize = true;
            this.lblCal4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCal4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(89)))));
            this.lblCal4.Location = new System.Drawing.Point(224, 172);
            this.lblCal4.Name = "lblCal4";
            this.lblCal4.Size = new System.Drawing.Size(22, 17);
            this.lblCal4.TabIndex = 11;
            this.lblCal4.Text = "C4";
            // 
            // txtCal4
            // 
            this.txtCal4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCal4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCal4.Location = new System.Drawing.Point(208, 192);
            this.txtCal4.Name = "txtCal4";
            this.txtCal4.Size = new System.Drawing.Size(54, 27);
            this.txtCal4.TabIndex = 12;
            this.txtCal4.MaxLength = 5;
            this.txtCal4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCal4.TextChanged += new System.EventHandler(this.TxtCalificacion_TextChanged);
            // 
            // lblCal5
            // 
            this.lblCal5.AutoSize = true;
            this.lblCal5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCal5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(89)))));
            this.lblCal5.Location = new System.Drawing.Point(288, 172);
            this.lblCal5.Name = "lblCal5";
            this.lblCal5.Size = new System.Drawing.Size(22, 17);
            this.lblCal5.TabIndex = 13;
            this.lblCal5.Text = "C5";
            // 
            // txtCal5
            // 
            this.txtCal5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCal5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCal5.Location = new System.Drawing.Point(272, 192);
            this.txtCal5.Name = "txtCal5";
            this.txtCal5.Size = new System.Drawing.Size(54, 27);
            this.txtCal5.TabIndex = 14;
            this.txtCal5.MaxLength = 5;
            this.txtCal5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCal5.TextChanged += new System.EventHandler(this.TxtCalificacion_TextChanged);
            // 
            // panelResultado
            // 
            this.panelResultado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.panelResultado.Controls.Add(this.lblEstado);
            this.panelResultado.Controls.Add(this.lblEstadoTitulo);
            this.panelResultado.Controls.Add(this.lblPromedio);
            this.panelResultado.Controls.Add(this.lblPromedioTitulo);
            this.panelResultado.Location = new System.Drawing.Point(16, 240);
            this.panelResultado.Name = "panelResultado";
            this.panelResultado.Size = new System.Drawing.Size(316, 96);
            this.panelResultado.TabIndex = 15;
            // 
            // lblPromedioTitulo
            // 
            this.lblPromedioTitulo.AutoSize = true;
            this.lblPromedioTitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPromedioTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblPromedioTitulo.Location = new System.Drawing.Point(14, 18);
            this.lblPromedioTitulo.Name = "lblPromedioTitulo";
            this.lblPromedioTitulo.Size = new System.Drawing.Size(66, 17);
            this.lblPromedioTitulo.TabIndex = 0;
            this.lblPromedioTitulo.Text = "Promedio:";
            // 
            // lblPromedio
            // 
            this.lblPromedio.AutoSize = true;
            this.lblPromedio.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPromedio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.lblPromedio.Location = new System.Drawing.Point(120, 6);
            this.lblPromedio.Name = "lblPromedio";
            this.lblPromedio.Size = new System.Drawing.Size(72, 40);
            this.lblPromedio.TabIndex = 1;
            this.lblPromedio.Text = "0.00";
            // 
            // lblEstadoTitulo
            // 
            this.lblEstadoTitulo.AutoSize = true;
            this.lblEstadoTitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblEstadoTitulo.Location = new System.Drawing.Point(14, 62);
            this.lblEstadoTitulo.Name = "lblEstadoTitulo";
            this.lblEstadoTitulo.Size = new System.Drawing.Size(50, 17);
            this.lblEstadoTitulo.TabIndex = 2;
            this.lblEstadoTitulo.Text = "Estado:";
            // 
            // lblEstado
            // 
            this.lblEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.White;
            this.lblEstado.Location = new System.Drawing.Point(124, 56);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(130, 28);
            this.lblEstado.TabIndex = 3;
            this.lblEstado.Text = "Sin calcular";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(16, 352);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(150, 42);
            this.btnRegistrar.TabIndex = 16;
            this.btnRegistrar.Text = "Registrar";
            this.toolTip.SetToolTip(this.btnRegistrar, "Valida los datos y agrega al alumno a la lista.");
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificar.FlatAppearance.BorderSize = 0;
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificar.ForeColor = System.Drawing.Color.White;
            this.btnModificar.Location = new System.Drawing.Point(182, 352);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(150, 42);
            this.btnModificar.TabIndex = 17;
            this.btnModificar.Text = "Modificar";
            this.toolTip.SetToolTip(this.btnModificar, "Guarda los cambios del alumno seleccionado.");
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(16, 404);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(150, 42);
            this.btnEliminar.TabIndex = 18;
            this.btnEliminar.Text = "Eliminar";
            this.toolTip.SetToolTip(this.btnEliminar, "Elimina al alumno seleccionado (pide confirmación).");
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(242)))));
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnLimpiar.FlatAppearance.BorderSize = 2;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnLimpiar.Location = new System.Drawing.Point(182, 404);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(150, 42);
            this.btnLimpiar.TabIndex = 19;
            this.btnLimpiar.Text = "Limpiar";
            this.toolTip.SetToolTip(this.btnLimpiar, "Borra los campos del formulario.");
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(89)))));
            this.btnExportar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportar.FlatAppearance.BorderSize = 0;
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportar.ForeColor = System.Drawing.Color.White;
            this.btnExportar.Location = new System.Drawing.Point(16, 456);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(316, 42);
            this.btnExportar.TabIndex = 20;
            this.btnExportar.Text = "Exportar a Excel";
            this.toolTip.SetToolTip(this.btnExportar, "Guarda la lista de alumnos en un archivo de Excel (.xlsx).");
            this.btnExportar.UseVisualStyleBackColor = false;
            this.btnExportar.Click += new System.EventHandler(this.BtnExportar_Click);
            // 
            // grpLista
            // 
            this.grpLista.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLista.BackColor = System.Drawing.Color.White;
            this.grpLista.Controls.Add(this.lblTotal);
            this.grpLista.Controls.Add(this.dgvAlumnos);
            this.grpLista.Controls.Add(this.btnMostrarTodos);
            this.grpLista.Controls.Add(this.btnBuscar);
            this.grpLista.Controls.Add(this.txtBuscar);
            this.grpLista.Controls.Add(this.lblBuscar);
            this.grpLista.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.grpLista.Location = new System.Drawing.Point(396, 116);
            this.grpLista.Name = "grpLista";
            this.grpLista.Size = new System.Drawing.Size(768, 536);
            this.grpLista.TabIndex = 3;
            this.grpLista.TabStop = false;
            this.grpLista.Text = "Alumnos registrados";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblBuscar.Location = new System.Drawing.Point(16, 32);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(180, 17);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar por nombre o grupo:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.Location = new System.Drawing.Point(16, 52);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(400, 27);
            this.txtBuscar.TabIndex = 1;
            this.toolTip.SetToolTip(this.txtBuscar, "Escribe parte del nombre o el grupo y presiona Enter.");
            this.txtBuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtBuscar_KeyDown);
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(428, 51);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(120, 30);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.toolTip.SetToolTip(this.btnBuscar, "Muestra solo los alumnos que coinciden.");
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // btnMostrarTodos
            // 
            this.btnMostrarTodos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(242)))));
            this.btnMostrarTodos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMostrarTodos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnMostrarTodos.FlatAppearance.BorderSize = 2;
            this.btnMostrarTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMostrarTodos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarTodos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnMostrarTodos.Location = new System.Drawing.Point(558, 51);
            this.btnMostrarTodos.Name = "btnMostrarTodos";
            this.btnMostrarTodos.Size = new System.Drawing.Size(140, 30);
            this.btnMostrarTodos.TabIndex = 3;
            this.btnMostrarTodos.Text = "Mostrar todos";
            this.toolTip.SetToolTip(this.btnMostrarTodos, "Quita el filtro de búsqueda.");
            this.btnMostrarTodos.UseVisualStyleBackColor = false;
            this.btnMostrarTodos.Click += new System.EventHandler(this.BtnMostrarTodos_Click);
            // 
            // dgvAlumnos
            // 
            this.dgvAlumnos.AllowUserToAddRows = false;
            this.dgvAlumnos.AllowUserToDeleteRows = false;
            this.dgvAlumnos.AllowUserToResizeRows = false;
            estiloAlterno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(242)))));
            this.dgvAlumnos.AlternatingRowsDefaultCellStyle = estiloAlterno;
            this.dgvAlumnos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAlumnos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlumnos.BackgroundColor = System.Drawing.Color.White;
            this.dgvAlumnos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAlumnos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAlumnos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            estiloEncabezado.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            estiloEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            estiloEncabezado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            estiloEncabezado.ForeColor = System.Drawing.Color.White;
            estiloEncabezado.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            estiloEncabezado.SelectionForeColor = System.Drawing.Color.White;
            estiloEncabezado.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAlumnos.ColumnHeadersDefaultCellStyle = estiloEncabezado;
            this.dgvAlumnos.ColumnHeadersHeight = 36;
            this.dgvAlumnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAlumnos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                        this.colNombre,
                        this.colGrupo,
                        this.colCal1,
                        this.colCal2,
                        this.colCal3,
                        this.colCal4,
                        this.colCal5,
                        this.colPromedio,
                        this.colEstado});
            estiloCeldas.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloCeldas.BackColor = System.Drawing.Color.White;
            estiloCeldas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            estiloCeldas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            estiloCeldas.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            estiloCeldas.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(89)))));
            estiloCeldas.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAlumnos.DefaultCellStyle = estiloCeldas;
            this.dgvAlumnos.EnableHeadersVisualStyles = false;
            this.dgvAlumnos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvAlumnos.Location = new System.Drawing.Point(16, 96);
            this.dgvAlumnos.MultiSelect = false;
            this.dgvAlumnos.Name = "dgvAlumnos";
            this.dgvAlumnos.ReadOnly = true;
            this.dgvAlumnos.RowHeadersVisible = false;
            this.dgvAlumnos.RowTemplate.Height = 30;
            this.dgvAlumnos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlumnos.Size = new System.Drawing.Size(736, 396);
            this.dgvAlumnos.TabIndex = 4;
            this.dgvAlumnos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvAlumnos_CellFormatting);
            this.dgvAlumnos.SelectionChanged += new System.EventHandler(this.DgvAlumnos_SelectionChanged);
            // 
            // colNombre
            // 
            this.colNombre.FillWeight = 260F;
            this.colNombre.HeaderText = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            // 
            // colGrupo
            // 
            this.colGrupo.DefaultCellStyle = estiloNumero;
            this.colGrupo.FillWeight = 70F;
            this.colGrupo.HeaderText = "Grupo";
            this.colGrupo.MinimumWidth = 70;
            this.colGrupo.Name = "colGrupo";
            this.colGrupo.ReadOnly = true;
            // 
            // colCal1
            // 
            this.colCal1.DefaultCellStyle = estiloNumero;
            this.colCal1.FillWeight = 48F;
            this.colCal1.HeaderText = "C1";
            this.colCal1.MinimumWidth = 48;
            this.colCal1.Name = "colCal1";
            this.colCal1.ReadOnly = true;
            // 
            // colCal2
            // 
            this.colCal2.DefaultCellStyle = estiloNumero;
            this.colCal2.FillWeight = 48F;
            this.colCal2.HeaderText = "C2";
            this.colCal2.MinimumWidth = 48;
            this.colCal2.Name = "colCal2";
            this.colCal2.ReadOnly = true;
            // 
            // colCal3
            // 
            this.colCal3.DefaultCellStyle = estiloNumero;
            this.colCal3.FillWeight = 48F;
            this.colCal3.HeaderText = "C3";
            this.colCal3.MinimumWidth = 48;
            this.colCal3.Name = "colCal3";
            this.colCal3.ReadOnly = true;
            // 
            // colCal4
            // 
            this.colCal4.DefaultCellStyle = estiloNumero;
            this.colCal4.FillWeight = 48F;
            this.colCal4.HeaderText = "C4";
            this.colCal4.MinimumWidth = 48;
            this.colCal4.Name = "colCal4";
            this.colCal4.ReadOnly = true;
            // 
            // colCal5
            // 
            this.colCal5.DefaultCellStyle = estiloNumero;
            this.colCal5.FillWeight = 48F;
            this.colCal5.HeaderText = "C5";
            this.colCal5.MinimumWidth = 48;
            this.colCal5.Name = "colCal5";
            this.colCal5.ReadOnly = true;
            // 
            // colPromedio
            // 
            this.colPromedio.DefaultCellStyle = estiloNumero;
            this.colPromedio.FillWeight = 80F;
            this.colPromedio.HeaderText = "Promedio";
            this.colPromedio.MinimumWidth = 80;
            this.colPromedio.Name = "colPromedio";
            this.colPromedio.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.DefaultCellStyle = estiloNumero;
            this.colEstado.FillWeight = 95F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.MinimumWidth = 95;
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(94)))), ((int)(((byte)(89)))));
            this.lblTotal.Location = new System.Drawing.Point(16, 504);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(135, 17);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "Total de alumnos: 0";
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1184, 701);
            this.Controls.Add(this.grpLista);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.panelPie);
            this.Controls.Add(this.panelAcento);
            this.Controls.Add(this.panelEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = global::BoletaNova.Properties.Resources.BoletaNova;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Boleta Nova – Equipo Colibrí Code";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelEncabezado.ResumeLayout(false);
            this.panelEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoColibri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoletaNova)).EndInit();
            this.panelPie.ResumeLayout(false);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.panelResultado.ResumeLayout(false);
            this.panelResultado.PerformLayout();
            this.grpLista.ResumeLayout(false);
            this.grpLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlumnos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelEncabezado;
        private System.Windows.Forms.PictureBox picLogoColibri;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.PictureBox picBoletaNova;
        private System.Windows.Forms.Panel panelAcento;
        private System.Windows.Forms.Panel panelPie;
        private System.Windows.Forms.Label lblPie;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblGrupo;
        private System.Windows.Forms.TextBox txtGrupo;
        private System.Windows.Forms.Label lblCalificaciones;
        private System.Windows.Forms.Label lblCal1;
        private System.Windows.Forms.TextBox txtCal1;
        private System.Windows.Forms.Label lblCal2;
        private System.Windows.Forms.TextBox txtCal2;
        private System.Windows.Forms.Label lblCal3;
        private System.Windows.Forms.TextBox txtCal3;
        private System.Windows.Forms.Label lblCal4;
        private System.Windows.Forms.TextBox txtCal4;
        private System.Windows.Forms.Label lblCal5;
        private System.Windows.Forms.TextBox txtCal5;
        private System.Windows.Forms.Panel panelResultado;
        private System.Windows.Forms.Label lblPromedioTitulo;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.Label lblEstadoTitulo;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.GroupBox grpLista;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnMostrarTodos;
        private System.Windows.Forms.DataGridView dgvAlumnos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCal1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCal2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCal3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCal4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCal5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromedio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
