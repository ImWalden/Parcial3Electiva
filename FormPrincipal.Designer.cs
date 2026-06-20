namespace Parcial3Electiva
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblNombres;
        private Label lblApellidos;
        private Label lblCedula;
        private Label lblEdad;
        private Label lblCorreo;

        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtCedula;
        private TextBox txtEdad;
        private TextBox txtCorreo;

        private Button btnRegistrar;
        private Button btnLimpiar;

        private DataGridView dgvUsuarios;

        private Panel panelForm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text          = "Gestión de Usuarios — Parcial Final Electiva";
            this.Size          = new Size(900, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize   = new Size(900, 620);
            this.BackColor     = Color.FromArgb(240, 242, 245);
            this.Font          = new Font("Segoe UI", 9.5f);

            panelForm = new Panel
            {
                Location  = new Point(20, 15),
                Size      = new Size(840, 195),
                BackColor = Color.White,
                Padding   = new Padding(15)
            };
            panelForm.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(
                    new Pen(Color.FromArgb(210, 215, 220), 1),
                    0, 0, panelForm.Width - 1, panelForm.Height - 1);
            };

            int labelX   = 30;
            int inputX   = 145;
            int rowH     = 38;
            int col2LblX = 480;
            int col2InpX = 600;

            lblNombres   = CreateLabel("Nombres:",   labelX,   20);
            txtNombres   = CreateTextBox(inputX,     18,       310);

            lblApellidos = CreateLabel("Apellidos:", col2LblX, 20);
            txtApellidos = CreateTextBox(col2InpX,   18,       215);

            lblCedula    = CreateLabel("Cédula:",    labelX,   20 + rowH);
            txtCedula    = CreateTextBox(inputX,     18 + rowH, 310);
            txtCedula.KeyPress += txtCedula_KeyPress;

            lblEdad      = CreateLabel("Edad:",      col2LblX, 20 + rowH);
            txtEdad      = CreateTextBox(col2InpX,   18 + rowH, 215);
            txtEdad.KeyPress += txtEdad_KeyPress;

            lblCorreo    = CreateLabel("Correo:",    labelX,   20 + rowH * 2);
            txtCorreo    = CreateTextBox(inputX,     18 + rowH * 2, 635);

            btnRegistrar = new Button
            {
                Text      = "✔  Registrar",
                Location  = new Point(labelX, 20 + rowH * 3 + 5),
                Size      = new Size(150, 38),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Click += btnRegistrar_Click;

            btnLimpiar = new Button
            {
                Text      = "✖  Limpiar",
                Location  = new Point(labelX + 165, 20 + rowH * 3 + 5),
                Size      = new Size(150, 38),
                BackColor = Color.FromArgb(107, 114, 128),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += btnLimpiar_Click;

            panelForm.Controls.AddRange(new Control[]
            {
                lblNombres, txtNombres, lblApellidos, txtApellidos,
                lblCedula,  txtCedula,  lblEdad,      txtEdad,
                lblCorreo,  txtCorreo,
                btnRegistrar, btnLimpiar
            });

            var lblTabla = new Label
            {
                Text      = "Usuarios registrados",
                Location  = new Point(20, 220),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81)
            };

            dgvUsuarios = new DataGridView
            {
                Location              = new Point(20, 245),
                Size                  = new Size(840, 310),
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                ReadOnly              = true,
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor       = Color.White,
                BorderStyle           = BorderStyle.None,
                RowHeadersVisible     = false,
                GridColor             = Color.FromArgb(229, 231, 235),
                Font                  = new Font("Segoe UI", 9.5f)
            };

            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 99, 235);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvUsuarios.EnableHeadersVisualStyles               = false;
            dgvUsuarios.ColumnHeadersHeight                     = 38;

            dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvUsuarios.DefaultCellStyle.SelectionBackColor       = Color.FromArgb(219, 234, 254);
            dgvUsuarios.DefaultCellStyle.SelectionForeColor       = Color.FromArgb(30, 58, 138);

            this.Controls.AddRange(new Control[] { panelForm, lblTabla, dgvUsuarios });
        }

        private static Label CreateLabel(string text, int x, int y) => new Label
        {
            Text      = text,
            Location  = new Point(x, y + 4),
            AutoSize  = true,
            ForeColor = Color.FromArgb(55, 65, 81),
            Font      = new Font("Segoe UI", 9.5f)
        };

        private static TextBox CreateTextBox(int x, int y, int width) => new TextBox
        {
            Location    = new Point(x, y),
            Size        = new Size(width, 26),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor   = Color.FromArgb(249, 250, 251)
        };
    }
}
