using Proyecto_Final.Domain;
using CentroMedico.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Proyecto_Final.Forms
{
    public partial class FrmFichaMedica : Form
    {
        private List<FichaMedica> _fichas = new List<FichaMedica>();
        private FichaMedica _actual = null;

        // Permite abrir pasando DNI
        public FrmFichaMedica(string dniPaciente = null)
        {
            InitializeComponent();
            if (!string.IsNullOrWhiteSpace(dniPaciente))
                txtDniPaciente.Text = dniPaciente;
        }

        private void FrmFichaMedica_Load(object sender, EventArgs e)
        {
            CargarBase();

            if (!string.IsNullOrWhiteSpace(txtDniPaciente.Text))
                CargarFicha(txtDniPaciente.Text.Trim());

            SetStatus("Listo.");
        }

        private void CargarBase()
        {
            _fichas = JsonHelper.LeerLista<FichaMedica>(JsonHelper.FichasPath);
        }

        private void CargarFicha(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
            {
                MessageBox.Show("Ingrese un DNI válido.", "Ficha Médica", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Verifica que exista el paciente en el json
            var pacientes = JsonHelper.LeerLista<Paciente>(JsonHelper.PacientesPath);
            if (!pacientes.Any(x => x.Dni == dni))
            {
                MessageBox.Show("No existe un paciente con ese DNI.", "Ficha Médica", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Busca ficha o crea una nueva
            _actual = _fichas.FirstOrDefault(x => x.DniPaciente == dni);
            if (_actual == null)
            {
                _actual = new FichaMedica { DniPaciente = dni };
                _fichas.Add(_actual);
            }

            txtDniPaciente.Text = _actual.DniPaciente ?? "";
            txtObservaciones.Text = _actual.Observaciones ?? "";

            RefrescarListas();
            SetStatus("Ficha cargada.");
        }

        private void RefrescarListas()
        {
            // Consultas
            lstConsultas.DataSource = null;
            lstConsultas.DataSource = new BindingSource(_actual.HistorialConsultas, null);

            // Diagnosticos
            lstDiagnosticos.DataSource = null;
            lstDiagnosticos.DataSource = new BindingSource(_actual.Diagnosticos, null);

            // Prescripciones
            lstPrescripciones.DataSource = null;
            lstPrescripciones.DataSource = new BindingSource(_actual.Prescripciones, null);
        }

        private void GuardarEnDisco()
        {
            JsonHelper.GuardarLista(JsonHelper.FichasPath, _fichas);
        }

        private void SetStatus(string msg)
        {
            if (lblStatus != null) lblStatus.Text = msg;
        }

        // Agregar
        private void btnAgregarConsulta_Click(object sender, EventArgs e)
        {
            if (_actual == null) { MessageBox.Show("Cargue una ficha primero."); return; }
            var txt = (txtNuevaConsulta.Text ?? "").Trim();
            if (txt.Length == 0) return;

            _actual.HistorialConsultas.Add(string.Format("{0:yyyy-MM-dd HH:mm} - {1}", DateTime.Now, txt));
            txtNuevaConsulta.Clear();
            RefrescarListas();
        }

        // Quitar
        private void btnQuitarConsulta_Click(object sender, EventArgs e)
        {
            if (_actual == null || lstConsultas.SelectedItem == null) return;
            _actual.HistorialConsultas.Remove(lstConsultas.SelectedItem.ToString());
            RefrescarListas();
        }

        private void btnAgregarDiagnostico_Click(object sender, EventArgs e)
        {
            if (_actual == null) { MessageBox.Show("Cargue una ficha primero."); return; }
            var txt = (txtNuevoDiagnostico.Text ?? "").Trim();
            if (txt.Length == 0) return;

            _actual.Diagnosticos.Add(txt);
            txtNuevoDiagnostico.Clear();
            RefrescarListas();
        }

        private void btnQuitarDiagnostico_Click(object sender, EventArgs e)
        {
            if (_actual == null || lstDiagnosticos.SelectedItem == null) return;
            _actual.Diagnosticos.Remove(lstDiagnosticos.SelectedItem.ToString());
            RefrescarListas();
        }

        private void btnAgregarPrescripcion_Click(object sender, EventArgs e)
        {
            if (_actual == null) { MessageBox.Show("Cargue una ficha primero."); return; }
            var txt = (txtNuevaPrescripcion.Text ?? "").Trim();
            if (txt.Length == 0) return;

            _actual.Prescripciones.Add(txt);
            txtNuevaPrescripcion.Clear();
            RefrescarListas();
        }

        private void btnQuitarPrescripcion_Click(object sender, EventArgs e)
        {
            if (_actual == null || lstPrescripciones.SelectedItem == null) return;
            _actual.Prescripciones.Remove(lstPrescripciones.SelectedItem.ToString());
            RefrescarListas();
        }

        // Guardar

        private void btnGuardarFicha_Click(object sender, EventArgs e)
        {
            if (_actual == null)
            {
                MessageBox.Show("No hay ficha cargada.", "Ficha Médica", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _actual.Observaciones = (txtObservaciones.Text ?? "").Trim();

            // Mantener unicidad 1:1 por DniPaciente
            _fichas.RemoveAll(x => x.DniPaciente == _actual.DniPaciente);
            _fichas.Add(_actual);

            GuardarEnDisco();
            MessageBox.Show("Ficha guardada correctamente.", "Ficha Médica", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SetStatus("Ficha guardada.");
        }

        private void btnCargarPorDni_Click(object sender, EventArgs e)
        {
            var dni = (txtBuscarDni == null ? "" : txtBuscarDni.Text).Trim();
            if (dni.Length == 0)
            {
                MessageBox.Show("Ingrese un DNI para cargar la ficha.");
                return;
            }
            CargarFicha(dni);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            mainForm frm = new mainForm();
            frm.Show();
            this.Close();
        }
    }
}
