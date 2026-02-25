using Proyecto_Final.Domain;
using CentroMedico.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Proyecto_Final.Forms
{
    public partial class FrmPacientes : Form
    {
        private BindingList<Paciente> _binding;
        private List<Paciente> _data;
        private bool _isEditing = false;
        private string _dniOriginal = null;

        public FrmPacientes()
        {
            InitializeComponent();
        }

        private void FrmPacientes_Load_1(object sender, EventArgs e)
        {
            CargarDatos();
            ConfigurarGrilla();
            LimpiarForm();
        }

        private void CargarDatos()
        {
            _data = JsonHelper.LeerLista<Paciente>(JsonHelper.PacientesPath);
            _binding = new BindingList<Paciente>(_data.OrderBy(x => x.Apellido).ThenBy(x => x.Nombre).ToList());
            dgvPacientes.DataSource = _binding;
        }

        private void ConfigurarGrilla()
        {
            dgvPacientes.AutoGenerateColumns = true;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.MultiSelect = false;
            dgvPacientes.ReadOnly = true;
        }

        private void Actualizar()
        {
            _binding = new BindingList<Paciente>(_data.OrderBy(x => x.Apellido).ThenBy(x => x.Nombre).ToList());
            dgvPacientes.DataSource = _binding;
        }

        //  Helpers de mapeo 
        private Paciente MapearForm()
        {
            return new Paciente
            {
                Dni = txtDni.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                FechaNacimiento = TryParseFecha(txtFechaNacimiento.Text.Trim(), out var f) ? f : null,
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };
        }

        private void CargarForm(Paciente p)
        {
            if (p == null) return;
            txtDni.Text = p.Dni;
            txtNombre.Text = p.Nombre;
            txtApellido.Text = p.Apellido;
            txtFechaNacimiento.Text = p.FechaNacimiento?.ToString("yyyy-MM-dd") ?? "";
            txtTelefono.Text = p.Telefono;
            txtEmail.Text = p.Email;
            txtDireccion.Text = p.Direccion;
        }

        private void LimpiarForm()
        {
            txtDni.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            txtDni.Focus();

            txtDni.ReadOnly = false;
            txtDni.TabStop = true;

            SetStatus("Listo.");
        }

        private bool TryParseFecha(string s, out DateTime? fecha)
        {
            fecha = null;
            if (string.IsNullOrWhiteSpace(s)) return true;
            if (DateTime.TryParse(s, out var f))
            {
                fecha = f;
                return true;
            }
            return false;
        }

        //  Validaciones 
        private bool Validar(Paciente p, out string errores)
        {
            var list = new List<string>();
            var DniRegex = new Regex(@"^\d{8}$");
            var telefonoRegex = new Regex(@"^\d{7,15}$");
            var emailRegex = new Regex(@"^\S+@\S+\.\S+$");

            if (string.IsNullOrWhiteSpace(p.Dni) || !DniRegex.IsMatch(p.Dni))
                list.Add("DNI inválido (8 dígitos).");
            if (string.IsNullOrEmpty(p.Nombre))
                list.Add("Nombre es obligatorio.");
            if (string.IsNullOrEmpty(p.Apellido))
                list.Add("Apellido es obligatorio.");
            if (!string.IsNullOrEmpty(p.Email) && !emailRegex.IsMatch(p.Email))
                list.Add("Email inválido.");
            if (!string.IsNullOrWhiteSpace(p.Telefono) && !telefonoRegex.IsMatch(p.Telefono))
                list.Add("El teléfono solo puede contener números (7 a 15 dígitos).");
            if (p.FechaNacimiento.HasValue && p.FechaNacimiento.Value > DateTime.Today)
                list.Add("Fecha de nacimiento no puede ser futura.");

            errores = string.Join(Environment.NewLine, list);
            return list.Count == 0;
        }

        private void SetStatus(string msg)
        {
            if (lblStatus != null) lblStatus.Text = msg;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var p = MapearForm();

            if (!Validar(p, out var errores))
            {
                MessageBox.Show(errores, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isEditing)
            {
                var idx = _data.FindIndex(x => x.Dni == _dniOriginal);
                if (idx < 0)
                {
                    MessageBox.Show("No se encontró el paciente a editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_dniOriginal != p.Dni && _data.Any(x => x.Dni == p.Dni))
                {
                    MessageBox.Show("Ya existe otro paciente con ese DNI.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _data[idx] = p;
                GuardarEnDisco();
                Actualizar();
                SeleccionarPorDni(p.Dni);
                SetStatus("Paciente actualizado.");

                _isEditing = false;
                _dniOriginal = null;
                LimpiarForm();
            }
            else
            {
                if (_data.Any(x => x.Dni == p.Dni))
                {
                    MessageBox.Show("Ya existe un paciente con ese DNI.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _data.Add(p);
                GuardarEnDisco();
                Actualizar();
                SeleccionarPorDni(p.Dni);
                SetStatus("Paciente agregado.");
                LimpiarForm();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var sel = PacienteSeleccionado();
            if (sel == null)
            {
                MessageBox.Show("Selecciona un paciente en la grilla.", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            CargarForm(sel);

            _isEditing = true;
            _dniOriginal = sel.Dni;
            txtDni.ReadOnly = true;
            txtDni.TabStop = false;

            SetStatus("Editando...");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var sel = PacienteSeleccionado();
            if (sel == null)
            {
                MessageBox.Show("Selecciona un paciente en la grilla.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var conf = MessageBox.Show($"¿Eliminar paciente {sel.Apellido}, {sel.Nombre} (DNI {sel.Dni})?",
                                       "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (conf == DialogResult.Yes)
            {
                _data.RemoveAll(x => x.Dni == sel.Dni);
                GuardarEnDisco();
                Actualizar();
                LimpiarForm();
                SetStatus("Paciente eliminado.");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtFiltro == null) return;
            var f = txtFiltro.Text.Trim().ToLowerInvariant();
            var query = _data.Where(x =>
                (x.Dni ?? "").ToLower().Contains(f) ||
                (x.Nombre ?? "").ToLower().Contains(f) ||
                (x.Apellido ?? "").ToLower().Contains(f)).ToList();

            dgvPacientes.DataSource = new BindingList<Paciente>(query);
            SetStatus($"{query.Count} resultado(s).");
        }

        //  Utilidades 
        private Paciente PacienteSeleccionado()
        {
            if (dgvPacientes.CurrentRow?.DataBoundItem is Paciente p) return p;
            return null;
        }

        private void SeleccionarPorDni(string dni)
        {
            foreach (DataGridViewRow row in dgvPacientes.Rows)
            {
                if (row.DataBoundItem is Paciente p && p.Dni == dni)
                {
                    row.Selected = true;
                    dgvPacientes.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void GuardarEnDisco()
        {
            JsonHelper.GuardarLista(JsonHelper.PacientesPath, _data);
        }

        private void dgvPacientes_SelectionChanged(object sender, EventArgs e)
        {
            var sel = PacienteSeleccionado();
            if (sel != null) CargarForm(sel);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            mainForm frm = new mainForm();
            frm.Show();
            this.Close();
        }

        private void btnFichaMedica_Click(object sender, EventArgs e)
        {
            var sel = PacienteSeleccionado();
            if (sel == null)
            {
                MessageBox.Show("Selecciona un paciente en la grilla.", "Ficha Médica", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var f = new FrmFichaMedica(sel.Dni))
                f.ShowDialog(this);
        }
        private void esLetra_KeyPress(object sender, KeyPressEventArgs e)
        {

            bool esLetra = char.IsLetter(e.KeyChar);

            // 2. Verifica si la tecla presionada es una tecla de control.

            bool esTeclaDeControl = char.IsControl(e.KeyChar);

            // 3. Permite espacios (opcional, si el campo puede tener más de una palabra)
            bool esEspacio = e.KeyChar == ' ';

            // Si NO es una letra Y NO es una tecla de control Y NO es un espacio, 

            if (!esLetra && !esTeclaDeControl && !esEspacio)
            {
                e.Handled = true; // Bloquea el caracter en el TextBox
            }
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
