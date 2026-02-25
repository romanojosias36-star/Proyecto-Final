using CentroMedico.Repositories;
using Proyecto_Final.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Proyecto_Final.Forms
{
    public partial class FrmSeleccionMedico : Form
    {
        private List<Medico> _todosLosMedicos = new List<Medico>();
        private BindingList<MedicoRow> _binding;

        // Esta propiedad es el resultado de la matricula elegida
        public string MatriculaSeleccionada { get; private set; }

        public FrmSeleccionMedico()
        {
            InitializeComponent();
        }

        private void FrmSeleccionMedico_Load(object sender, EventArgs e)
        {
            CargarMedicos();
            ConfigurarGrilla();
            AplicarFiltroYMostrar();
        }

        private void CargarMedicos()
        {
            _todosLosMedicos = JsonHelper.LeerLista<Medico>(JsonHelper.MedicosPath);
        }

        private void ConfigurarGrilla()
        {
            dgvMedicosSeleccion.AutoGenerateColumns = false;
            dgvMedicosSeleccion.ReadOnly = true;
            dgvMedicosSeleccion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicosSeleccion.MultiSelect = false;
            dgvMedicosSeleccion.Columns.Clear();

            // Matricula
            var colMat = new DataGridViewTextBoxColumn();
            colMat.HeaderText = "Matrícula";
            colMat.DataPropertyName = "Matricula";
            colMat.Width = 90;
            dgvMedicosSeleccion.Columns.Add(colMat);

            // Nombre completo
            var colNom = new DataGridViewTextBoxColumn();
            colNom.HeaderText = "Nombre";
            colNom.DataPropertyName = "NombreCompleto";
            colNom.Width = 180;
            dgvMedicosSeleccion.Columns.Add(colNom);

            // Especialidad
            var colEsp = new DataGridViewTextBoxColumn();
            colEsp.HeaderText = "Especialidad";
            colEsp.DataPropertyName = "Especialidad";
            colEsp.Width = 140;
            dgvMedicosSeleccion.Columns.Add(colEsp);

            // Teléfono
            var colTel = new DataGridViewTextBoxColumn();
            colTel.HeaderText = "Teléfono";
            colTel.DataPropertyName = "Telefono";
            colTel.Width = 110;
            dgvMedicosSeleccion.Columns.Add(colTel);
        }

        private class MedicoRow
        {
            public string Matricula { get; set; }
            public string NombreCompleto { get; set; }
            public string Especialidad { get; set; }
            public string Telefono { get; set; }
        }

        private void AplicarFiltroYMostrar()
        {
            var filtro = (txtFiltroMedico.Text ?? "").Trim().ToLowerInvariant();

            var lista = _todosLosMedicos
                .Where(m =>
                    string.IsNullOrEmpty(filtro) ||
                    (m.Matricula ?? "").ToLower().Contains(filtro) ||
                    (m.Nombre ?? "").ToLower().Contains(filtro) ||
                    (m.Apellido ?? "").ToLower().Contains(filtro) ||
                    (m.Especialidad ?? "").ToLower().Contains(filtro)
                )
                .OrderBy(m => m.Apellido)
                .ThenBy(m => m.Nombre)
                .Select(m => new MedicoRow
                {
                    Matricula = m.Matricula,
                    NombreCompleto = m.Apellido + ", " + m.Nombre,
                    Especialidad = m.Especialidad,
                    Telefono = m.Telefono
                })
                .ToList();

            _binding = new BindingList<MedicoRow>(lista);
            dgvMedicosSeleccion.DataSource = _binding;
        }

        private MedicoRow SeleccionActual()
        {
            if (dgvMedicosSeleccion.CurrentRow?.DataBoundItem is MedicoRow row)
                return row;
            return null;
        }

        private void btnFiltrarMedico_Click(object sender, EventArgs e)
        {
            AplicarFiltroYMostrar();
        }

        private void dgvMedicosSeleccion_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            AceptarSeleccion();
        }

        private void btnAceptarMedico_Click(object sender, EventArgs e)
        {
            AceptarSeleccion();
        }

        private void AceptarSeleccion()
        {
            var sel = SeleccionActual();
            if (sel == null)
            {
                MessageBox.Show("Selecciona un médico.", "Seleccionar médico", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MatriculaSeleccionada = sel.Matricula;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelarMedico_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
