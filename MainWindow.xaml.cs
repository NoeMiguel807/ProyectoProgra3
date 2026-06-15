using System;
using System.Data;
using System.Linq;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class MainWindow : Window
    {
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter =
            new BarberiaDataSetTableAdapters.UsuariosTableAdapter();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (usuario == "" || password == "")
            {
                lblMensaje.Text = "Complete los campos";
                return;
            }

            var ds = new BarberiaDataSet();
            usuariosAdapter.Fill(ds.Usuarios);

            var user = ds.Usuarios.FirstOrDefault(u =>
                u.NombreUsuario == usuario &&
                u.Contrasena == password &&
                u.Activo == true
            );

            if (user == null)
            {
                lblMensaje.Text = "Usuario o contraseña incorrectos";
                return;
            }

            //Mensaje de bienvenida
            MessageBox.Show(
                "Bienvenido " + user.NombreCompleto,
                "Acceso correcto",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

           //ingresar por rol
            if (user.IdRol == 1)
            {
                new WinAdminDueño(user.IdUsuario).Show();
            }
            else if (user.IdRol == 2)
            {
                new WinBarbero(user.IdUsuario).Show();
            }
            else if (user.IdRol == 3)
            {
                new WinCliente(user.IdUsuario).Show();
            }

            this.Close();
        }

        private void btnRegistrate_Click(object sender, RoutedEventArgs e)
        {
            new WinSignUp().ShowDialog();
            this.Close();
        }

        private void txtOlvidarPass_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            string userInput = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese su usuario:",
                "Recuperar contraseña",
                ""
            );

            if (string.IsNullOrWhiteSpace(userInput))
                return;

            string celularInput = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese su número de celular:",
                "Verificación",
                ""
            );

            if (string.IsNullOrWhiteSpace(celularInput))
                return;

            var ds = new BarberiaDataSet();
            usuariosAdapter.Fill(ds.Usuarios);

            var u = ds.Usuarios.FirstOrDefault(x =>
                x.NombreUsuario.Trim().ToLower() == userInput.Trim().ToLower()
                && !x.IsTelefonoNull()
                && x.Telefono.Trim().Replace(" ", "") ==
                   celularInput.Trim().Replace(" ", "")
            );

            if (u == null)
            {
                MessageBox.Show("Datos incorrectos");
                return;
            }

            // NUEVA CONTRASEÑA
            string nuevaPass = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese nueva contraseña:",
                "Cambio de contraseña",
                ""
            );

            if (string.IsNullOrWhiteSpace(nuevaPass))
                return;

            //VALIDACIONES
            if (nuevaPass.Length < 6 || !nuevaPass.Any(char.IsUpper))
            {
                MessageBox.Show("La contraseña debe tener mínimo 6 caracteres y al menos una mayúscula");
                return;
            }

            u.Contrasena = nuevaPass;

            usuariosAdapter.Update(ds.Usuarios);

            MessageBox.Show("Contraseña actualizada correctamente");
        }
    }
}