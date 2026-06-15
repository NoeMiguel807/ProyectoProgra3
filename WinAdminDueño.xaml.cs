using System;
using System.Data;
using System.Linq;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class WinAdminDueño : Window
    {
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter = new BarberiaDataSetTableAdapters.UsuariosTableAdapter();
        private BarberiaDataSetTableAdapters.ServiciosTableAdapter serviciosAdapter = new BarberiaDataSetTableAdapters.ServiciosTableAdapter();
        private BarberiaDataSetTableAdapters.CitasTableAdapter citasAdapter = new BarberiaDataSetTableAdapters.CitasTableAdapter();
        private BarberiaDataSet ds = new BarberiaDataSet();
        private int idUsuarioLogueado;

        public WinAdminDueño(int idUsuario)
        {
            InitializeComponent();
            idUsuarioLogueado = idUsuario;
            CargarUsuarios();
            CargarServicios();
            CargarCitas();
        }

        private void CargarUsuarios()
        {
            var dsTemp = new BarberiaDataSet();

            usuariosAdapter.Fill(dsTemp.Usuarios);
            var rolesAdapter = new BarberiaDataSetTableAdapters.RolesTableAdapter();
            rolesAdapter.Fill(dsTemp.Roles);

            var query = from u in dsTemp.Usuarios
                        join r in dsTemp.Roles on u.IdRol equals r.IdRol
                        select new
                        {
                            u.IdUsuario,
                            u.NombreUsuario,
                            u.NombreCompleto,

                            Email = u.IsEmailNull() ? "Sin correo" : u.Email,
                            Telefono = u.IsTelefonoNull() ? "Sin teléfono" : u.Telefono,

                            Rol = r.NombreRol,
                            Activo = u.Activo
                        };

            dgUsuarios.ItemsSource = query.ToList();
        }

        private void CargarServicios()
        {
            var dsTemp = new BarberiaDataSet();

            serviciosAdapter.Fill(dsTemp.Servicios);

            var query = from s in dsTemp.Servicios
                        select new
                        {
                            s.IdServicio,
                            s.NombreServicio,
                            Precio = s.Precio,
                            Duracion = s.DuracionMinutos,
                            Descripcion = s.IsDescripcionNull() ? "Sin descripción" : s.Descripcion,
                            Activo = s.Activo
                        };

            dgServicios.ItemsSource = query.ToList();
        }
        private void CargarCitas()
        {
            var dsTemp = new BarberiaDataSet();

            citasAdapter.Fill(dsTemp.Citas);
            usuariosAdapter.Fill(dsTemp.Usuarios);
            serviciosAdapter.Fill(dsTemp.Servicios);

            var query = from c in dsTemp.Citas
                        join cli in dsTemp.Usuarios on c.IdCliente equals cli.IdUsuario
                        join bar in dsTemp.Usuarios on c.IdBarbero equals bar.IdUsuario
                        join s in dsTemp.Servicios on c.IdServicio equals s.IdServicio
                        select new
                        {
                            c.IdCita,
                            Cliente = cli.NombreCompleto,
                            Barbero = bar.NombreCompleto,
                            Servicio = s.NombreServicio,
                            Fecha = c.FechaHora,
                            Estado = c.Estado,
                            Nota = c.IsNotaNull() ? "Sin notas" : c.Nota
                        };

            dgCitas.ItemsSource = query.ToList();
        }

        private void dgUsuarios_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgUsuarios.SelectedItem == null) return;

            dynamic row = dgUsuarios.SelectedItem;
            int id = row.IdUsuario;

            new VentanaDetalleUsuario(id)
            {
                Owner = this
            }.ShowDialog();
        }
        private void dgCitas_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgCitas.SelectedItem == null) return;

            dynamic row = dgCitas.SelectedItem;
            int id = row.IdCita;

            new VentanaEditarCita(id, true)
            {
                Owner = this
            }.ShowDialog();
        }

        private void btnNuevoBarbero_Click(object sender, RoutedEventArgs e)
        {
            VentanaNuevoUsuario ventana = new VentanaNuevoUsuario(2, "Barbero");
            if (ventana.ShowDialog() == true) CargarUsuarios();
        }

        private void btnNuevoCliente_Click(object sender, RoutedEventArgs e)
        {
            VentanaNuevoUsuario ventana = new VentanaNuevoUsuario(3, "Cliente");
            if (ventana.ShowDialog() == true) CargarUsuarios();
        }

        private void btnActivarUsuario_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsuarios.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            dynamic row = dgUsuarios.SelectedItem;

            int id = row.IdUsuario;

            var dsTemp = new BarberiaDataSet();
            usuariosAdapter.Fill(dsTemp.Usuarios);

            var usuario = dsTemp.Usuarios.FirstOrDefault(u => u.IdUsuario == id);

            if (usuario == null)
            {
                MessageBox.Show("Usuario no encontrado");
                return;
            }

            usuario.Activo = !usuario.Activo;

            usuariosAdapter.Update(dsTemp.Usuarios);

            MessageBox.Show($"Usuario {(usuario.Activo ? "activado" : "desactivado")} correctamente");

            CargarUsuarios();
        }

        private void btnNuevoServicio_Click(object sender, RoutedEventArgs e)
        {
            VentanaServicio ventana = new VentanaServicio();
            if (ventana.ShowDialog() == true) CargarServicios();
        }

        private void btnEditarServicio_Click(object sender, RoutedEventArgs e)
        {
            if (dgServicios.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un servicio");
                return;
            }

            dynamic row = dgServicios.SelectedItem;

            int id = row.IdServicio;

            VentanaServicio ventana = new VentanaServicio(id);
            if (ventana.ShowDialog() == true)
                CargarServicios();
        }

        private void btnToggleServicio_Click(object sender, RoutedEventArgs e)
        {
            if (dgServicios.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un servicio");
                return;
            }

            dynamic row = dgServicios.SelectedItem;
            int id = row.IdServicio;

            serviciosAdapter.Fill(ds.Servicios);

            var servicio = ds.Servicios.FirstOrDefault(s => s.IdServicio == id);

            if (servicio == null)
            {
                MessageBox.Show("Servicio no encontrado");
                return;
            }

            servicio.Activo = !servicio.Activo;

            serviciosAdapter.Update(ds.Servicios);

            MessageBox.Show(servicio.Activo ? "Servicio activado" : "Servicio desactivado");

            CargarServicios();
        }
        private void btnEliminarFisicoServicio_Click(object sender, RoutedEventArgs e)
        {
            if (dgServicios.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un servicio");
                return;
            }

            dynamic row = dgServicios.SelectedItem;
            int id = row.IdServicio;

            if (MessageBox.Show("¿Eliminar definitivamente este servicio?", "Confirmar",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            // CARGAR DATOS REALES
            serviciosAdapter.Fill(ds.Servicios);

            var servicio = ds.Servicios.FirstOrDefault(s => s.IdServicio == id);

            if (servicio == null)
            {
                MessageBox.Show("Servicio no encontrado");
                return;
            }

            // REGLA 1: debe estar inactivo
            if (servicio.Activo)
            {
                MessageBox.Show("No se puede eliminar un servicio activo");
                return;
            }

            // REGLA 2: sin citas pendientes
            citasAdapter.Fill(ds.Citas);

            bool tieneCitas = ds.Citas.Any(c =>
                c.IdServicio == id &&
                c.Estado == "Pendiente");

            if (tieneCitas)
            {
                MessageBox.Show("No se puede eliminar. Tiene citas pendientes.");
                return;
            }

            //ELIMINACIÓN REAL 
            servicio.Delete();

            serviciosAdapter.Update(ds.Servicios);

            MessageBox.Show("Servicio eliminado definitivamente");

            CargarServicios();
        }

        private void btnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            CargarUsuarios();
            CargarServicios();
            CargarCitas();
        }

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }

        private void ReporteCitasDelMes()
        {
            citasAdapter.Fill(ds.Citas);

            var mesActual = DateTime.Now.Month;
            var añoActual = DateTime.Now.Year;

            int total = ds.Citas.Count(c =>
                c.FechaHora.Month == mesActual &&
                c.FechaHora.Year == añoActual);

            MessageBox.Show($"Citas este mes: {total}");
        }
        private void ClienteFrecuente()
        {
            citasAdapter.Fill(ds.Citas);
            usuariosAdapter.Fill(ds.Usuarios);

            var query = ds.Citas
                .GroupBy(c => c.IdCliente)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            if (query == null)
            {
                MessageBox.Show("No hay citas registradas");
                return;
            }

            var cliente = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == query.Key);

            if (cliente == null)
            {
                MessageBox.Show("Cliente no encontrado");
                return;
            }

            MessageBox.Show($"Cliente más frecuente: {cliente.NombreCompleto} ({query.Count()} citas)");
        }
        private void BarberoTop()
        {
            citasAdapter.Fill(ds.Citas);
            usuariosAdapter.Fill(ds.Usuarios);

            if (ds.Citas.Count == 0)
            {
                MessageBox.Show("No hay citas registradas");
                return;
            }

            var grupo = ds.Citas
                .GroupBy(c => c.IdBarbero)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            if (grupo == null)
            {
                MessageBox.Show("No se pudo calcular barbero top");
                return;
            }

            var barbero = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == grupo.Key);

            if (barbero == null)
            {
                MessageBox.Show("Barbero no encontrado");
                return;
            }

            MessageBox.Show($"Barbero más ocupado: {barbero.NombreCompleto} ({grupo.Count()} citas)");
        }
        private void btnCitasMes_Click(object sender, RoutedEventArgs e)
        {
            ReporteCitasDelMes();
        }

        private void btnClienteFrecuente_Click(object sender, RoutedEventArgs e)
        {
            ClienteFrecuente();
        }

        private void btnBarberoTop_Click(object sender, RoutedEventArgs e)
        {
            BarberoTop();
        }
    }
}