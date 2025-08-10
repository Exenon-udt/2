using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using SistemaGestion;


namespace SistemaGestion
{
    public partial class LoginForm : Form
    {
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private TextBox txtClave;
        private Button btnIngresar;

        public LoginForm()
        {
            InitializeComponent();
            InicializarLogin();
        }

        private void InicializarLogin()
        {
            this.Text = "Inicio de Sesión";
            this.Width = 300;
            this.Height = 200;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblUsuario = new Label() { Text = "Usuario:", Left = 20, Top = 20, Width = 80 };
            txtUsuario = new TextBox() { Left = 110, Top = 20, Width = 140 };

            lblClave = new Label() { Text = "Contraseña:", Left = 20, Top = 60, Width = 80 };
            txtClave = new TextBox() { Left = 110, Top = 60, Width = 140, UseSystemPasswordChar = true };

            btnIngresar = new Button() { Text = "Ingresar", Left = 110, Top = 100, Width = 140 };
            btnIngresar.Click += BtnIngresar_Click;

            this.Controls.Add(lblUsuario);
            this.Controls.Add(txtUsuario);
            this.Controls.Add(lblClave);
            this.Controls.Add(txtClave);
            this.Controls.Add(btnIngresar);
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                con.Open();
                string query = "SELECT Rol FROM Usuarios WHERE NombreUsuario = @usuario AND Clave = @clave AND Activo = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@clave", clave);

                var rol = cmd.ExecuteScalar();

                if (rol != null)
                {
                    MessageBox.Show("Bienvenido " + usuario + " (Rol: " + rol.ToString() + ")", "Acceso correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // TODO: abrir ventana principal
                }
                else
                {
                    MessageBox.Show("Usuario o clave incorrectos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
