using System;
using System.Windows.Forms;

namespace MiAgenda1
{
    public class LoginForm : Form
    {
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnLogin;

        public LoginForm()
        {
            this.Text = "Login";
            this.Width = 300;
            this.Height = 200;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblUsuario = new Label { Text = "Usuario:", Left = 20, Top = 20, Width = 80 };
            this.Controls.Add(lblUsuario);
            txtUsuario = new TextBox { Left = 110, Top = 20, Width = 150 };
            this.Controls.Add(txtUsuario);

            Label lblContrasena = new Label { Text = "Contraseña:", Left = 20, Top = 60, Width = 80 };
            this.Controls.Add(lblContrasena);
            txtContrasena = new TextBox { Left = 110, Top = 60, Width = 150, PasswordChar = '*' };
            this.Controls.Add(txtContrasena);

            btnLogin = new Button { Text = "Ingresar", Left = 110, Top = 100, Width = 100 };
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Validación simple
            if ((txtUsuario.Text == "admin" || txtUsuario.Text == "general") && txtContrasena.Text == "1234")
            {
                FormAgenda agendaForm = new FormAgenda(txtUsuario.Text); // Enviamos el tipo de usuario
                agendaForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }
    }
}
