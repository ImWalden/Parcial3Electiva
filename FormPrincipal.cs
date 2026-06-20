using System.ComponentModel;

namespace Parcial3Electiva
{
    public partial class FormPrincipal : Form
    {
        private readonly BindingList<Usuario> _listaUsuarios = new();

        public FormPrincipal()
        {
            InitializeComponent();

            dgvUsuarios.DataSource = _listaUsuarios;

            dgvUsuarios.DataBindingComplete += (s, e) =>
            {
                if (dgvUsuarios.Columns.Count == 0) return;
                dgvUsuarios.Columns["Nombres"].HeaderText   = "Nombres";
                dgvUsuarios.Columns["Apellidos"].HeaderText = "Apellidos";
                dgvUsuarios.Columns["Cedula"].HeaderText    = "Cédula";
                dgvUsuarios.Columns["Edad"].HeaderText      = "Edad";
                dgvUsuarios.Columns["Correo"].HeaderText    = "Correo";
            };
        }

        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void txtEdad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text)   ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtCedula.Text)    ||
                string.IsNullOrWhiteSpace(txtEdad.Text)      ||
                string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show(
                    "Todos los campos son obligatorios. Por favor complete el formulario.",
                    "Campos vacíos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtEdad.Text, out int edad) || edad <= 0 || edad >= 120)
            {
                MessageBox.Show(
                    "La edad debe ser un valor entre 1 y 119 años.",
                    "Edad inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEdad.Clear();
                txtEdad.Focus();
                return;
            }

            if (!txtCorreo.Text.Contains('@'))
            {
                MessageBox.Show(
                    "El correo electrónico debe contener el carácter '@'.",
                    "Correo inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtCorreo.Focus();
                return;
            }

            var nuevoUsuario = new Usuario(
                txtNombres.Text.Trim(),
                txtApellidos.Text.Trim(),
                txtCedula.Text.Trim(),
                edad,
                txtCorreo.Text.Trim()
            );

            _listaUsuarios.Add(nuevoUsuario);

            LimpiarFormulario();

            MessageBox.Show(
                "Usuario registrado exitosamente.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtCedula.Clear();
            txtEdad.Clear();
            txtCorreo.Clear();
            txtNombres.Focus();
        }
    }
}
