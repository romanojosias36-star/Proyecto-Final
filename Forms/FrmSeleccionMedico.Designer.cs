namespace Proyecto_Final.Forms
{
    partial class FrmSeleccionMedico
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSeleccionMedico));
            this.txtFiltroMedico = new System.Windows.Forms.TextBox();
            this.dgvMedicosSeleccion = new System.Windows.Forms.DataGridView();
            this.btnCancelarMedico = new Guna.UI2.WinForms.Guna2Button();
            this.btnAceptarMedico = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Panel8 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicosSeleccion)).BeginInit();
            this.guna2Panel4.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFiltroMedico
            // 
            this.txtFiltroMedico.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFiltroMedico.Location = new System.Drawing.Point(591, 117);
            this.txtFiltroMedico.Name = "txtFiltroMedico";
            this.txtFiltroMedico.Size = new System.Drawing.Size(150, 26);
            this.txtFiltroMedico.TabIndex = 7;
            this.txtFiltroMedico.TextChanged += new System.EventHandler(this.btnFiltrarMedico_Click);
            // 
            // dgvMedicosSeleccion
            // 
            this.dgvMedicosSeleccion.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicosSeleccion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicosSeleccion.Location = new System.Drawing.Point(214, 160);
            this.dgvMedicosSeleccion.MultiSelect = false;
            this.dgvMedicosSeleccion.Name = "dgvMedicosSeleccion";
            this.dgvMedicosSeleccion.ReadOnly = true;
            this.dgvMedicosSeleccion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicosSeleccion.Size = new System.Drawing.Size(773, 233);
            this.dgvMedicosSeleccion.TabIndex = 8;
            // 
            // btnCancelarMedico
            // 
            this.btnCancelarMedico.BorderRadius = 10;
            this.btnCancelarMedico.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelarMedico.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancelarMedico.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancelarMedico.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancelarMedico.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelarMedico.ForeColor = System.Drawing.Color.White;
            this.btnCancelarMedico.HoverState.FillColor = System.Drawing.Color.IndianRed;
            this.btnCancelarMedico.Location = new System.Drawing.Point(361, 493);
            this.btnCancelarMedico.Name = "btnCancelarMedico";
            this.btnCancelarMedico.Size = new System.Drawing.Size(464, 41);
            this.btnCancelarMedico.TabIndex = 37;
            this.btnCancelarMedico.Text = "Cancelar";
            this.btnCancelarMedico.Click += new System.EventHandler(this.btnCancelarMedico_Click);
            // 
            // btnAceptarMedico
            // 
            this.btnAceptarMedico.BorderRadius = 10;
            this.btnAceptarMedico.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAceptarMedico.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAceptarMedico.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAceptarMedico.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAceptarMedico.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptarMedico.ForeColor = System.Drawing.Color.White;
            this.btnAceptarMedico.HoverState.FillColor = System.Drawing.Color.LightGreen;
            this.btnAceptarMedico.Location = new System.Drawing.Point(361, 426);
            this.btnAceptarMedico.Name = "btnAceptarMedico";
            this.btnAceptarMedico.Size = new System.Drawing.Size(464, 44);
            this.btnAceptarMedico.TabIndex = 36;
            this.btnAceptarMedico.Text = "Seleccionar";
            this.btnAceptarMedico.Click += new System.EventHandler(this.btnAceptarMedico_Click);
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.Controls.Add(this.guna2HtmlLabel4);
            this.guna2Panel4.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel4.Location = new System.Drawing.Point(120, 70);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(966, 27);
            this.guna2Panel4.TabIndex = 48;
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(398, 1);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(152, 23);
            this.guna2HtmlLabel4.TabIndex = 41;
            this.guna2HtmlLabel4.Text = "Seleccionar Medico";
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel1);
            this.guna2Panel1.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel1.Location = new System.Drawing.Point(473, 116);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(112, 27);
            this.guna2Panel1.TabIndex = 49;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(29, 3);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(57, 23);
            this.guna2HtmlLabel1.TabIndex = 41;
            this.guna2HtmlLabel1.Text = "Buscar:";
            // 
            // guna2Panel8
            // 
            this.guna2Panel8.Controls.Add(this.guna2PictureBox1);
            this.guna2Panel8.FillColor = System.Drawing.Color.SkyBlue;
            this.guna2Panel8.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel8.Name = "guna2Panel8";
            this.guna2Panel8.Size = new System.Drawing.Size(1190, 53);
            this.guna2Panel8.TabIndex = 56;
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
            // FrmSeleccionMedico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 580);
            this.Controls.Add(this.guna2Panel8);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.guna2Panel4);
            this.Controls.Add(this.btnCancelarMedico);
            this.Controls.Add(this.btnAceptarMedico);
            this.Controls.Add(this.dgvMedicosSeleccion);
            this.Controls.Add(this.txtFiltroMedico);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmSeleccionMedico";
            this.Text = "Seleccion Medico";
            this.Load += new System.EventHandler(this.FrmSeleccionMedico_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicosSeleccion)).EndInit();
            this.guna2Panel4.ResumeLayout(false);
            this.guna2Panel4.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.guna2Panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtFiltroMedico;
        private System.Windows.Forms.DataGridView dgvMedicosSeleccion;
        private Guna.UI2.WinForms.Guna2Button btnCancelarMedico;
        private Guna.UI2.WinForms.Guna2Button btnAceptarMedico;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel8;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
    }
}