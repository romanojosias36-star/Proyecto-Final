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
    public partial class FrmMedicos : Form
    {
        private BindingList<Medico> _binding;
        private List<Medico> _data;
        private bool _isEditing = false;
        private string _matriculaOriginal = null;

        public FrmMedicos()
        {
            InitializeComponent();
        }

        private void FrmMedicos_Load(object sender, EventArgs e)
        {
            CargarDatos();
            ConfigurarGrilla();
            LimpiarForm();
        }

        private void CargarDatos()
        {
            _data = JsonHelper.LeerLista<Medico>(JsonHelper.MedicosPath);
            _binding = new BindingList<Medico>(_data.OrderBy(x => x.Apellido).ThenBy(x => x.Nombre).ToList());
            dgvMedicos.DataSource = _binding;
        }

        private void ConfigurarGrilla()
        {
            dgvMedicos.AutoGenerateColumns = true;
            dgvMedicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicos.MultiSelect = false;
            dgvMedicos.ReadOnly = true;
        }

        private void Actualizar()
        {
            _binding = new BindingList<Medico>(_data.OrderBy(x => x.Apellido).ThenBy(x => x.Nombre).ToList());
            dgvMedicos.DataSource = _binding;
        }

        // Helpers
        private Medico MapearForm() => new Medico
        {
            Matricula = txtMatricula.Text.Trim(),
            Nombre = txtNombre.Text.Trim(),
            Apellido = txtApellido.Text.Trim(),
            Especialidad = txtEspecialidad.Text.Trim(),
            Telefono = txtTelefono.Text.Trim(),
            Email = txtEmail.Text.Trim()
        };

        private void CargarForm(Medico m)
        {
            if (m == null) return;
            txtMatricula.Text = m.Matricula;
            txtNombre.Text = m.Nombre;
            txtApellido.Text = m.Apellido;
            txtEspecialidad.Text = m.Especialidad;
            txtTelefono.Text = m.Telefono;
            txtEmail.Text = m.Email;
        }

        private void LimpiarForm()
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtEspecialidad.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();

            txtMatricula.ReadOnly = false;
            txtMatricula.TabStop = true;

            _isEditing = false;
            _matriculaOriginal = null;
            
            SetStatus("Listo.");
        }

        private void SetStatus(string msg)
        {
            if (lblStatus != null) lblStatus.Text = msg;
        }

        // Validacion
        private bool Validar(Medico m, out string errores)
        {
            var list = new List<string>();
            var matriculaRegex = new Regex(@"^[A-Za-z0-9\-]{4,12}$");
            var textoRegex = new Regex(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");
            var telefonoRegex = new Regex(@"^\d{7,15}$");
            var emailRegex = new Regex(@"^\S+@\S+\.\S+$");

            if (string.IsNullOrWhiteSpace(m.Matricula) || !matriculaRegex.IsMatch(m.Matricula))
                list.Add("Matrícula inválida (4–12 caracteres, letras/números/guion).");
            if (string.IsNullOrWhiteSpace(m.Nombre) || !textoRegex.IsMatch(m.Nombre))
                list.Add("Nombre solo letras y espacios.");
            if (string.IsNullOrWhiteSpace(m.Apellido) || !textoRegex.IsMatch(m.Apellido))
                list.Add("Apellido solo letras y espacios.");
            if (string.IsNullOrWhiteSpace(m.Especialidad) || !textoRegex.IsMatch(m.Especialidad))
                list.Add("Especialidad solo letras y espacios.");
            if (!string.IsNullOrWhiteSpace(m.Telefono) && !telefonoRegex.IsMatch(m.Telefono))
                list.Add("El teléfono solo puede contener números (7 a 15 dígitos).");
            if (!string.IsNullOrWhiteSpace(m.Email) && !emailRegex.IsMatch(m.Email))
                list.Add("Email inválido.");

            errores = string.Join(Environment.NewLine, list);
            return list.Count == 0;
        }

        private void GuardarEnDisco() =>
            JsonHelper.GuardarLista(JsonHelper.MedicosPath, _data);

        private Medico MedicoSeleccionado()
        {
            if (dgvMedicos.CurrentRow?.DataBoundItem is Medico m) return m;
            return null;
        }

        private void SeleccionarPorMatricula(string mat)
        {
            foreach (DataGridViewRow row in dgvMedicos.Rows)
            {
                if (row.DataBoundItem is Medico m && m.Matricula == mat)
                {
                    row.Selected = true;
                    dgvMedicos.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        // Botones

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var m = MapearForm();
            if (!Validar(m, out var errores))
            {
                MessageBox.Show(errores, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isEditing)
            {
                var idx = _data.FindIndex(x => x.Matricula == _matriculaOriginal);
                if (idx < 0)
                {
                    MessageBox.Show("No se encontró el médico a editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_matriculaOriginal != m.Matricula && _data.Any(x => x.Matricula == m.Matricula))
                {
                    MessageBox.Show("Ya existe otro médico con esa matrícula.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _data[idx] = m;
                GuardarEnDisco();
                Actualizar();
                SeleccionarPorMatricula(m.Matricula);
                SetStatus("Médico actualizado.");
                LimpiarForm();
            }
            else
            {
                if (_data.Any(x => x.Matricula == m.Matricula))
                {
                    MessageBox.Show("Ya existe un médico con esa matrícula.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _data.Add(m);
                GuardarEnDisco();
                Actualizar();
                SeleccionarPorMatricula(m.Matricula);
                SetStatus("Médico agregado.");
                LimpiarForm();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var sel = MedicoSeleccionado();
            if (sel == null)
            {
                MessageBox.Show("Selecciona un médico en la grilla.", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            CargarForm(sel);
            _isEditing = true;
            _matriculaOriginal = sel.Matricula;
            txtMatricula.ReadOnly = true;
            txtMatricula.TabStop = false;
            SetStatus("Editando...");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var sel = MedicoSeleccionado();
            if (sel == null)
            {
                MessageBox.Show("Selecciona un médico en la grilla.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var conf = MessageBox.Show($"¿Eliminar médico {sel.Apellido}, {sel.Nombre} (Matrícula {sel.Matricula})?",
                                       "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (conf == DialogResult.Yes)
            {
                _data.RemoveAll(x => x.Matricula == sel.Matricula);
                GuardarEnDisco();
                Actualizar();
                LimpiarForm();
                SetStatus("Médico eliminado.");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarForm();

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtFiltro == null) return;
            var f = txtFiltro.Text.Trim().ToLowerInvariant();
            var query = _data.Where(x =>
                (x.Matricula ?? "").ToLower().Contains(f) ||
                (x.Nombre ?? "").ToLower().Contains(f) ||
                (x.Apellido ?? "").ToLower().Contains(f) ||
                (x.Especialidad ?? "").ToLower().Contains(f)).ToList();

            dgvMedicos.DataSource = new BindingList<Medico>(query);
            SetStatus($"{query.Count} resultado(s).");
        }

        private void dgvMedicos_SelectionChanged(object sender, EventArgs e)
        {
            if (_isEditing) return;
            var sel = MedicoSeleccionado();
            if (sel != null) CargarForm(sel);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            mainForm frm = new mainForm();
            frm.Show();
            this.Close();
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
