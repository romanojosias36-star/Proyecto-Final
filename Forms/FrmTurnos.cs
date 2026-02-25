using CentroMedico.Repositories;
using Proyecto_Final.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Proyecto_Final.Forms
{
    public partial class FrmTurnos : Form
    {
        private List<Turno> _data = new List<Turno>();
        private List<Medico> _medicos;
        private BindingList<Turno> _binding;

        public FrmTurnos()
        {
            InitializeComponent();
        }

        // Load
        private void FrmTurnos_Load(object sender, EventArgs e)
        {
            CargarDatos();
            ConfigurarGrilla();
            PrepararCombos();
            LimpiarForm();
            SetStatus("Listo.");
        }

        private void CargarDatos()
        {
            _data = JsonHelper.LeerLista<Turno>(JsonHelper.TurnosPath);
            _medicos = JsonHelper.LeerLista<Medico>(JsonHelper.MedicosPath);
            _binding = new BindingList<Turno>(_data.OrderBy(t => t.FechaHora).ToList());
            dgvTurnos.DataSource = _binding;

            AgregarColumnaNombreMedicoSiHaceFalta();
            CompletarColumnaNombreMedico();
        }

        private void ConfigurarGrilla()
        {
            dgvTurnos.AutoGenerateColumns = true;
            dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTurnos.MultiSelect = false;
            dgvTurnos.ReadOnly = true;
        }

        private void PrepararCombos()
        {
            cboEstado.Items.Clear();
            cboEstado.Items.AddRange(new object[] { "Pendiente", "Confirmado", "Cancelado", "Atendido" });
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.SelectedIndex = 0;

            cboMotivo.Items.Clear();
            cboMotivo.Items.AddRange(new object[] { "Particular", "Obra Social" });
            cboMotivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMotivo.SelectedIndex = 0;
        }

        private void Actualizar()
        {
            _binding = new BindingList<Turno>(_data.OrderBy(t => t.FechaHora).ToList());
            dgvTurnos.DataSource = _binding;

            AgregarColumnaNombreMedicoSiHaceFalta();
            CompletarColumnaNombreMedico();
        }

        // Helpers
        private void SetStatus(string msg)
        {
            if (lblStatus != null) lblStatus.Text = msg;
        }

        private DateTime CombinarFechaHora(DateTime fecha, DateTime hora)
        {
            return new DateTime(fecha.Year, fecha.Month, fecha.Day, hora.Hour, hora.Minute, 0);
        }

        private Turno MapearForm()
        {
            return new Turno
            {
                DniPaciente = (txtDniPaciente.Text ?? "").Trim(),
                MatriculaMedico = (txtMatriculaMedico.Text ?? "").Trim(),
                FechaHora = CombinarFechaHora(dtpFecha.Value.Date, dtpHora.Value),
                Motivo = cboMotivo.SelectedItem != null ? cboMotivo.SelectedItem.ToString() : "Particular",
                Estado = cboEstado.SelectedItem != null ? cboEstado.SelectedItem.ToString() : "Pendiente"
            };
        }

        private void CargarForm(Turno t)
        {
            if (t == null) return;
            txtDniPaciente.Text = t.DniPaciente;
            txtMatriculaMedico.Text = t.MatriculaMedico;
            dtpFecha.Value = t.FechaHora.Date;
            dtpHora.Value = DateTime.Today.Date.Add(t.FechaHora.TimeOfDay);
            cboMotivo.SelectedItem = t.Estado ?? "Particular";
            cboEstado.SelectedItem = t.Estado ?? "Pendiente";

            // Si cargas desde la grilla, bloquea el DNI
            HabilitarDni(false);
        }

        private void LimpiarForm()
        {
            txtDniPaciente.Clear();
            txtMatriculaMedico.Clear();
            dtpFecha.Value = DateTime.Today;
            dtpHora.Value = DateTime.Today.AddHours(9);
            cboMotivo.SelectedIndex = 0;
            cboEstado.SelectedIndex = 0;

            // En modo Nuevo permitimos escribir DNI
            HabilitarDni(true);
            txtDniPaciente.Focus();
        }

        private void HabilitarDni(bool habilitar)
        {
            txtDniPaciente.ReadOnly = !habilitar;
            txtDniPaciente.TabStop = habilitar;
        }

        private Turno TurnoSeleccionado()
        {
            if (dgvTurnos.CurrentRow?.DataBoundItem is Turno t) return t;
            return null;
        }

        private void SeleccionarPorDni(string dni)
        {
            foreach (DataGridViewRow row in dgvTurnos.Rows)
            {
                if (row.DataBoundItem is Turno t && t.DniPaciente == dni)
                {
                    row.Selected = true;
                    dgvTurnos.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void GuardarEnDisco()
        {
            JsonHelper.GuardarLista(JsonHelper.TurnosPath, _data);
        }

        // Validacion
        private bool Validar(Turno t, out string errores)
        {
            var list = new List<string>();
            var dniRegex = new Regex(@"^\d{7,8}$");
            var matriculaRegex = new Regex(@"^[A-Za-z0-9\-]{4,12}$");

            if (string.IsNullOrWhiteSpace(t.DniPaciente) || !dniRegex.IsMatch(t.DniPaciente))
                list.Add("DNI de paciente inválido (7–8 dígitos).");

            if (string.IsNullOrWhiteSpace(t.MatriculaMedico) || !matriculaRegex.IsMatch(t.MatriculaMedico))
                list.Add("Matrícula de médico inválida (4–12 alfanumérico/guion).");

            // Existencia de paciente y medico
            var pacientes = JsonHelper.LeerLista<Paciente>(JsonHelper.PacientesPath);
            if (!pacientes.Any(p => p.Dni == t.DniPaciente))
                list.Add("No existe un paciente con ese DNI.");

            var medicos = JsonHelper.LeerLista<Medico>(JsonHelper.MedicosPath);
            if (!medicos.Any(m => m.Matricula == t.MatriculaMedico))
                list.Add("No existe un médico con esa matrícula.");

            // Fecha/hora no pasada
            var ahora = DateTime.Now.AddMinutes(-1);
            if (t.FechaHora < ahora && t.Estado != "Atendido" && t.Estado != "Cancelado")
                list.Add("La fecha/hora del turno no puede ser pasada (salvo estado Atendido/Cancelado).");

            // fecha/hora para el mismo medico con otro paciente
            bool colisionMedico = _data.Any(x =>
                x.MatriculaMedico == t.MatriculaMedico &&
                x.FechaHora == t.FechaHora &&
                x.DniPaciente != t.DniPaciente);
            if (colisionMedico)
                list.Add("Ese médico ya tiene un turno en esa fecha/hora.");

            errores = string.Join(Environment.NewLine, list);
            return list.Count == 0;
        }

        // Botones
        private void btnNuevo_Click(object sender, EventArgs e) => LimpiarForm();

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var t = MapearForm();

            if (!Validar(t, out var errores))
            {
                MessageBox.Show(errores, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // si existe el DNI se actualiza si no, se agrega
            var existente = _data.FirstOrDefault(x => x.DniPaciente == t.DniPaciente);
            if (existente == null)
            {
                _data.Add(t);
                SetStatus("Turno agregado.");
            }
            else
            {
                var idx = _data.FindIndex(x => x.DniPaciente == t.DniPaciente);
                _data[idx] = t;
                SetStatus("Turno actualizado.");
            }

            GuardarEnDisco();
            Actualizar();
            SeleccionarPorDni(t.DniPaciente);
            LimpiarForm();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var sel = TurnoSeleccionado();
            if (sel == null)
            {
                MessageBox.Show("Selecciona un turno en la grilla.", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            CargarForm(sel); // esto bloquea el DNI
            SetStatus("Editando...");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var sel = TurnoSeleccionado();
            if (sel == null)
            {
                MessageBox.Show("Selecciona un turno en la grilla.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var conf = MessageBox.Show(
                $"¿Eliminar el turno del paciente {sel.DniPaciente} ({sel.FechaHora:G})?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (conf == DialogResult.Yes)
            {
                _data.RemoveAll(x => x.DniPaciente == sel.DniPaciente);
                GuardarEnDisco();
                Actualizar();
                LimpiarForm();
                SetStatus("Turno eliminado.");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarForm();

        // Filtros
        private void AplicarFiltroRapido(string filtroRaw)
        {
            // normalizamos lo que escribio el usuario
            var f = (filtroRaw ?? "").Trim().ToLowerInvariant();

            // si no hay filtro, mostramos todo ordenado por fecha
            if (string.IsNullOrEmpty(f))
            {
                dgvTurnos.DataSource = new BindingList<Turno>(
                    _data.OrderBy(t => t.FechaHora).ToList()
                );
                SetStatus(_data.Count + " turno(s).");
                return;
            }

            // intentamos parsear fecha breve
            DateTime fFecha;
            bool buscarPorFecha = DateTime.TryParse(filtroRaw, out fFecha);
            var diaBuscado = buscarPorFecha ? fFecha.Date : DateTime.MinValue.Date;

            // armamos el filtrado
            var resultado = _data.Where(t =>
                // DNI paciente
                (!string.IsNullOrEmpty(t.DniPaciente) &&
                    t.DniPaciente.ToLowerInvariant().Contains(f)) ||

                // Matricula medico
                (!string.IsNullOrEmpty(t.MatriculaMedico) &&
                    t.MatriculaMedico.ToLowerInvariant().Contains(f)) ||

                // Motivo
                (!string.IsNullOrEmpty(t.Motivo) &&
                    t.Motivo.ToLowerInvariant().Contains(f)) ||

                // Estado
                (!string.IsNullOrEmpty(t.Estado) &&
                    t.Estado.ToLowerInvariant().Contains(f)) ||

                // Fecha/hora como texto simple
                t.FechaHora.ToString("dd/MM/yyyy HH:mm").ToLowerInvariant().Contains(f) ||

                // Fecha exacta de dia si escribio algo que parece fecha
                (buscarPorFecha && t.FechaHora.Date == diaBuscado)
            )
            .OrderBy(t => t.FechaHora)
            .ToList();

            dgvTurnos.DataSource = new BindingList<Turno>(resultado);
            SetStatus(resultado.Count + " turno(s) filtrado(s).");
        }

        private void txtFiltroGeneral_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroRapido(txtFiltroGeneral.Text);
        }

        private void txtMatriculaMedico_Click(object sender, EventArgs e)
        {
            using (var selector = new FrmSeleccionMedico())
            {
                var result = selector.ShowDialog(this);

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(selector.MatriculaSeleccionada))
                {
                    txtMatriculaMedico.Text = selector.MatriculaSeleccionada;
                    txtMatriculaMedico.ReadOnly = true;
                    txtMatriculaMedico.TabStop = false;

                    SetStatus("Médico asignado: " + selector.MatriculaSeleccionada);
                }
            }
        }
        private void txtMatriculaMedico_Enter(object sender, EventArgs e)
        {
            txtMatriculaMedico_Click(sender, e);
        }

        private void AgregarColumnaNombreMedicoSiHaceFalta()
        {
            // Si ya existe, no la volvemos a crear
            if (dgvTurnos.Columns.Contains("NombreMedico"))
                return;

            int insertIndex = dgvTurnos.Columns.Contains("MatriculaMedico")
                ? dgvTurnos.Columns["MatriculaMedico"].Index + 1
                : dgvTurnos.Columns.Count;

            var colNombreMedico = new DataGridViewTextBoxColumn();
            colNombreMedico.HeaderText = "Nombre Médico";
            colNombreMedico.Name = "NombreMedico";
            colNombreMedico.ReadOnly = true;
            colNombreMedico.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dgvTurnos.Columns.Insert(insertIndex, colNombreMedico);
        }
        private void CompletarColumnaNombreMedico()
        {
            foreach (DataGridViewRow row in dgvTurnos.Rows)
            {
                if (row.Cells["MatriculaMedico"]?.Value == null)
                {
                    continue;
                }

                string matricula = row.Cells["MatriculaMedico"].Value.ToString();

                var medico = _medicos.FirstOrDefault(m => m.Matricula == matricula);

                string nombreAMostrar;
                if (medico != null)
                {
                    nombreAMostrar = medico.Apellido + ", " + medico.Nombre;
                }
                else
                {
                    nombreAMostrar = "(No encontrado)";
                }

                if (row.Cells["NombreMedico"] != null)
                {
                    row.Cells["NombreMedico"].Value = nombreAMostrar;
                }
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            mainForm frm = new mainForm();
            frm.Show();
            this.Close();
        }

        private void txtDniPaciente_TextChanged(object sender, EventArgs e)
        {

        }
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {

            bool esNumero = char.IsDigit(e.KeyChar);


            bool esTeclaDeControl = char.IsControl(e.KeyChar);


            if (!esNumero && !esTeclaDeControl)
            {
                e.Handled = true;
            }
        }
        private void textBoxSinSimbolos_KeyPress(object sender, KeyPressEventArgs e)
        {

            bool esNumero = char.IsDigit(e.KeyChar);


            bool esLetra = char.IsLetter(e.KeyChar);


            bool esControl = char.IsControl(e.KeyChar);


            bool esEspacio = e.KeyChar == ' ';

            if (!esNumero && !esLetra && !esControl && !esEspacio)
            {
                e.Handled = true;
            }
        }
    }
}