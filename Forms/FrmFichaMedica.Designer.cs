namespace Proyecto_Final.Forms
{
    partial class FrmFichaMedica
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFichaMedica));
            this.lblDni = new System.Windows.Forms.Label();
            this.txtDniPaciente = new System.Windows.Forms.TextBox();
            this.txtBuscarDni = new System.Windows.Forms.TextBox();
            this.lblBuscarDni = new System.Windows.Forms.Label();
            this.lstConsultas = new System.Windows.Forms.ListBox();
            this.txtNuevaConsulta = new System.Windows.Forms.TextBox();
            this.txtNuevoDiagnostico = new System.Windows.Forms.TextBox();
            this.lstDiagnosticos = new System.Windows.Forms.ListBox();
            this.txtNuevaPrescripcion = new System.Windows.Forms.TextBox();
            this.lstPrescripciones = new System.Windows.Forms.ListBox();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.btnMenu = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btnCargarPorDni = new Guna.UI2.WinForms.Guna2Button();
            this.btnAgregarDiagnostico = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuitarDiagnostico = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuitarPrescripcion = new Guna.UI2.WinForms.Guna2Button();
            this.btnAgregarPrescripcion = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuitarConsulta = new Guna.UI2.WinForms.Guna2Button();
            this.btnAgregarConsulta = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Panel5 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Panel6 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.guna2Panel2.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.guna2Panel4.SuspendLayout();
            this.guna2Panel5.SuspendLayout();
            this.guna2Panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDni.Location = new System.Drawing.Point(358, 151);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(120, 20);
            this.lblDni.TabIndex = 1;
            this.lblDni.Text = "DNI Paciente:";
            // 
            // txtDniPaciente
            // 
            this.txtDniPaciente.BackColor = System.Drawing.SystemColors.Window;
            this.txtDniPaciente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDniPaciente.Location = new System.Drawing.Point(362, 174);
            this.txtDniPaciente.Name = "txtDniPaciente";
            this.txtDniPaciente.ReadOnly = true;
            this.txtDniPaciente.Size = new System.Drawing.Size(175, 26);
            this.txtDniPaciente.TabIndex = 2;
            // 
            // txtBuscarDni
            // 
            this.txtBuscarDni.BackColor = System.Drawing.SystemColors.Window;
            this.txtBuscarDni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarDni.Location = new System.Drawing.Point(589, 174);
            this.txtBuscarDni.Name = "txtBuscarDni";
            this.txtBuscarDni.Size = new System.Drawing.Size(175, 26);
            this.txtBuscarDni.TabIndex = 4;
            // 
            // lblBuscarDni
            // 
            this.lblBuscarDni.AutoSize = true;
            this.lblBuscarDni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscarDni.Location = new System.Drawing.Point(612, 151);
            this.lblBuscarDni.Name = "lblBuscarDni";
            this.lblBuscarDni.Size = new System.Drawing.Size(137, 20);
            this.lblBuscarDni.TabIndex = 3;
            this.lblBuscarDni.Text = "Buscar por DNI:";
            // 
            // lstConsultas
            // 
            this.lstConsultas.FormattingEnabled = true;
            this.lstConsultas.HorizontalScrollbar = true;
            this.lstConsultas.Location = new System.Drawing.Point(69, 257);
            this.lstConsultas.Name = "lstConsultas";
            this.lstConsultas.Size = new System.Drawing.Size(286, 82);
            this.lstConsultas.TabIndex = 7;
            // 
            // txtNuevaConsulta
            // 
            this.txtNuevaConsulta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevaConsulta.Location = new System.Drawing.Point(69, 355);
            this.txtNuevaConsulta.Name = "txtNuevaConsulta";
            this.txtNuevaConsulta.Size = new System.Drawing.Size(286, 23);
            this.txtNuevaConsulta.TabIndex = 8;
            // 
            // txtNuevoDiagnostico
            // 
            this.txtNuevoDiagnostico.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevoDiagnostico.Location = new System.Drawing.Point(487, 355);
            this.txtNuevoDiagnostico.Name = "txtNuevoDiagnostico";
            this.txtNuevoDiagnostico.Size = new System.Drawing.Size(262, 23);
            this.txtNuevoDiagnostico.TabIndex = 13;
            // 
            // lstDiagnosticos
            // 
            this.lstDiagnosticos.FormattingEnabled = true;
            this.lstDiagnosticos.Location = new System.Drawing.Point(487, 257);
            this.lstDiagnosticos.Name = "lstDiagnosticos";
            this.lstDiagnosticos.Size = new System.Drawing.Size(262, 82);
            this.lstDiagnosticos.TabIndex = 12;
            // 
            // txtNuevaPrescripcion
            // 
            this.txtNuevaPrescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevaPrescripcion.Location = new System.Drawing.Point(886, 355);
            this.txtNuevaPrescripcion.Name = "txtNuevaPrescripcion";
            this.txtNuevaPrescripcion.Size = new System.Drawing.Size(262, 23);
            this.txtNuevaPrescripcion.TabIndex = 18;
            // 
            // lstPrescripciones
            // 
            this.lstPrescripciones.FormattingEnabled = true;
            this.lstPrescripciones.Location = new System.Drawing.Point(886, 257);
            this.lstPrescripciones.Name = "lstPrescripciones";
            this.lstPrescripciones.Size = new System.Drawing.Size(262, 82);
            this.lstPrescripciones.TabIndex = 17;
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Location = new System.Drawing.Point(69, 492);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtObservaciones.Size = new System.Drawing.Size(1000, 100);
            this.txtObservaciones.TabIndex = 22;
            // 
            // btnMenu
            // 
            this.btnMenu.BorderRadius = 10;
            this.btnMenu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMenu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMenu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMenu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.Location = new System.Drawing.Point(1, 78);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(179, 38);
            this.btnMenu.TabIndex = 30;
            this.btnMenu.Text = "Volver al Menú";
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.guna2PictureBox1);
            this.guna2Panel1.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel1.Location = new System.Drawing.Point(1, 2);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1180, 53);
            this.guna2Panel1.TabIndex = 31;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(3, 0);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(75, 53);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 8;
            this.guna2PictureBox1.TabStop = false;
            // 
            // btnCargarPorDni
            // 
            this.btnCargarPorDni.BorderRadius = 10;
            this.btnCargarPorDni.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCargarPorDni.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCargarPorDni.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCargarPorDni.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCargarPorDni.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargarPorDni.ForeColor = System.Drawing.Color.White;
            this.btnCargarPorDni.Location = new System.Drawing.Point(770, 162);
            this.btnCargarPorDni.Name = "btnCargarPorDni";
            this.btnCargarPorDni.Size = new System.Drawing.Size(83, 38);
            this.btnCargarPorDni.TabIndex = 32;
            this.btnCargarPorDni.Text = "Cargar";
            this.btnCargarPorDni.Click += new System.EventHandler(this.btnCargarPorDni_Click);
            // 
            // btnAgregarDiagnostico
            // 
            this.btnAgregarDiagnostico.BorderRadius = 10;
            this.btnAgregarDiagnostico.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarDiagnostico.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarDiagnostico.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarDiagnostico.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAgregarDiagnostico.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarDiagnostico.ForeColor = System.Drawing.Color.White;
            this.btnAgregarDiagnostico.HoverState.FillColor = System.Drawing.Color.LightGreen;
            this.btnAgregarDiagnostico.Location = new System.Drawing.Point(487, 389);
            this.btnAgregarDiagnostico.Name = "btnAgregarDiagnostico";
            this.btnAgregarDiagnostico.Size = new System.Drawing.Size(100, 38);
            this.btnAgregarDiagnostico.TabIndex = 33;
            this.btnAgregarDiagnostico.Text = "Agregar";
            this.btnAgregarDiagnostico.Click += new System.EventHandler(this.btnAgregarDiagnostico_Click);
            // 
            // btnQuitarDiagnostico
            // 
            this.btnQuitarDiagnostico.BorderRadius = 10;
            this.btnQuitarDiagnostico.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuitarDiagnostico.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuitarDiagnostico.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuitarDiagnostico.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuitarDiagnostico.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitarDiagnostico.ForeColor = System.Drawing.Color.White;
            this.btnQuitarDiagnostico.HoverState.FillColor = System.Drawing.Color.IndianRed;
            this.btnQuitarDiagnostico.Location = new System.Drawing.Point(649, 389);
            this.btnQuitarDiagnostico.Name = "btnQuitarDiagnostico";
            this.btnQuitarDiagnostico.Size = new System.Drawing.Size(100, 38);
            this.btnQuitarDiagnostico.TabIndex = 34;
            this.btnQuitarDiagnostico.Text = "Quitar";
            this.btnQuitarDiagnostico.Click += new System.EventHandler(this.btnQuitarDiagnostico_Click);
            // 
            // btnQuitarPrescripcion
            // 
            this.btnQuitarPrescripcion.BorderRadius = 10;
            this.btnQuitarPrescripcion.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuitarPrescripcion.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuitarPrescripcion.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuitarPrescripcion.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuitarPrescripcion.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitarPrescripcion.ForeColor = System.Drawing.Color.White;
            this.btnQuitarPrescripcion.HoverState.FillColor = System.Drawing.Color.IndianRed;
            this.btnQuitarPrescripcion.Location = new System.Drawing.Point(1048, 389);
            this.btnQuitarPrescripcion.Name = "btnQuitarPrescripcion";
            this.btnQuitarPrescripcion.Size = new System.Drawing.Size(100, 38);
            this.btnQuitarPrescripcion.TabIndex = 36;
            this.btnQuitarPrescripcion.Text = "Quitar";
            this.btnQuitarPrescripcion.Click += new System.EventHandler(this.btnQuitarPrescripcion_Click);
            // 
            // btnAgregarPrescripcion
            // 
            this.btnAgregarPrescripcion.BorderRadius = 10;
            this.btnAgregarPrescripcion.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarPrescripcion.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarPrescripcion.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarPrescripcion.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAgregarPrescripcion.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarPrescripcion.ForeColor = System.Drawing.Color.White;
            this.btnAgregarPrescripcion.HoverState.FillColor = System.Drawing.Color.LightGreen;
            this.btnAgregarPrescripcion.Location = new System.Drawing.Point(886, 389);
            this.btnAgregarPrescripcion.Name = "btnAgregarPrescripcion";
            this.btnAgregarPrescripcion.Size = new System.Drawing.Size(100, 38);
            this.btnAgregarPrescripcion.TabIndex = 35;
            this.btnAgregarPrescripcion.Text = "Agregar";
            this.btnAgregarPrescripcion.Click += new System.EventHandler(this.btnAgregarPrescripcion_Click);
            // 
            // btnQuitarConsulta
            // 
            this.btnQuitarConsulta.BorderRadius = 10;
            this.btnQuitarConsulta.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuitarConsulta.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuitarConsulta.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuitarConsulta.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuitarConsulta.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitarConsulta.ForeColor = System.Drawing.Color.White;
            this.btnQuitarConsulta.HoverState.FillColor = System.Drawing.Color.IndianRed;
            this.btnQuitarConsulta.Location = new System.Drawing.Point(255, 389);
            this.btnQuitarConsulta.Name = "btnQuitarConsulta";
            this.btnQuitarConsulta.Size = new System.Drawing.Size(100, 38);
            this.btnQuitarConsulta.TabIndex = 38;
            this.btnQuitarConsulta.Text = "Quitar";
            this.btnQuitarConsulta.Click += new System.EventHandler(this.btnQuitarConsulta_Click);
            // 
            // btnAgregarConsulta
            // 
            this.btnAgregarConsulta.BorderRadius = 10;
            this.btnAgregarConsulta.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarConsulta.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarConsulta.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarConsulta.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAgregarConsulta.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarConsulta.ForeColor = System.Drawing.Color.White;
            this.btnAgregarConsulta.HoverState.FillColor = System.Drawing.Color.LightGreen;
            this.btnAgregarConsulta.Location = new System.Drawing.Point(69, 389);
            this.btnAgregarConsulta.Name = "btnAgregarConsulta";
            this.btnAgregarConsulta.Size = new System.Drawing.Size(100, 38);
            this.btnAgregarConsulta.TabIndex = 37;
            this.btnAgregarConsulta.Text = "Agregar";
            this.btnAgregarConsulta.Click += new System.EventHandler(this.btnAgregarConsulta_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(890, 620);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(179, 38);
            this.guna2Button1.TabIndex = 39;
            this.guna2Button1.Text = "Guardar Ficha";
            this.guna2Button1.Click += new System.EventHandler(this.btnGuardarFicha_Click);
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.guna2HtmlLabel1);
            this.guna2Panel2.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel2.Location = new System.Drawing.Point(69, 223);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(286, 27);
            this.guna2Panel2.TabIndex = 40;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(102, 0);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(77, 23);
            this.guna2HtmlLabel1.TabIndex = 41;
            this.guna2HtmlLabel1.Text = "Consultas";
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Controls.Add(this.guna2HtmlLabel2);
            this.guna2Panel3.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel3.Location = new System.Drawing.Point(487, 224);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(262, 27);
            this.guna2Panel3.TabIndex = 41;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(87, 1);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(102, 23);
            this.guna2HtmlLabel2.TabIndex = 41;
            this.guna2HtmlLabel2.Text = "Diagnósticos";
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.Controls.Add(this.guna2HtmlLabel3);
            this.guna2Panel4.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel4.Location = new System.Drawing.Point(886, 219);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(262, 27);
            this.guna2Panel4.TabIndex = 42;
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(81, 1);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(113, 23);
            this.guna2HtmlLabel3.TabIndex = 41;
            this.guna2HtmlLabel3.Text = "Prescripciones";
            // 
            // guna2Panel5
            // 
            this.guna2Panel5.Controls.Add(this.guna2HtmlLabel4);
            this.guna2Panel5.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel5.Location = new System.Drawing.Point(69, 459);
            this.guna2Panel5.Name = "guna2Panel5";
            this.guna2Panel5.Size = new System.Drawing.Size(262, 27);
            this.guna2Panel5.TabIndex = 43;
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(65, 1);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(114, 23);
            this.guna2HtmlLabel4.TabIndex = 41;
            this.guna2HtmlLabel4.Text = "Observaciónes";
            // 
            // guna2Panel6
            // 
            this.guna2Panel6.BorderRadius = 10;
            this.guna2Panel6.Controls.Add(this.guna2HtmlLabel5);
            this.guna2Panel6.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel6.Location = new System.Drawing.Point(271, 78);
            this.guna2Panel6.Name = "guna2Panel6";
            this.guna2Panel6.Size = new System.Drawing.Size(715, 43);
            this.guna2Panel6.TabIndex = 44;
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Leelawadee UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(254, 3);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(181, 42);
            this.guna2HtmlLabel5.TabIndex = 41;
            this.guna2HtmlLabel5.Text = "Ficha Médica";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(12, 658);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(79, 25);
            this.lblStatus.TabIndex = 45;
            this.lblStatus.Text = "Estado";
            // 
            // FrmFichaMedica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1260, 681);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.guna2Panel6);
            this.Controls.Add(this.guna2Panel5);
            this.Controls.Add(this.guna2Panel4);
            this.Controls.Add(this.guna2Panel3);
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.guna2Button1);
            this.Controls.Add(this.btnQuitarConsulta);
            this.Controls.Add(this.btnAgregarConsulta);
            this.Controls.Add(this.btnQuitarPrescripcion);
            this.Controls.Add(this.btnAgregarPrescripcion);
            this.Controls.Add(this.btnQuitarDiagnostico);
            this.Controls.Add(this.btnAgregarDiagnostico);
            this.Controls.Add(this.btnCargarPorDni);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.btnMenu);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.txtNuevaPrescripcion);
            this.Controls.Add(this.lstPrescripciones);
            this.Controls.Add(this.txtNuevoDiagnostico);
            this.Controls.Add(this.lstDiagnosticos);
            this.Controls.Add(this.txtNuevaConsulta);
            this.Controls.Add(this.lstConsultas);
            this.Controls.Add(this.txtBuscarDni);
            this.Controls.Add(this.lblBuscarDni);
            this.Controls.Add(this.txtDniPaciente);
            this.Controls.Add(this.lblDni);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmFichaMedica";
            this.Text = "Ficha Medica";
            this.Load += new System.EventHandler(this.FrmFichaMedica_Load);
            this.guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.guna2Panel4.ResumeLayout(false);
            this.guna2Panel4.PerformLayout();
            this.guna2Panel5.ResumeLayout(false);
            this.guna2Panel5.PerformLayout();
            this.guna2Panel6.ResumeLayout(false);
            this.guna2Panel6.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.TextBox txtDniPaciente;
        private System.Windows.Forms.TextBox txtBuscarDni;
        private System.Windows.Forms.Label lblBuscarDni;
        private System.Windows.Forms.ListBox lstConsultas;
        public System.Windows.Forms.TextBox txtNuevaConsulta;
        public System.Windows.Forms.TextBox txtNuevoDiagnostico;
        private System.Windows.Forms.ListBox lstDiagnosticos;
        public System.Windows.Forms.TextBox txtNuevaPrescripcion;
        private System.Windows.Forms.ListBox lstPrescripciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private Guna.UI2.WinForms.Guna2Button btnMenu;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnCargarPorDni;
        private Guna.UI2.WinForms.Guna2Button btnAgregarDiagnostico;
        private Guna.UI2.WinForms.Guna2Button btnQuitarDiagnostico;
        private Guna.UI2.WinForms.Guna2Button btnQuitarPrescripcion;
        private Guna.UI2.WinForms.Guna2Button btnAgregarPrescripcion;
        private Guna.UI2.WinForms.Guna2Button btnQuitarConsulta;
        private Guna.UI2.WinForms.Guna2Button btnAgregarConsulta;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel5;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel6;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private System.Windows.Forms.Label lblStatus;
    }
}