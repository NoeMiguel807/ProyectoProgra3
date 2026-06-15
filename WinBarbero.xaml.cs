using System;
using System.Data;
using System.Linq;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class WinBarbero : Window
    {
        private BarberiaDataSetTableAdapters.CitasTableAdapter citasAdapter = new BarberiaDataSetTableAdapters.CitasTableAdapter();
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter = new BarberiaDataSetTableAdapters.UsuariosTableAdapter();
        private BarberiaDataSetTableAdapters.ServiciosTableAdapter serviciosAdapter = new BarberiaDataSetTableAdapters.ServiciosTableAdapter();
        private BarberiaDataSet ds = new BarberiaDataSet();
        private int idBarbero;

        public WinBarbero(int id)
        {
            InitializeComponent();
            idBarbero = id;
            CargarMisCitas();
            CargarClientes();
            CargarServicios();
            CargarHorasIniciales();
            CargarDatosPersonales();
        }

        private void CargarMisCitas()
        {
            citasAdapter.Fill(ds.Citas);
            usuariosAdapter.Fill(ds.Usuarios);
            serviciosAdapter.Fill(ds.Servicios);

            var query = from c in ds.Citas
                        join u in ds.Usuarios on c.IdCliente equals u.IdUsuario
                        join b in ds.Usuarios on c.IdBarbero equals b.IdUsuario
                        join s in ds.Servicios on c.IdServicio equals s.IdServicio
                        where c.IdBarbero == idBarbero
                        select new
                        {
                            c.IdCita,
                            Cliente = u.NombreCompleto,
                            Barbero = b.NombreCompleto,
                            Servicio = s.NombreServicio,
                            c.FechaHora,
                            c.Estado,
                            Nota = c.IsNotaNull() ? "" : c.Nota
                        };

            dgMisCitas.ItemsSource = query.ToList();
        }
        private void CargarClientes()
        {
            usuariosAdapter.Fill(ds.Usuarios);
            var clientes = ds.Usuarios.Where(u => u.IdRol == 3 && u.Activo == true).CopyToDataTable();
            cmbClientes.ItemsSource = clientes.DefaultView;
            cmbClientes.DisplayMemberPath = "NombreCompleto";
            cmbClientes.SelectedValuePath = "IdUsuario";
        }

        private void CargarServicios()
        {
            serviciosAdapter.Fill(ds.Servicios);
            var servicios = ds.Servicios.Where(s => s.Activo == true).CopyToDataTable();
            cmbServicios.ItemsSource = servicios.DefaultView;
            cmbServicios.DisplayMemberPath = "NombreServicio";
            cmbServicios.SelectedValuePath = "IdServicio";
        }

        private void CargarHorasIniciales()
        {
            cmbHora.Items.Clear();
            for (int i = 9; i <= 19; i++)
            {
                cmbHora.Items.Add($"{i:00}:00");
                if (i < 19) cmbHora.Items.Add($"{i:00}:30");
            }
            if (cmbHora.Items.Count > 0) cmbHora.SelectedIndex = 0;
        }

        private void CargarDatosPersonales()
        {
            usuariosAdapter.Fill(ds.Usuarios);
            var barbero = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == idBarbero);
            if (barbero != null)
            {
                txtUsuario.Text = barbero.NombreUsuario;
                txtNombre.Text = barbero.NombreCompleto;
                txtEmail.Text = barbero.Email;
                lblTitulo.Text = $"PANEL DEL BARBERO - {barbero.NombreCompleto}";
            }
        }

        // Evento: cambiar servicio -> actualizar precio/duración y filtrar horas
        private void cmbServicios_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbServicios.SelectedItem is DataRowView row)
            {
                lblPrecio.Text = $"${row["Precio"]:F2}";
                lblDuracion.Text = $"{row["DuracionMinutos"]} min";
                FiltrarHorasDisponibles();
            }
        }

        // Evento: cambiar fecha -> filtrar horas
        private void dpFecha_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            FiltrarHorasDisponibles();
        }

        // Filtrar horas disponibles según barbero, servicio y fecha
        private void FiltrarHorasDisponibles()
        {
            if (cmbClientes.SelectedValue == null || cmbServicios.SelectedValue == null || dpFecha.SelectedDate == null)
                return;

            int idBarberoSeleccionado = idBarbero; // el propio barbero
            DateTime fecha = dpFecha.SelectedDate.Value;
            int duracion = Convert.ToInt32(((DataRowView)cmbServicios.SelectedItem)["DuracionMinutos"]);

            // Obtener citas ocupadas del barbero en esa fecha
            citasAdapter.Fill(ds.Citas);
            var citasOcupadas = ds.Citas.Where(c => c.IdBarbero == idBarberoSeleccionado &&
                                                    c.Estado != "Cancelada" &&
                                                    c.FechaHora.Date == fecha.Date);
            cmbHora.Items.Clear();
            for (int h = 9; h <= 19; h++)
            {
                for (int m = 0; m < 60; m += 30)
                {
                    DateTime inicio = new DateTime(fecha.Year, fecha.Month, fecha.Day, h, m, 0);
                    DateTime fin = inicio.AddMinutes(duracion);
                    if (fin.Hour > 20 || (fin.Hour == 20 && fin.Minute > 0)) continue;
                    if (inicio < DateTime.Now) continue;

                    bool disponible = true;
                    foreach (var cita in citasOcupadas)
                    {
                        DateTime citaFin = cita.FechaHora.AddMinutes(duracion); // duración del servicio en la cita, pero necesitas la duración real. Simplificamos:
                        // Mejor usar la duración del servicio de la cita:
                        var servicioCita = ds.Servicios.FirstOrDefault(s => s.IdServicio == cita.IdServicio);
                        int duracionCita = servicioCita != null ? servicioCita.DuracionMinutos : 30;
                        DateTime finCita = cita.FechaHora.AddMinutes(duracionCita);
                        if (inicio < finCita && fin > cita.FechaHora) { disponible = false; break; }
                    }
                    if (disponible) cmbHora.Items.Add($"{h:00}:{m:00}");
                }
            }
            if (cmbHora.Items.Count == 0) cmbHora.Items.Add("No hay horas");
            else cmbHora.SelectedIndex = 0;
        }

        // Guardar nueva cita
        private void btnGuardarCita_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbClientes.SelectedValue == null || cmbServicios.SelectedValue == null ||
                    dpFecha.SelectedDate == null || cmbHora.SelectedItem == null ||
                    cmbHora.SelectedItem.ToString() == "No hay horas")
                {
                    MessageBox.Show("Complete todos los datos correctamente");
                    return;
                }

                int idCliente = Convert.ToInt32(cmbClientes.SelectedValue);
                int idServicio = Convert.ToInt32(cmbServicios.SelectedValue);
                DateTime fecha = dpFecha.SelectedDate.Value;
                string hora = cmbHora.SelectedItem.ToString();
                DateTime fechaHora = DateTime.Parse($"{fecha:yyyy-MM-dd} {hora}:00");
                int duracion = Convert.ToInt32(((DataRowView)cmbServicios.SelectedItem)["DuracionMinutos"]);
                if (fechaHora.AddMinutes(duracion).Hour > 20)
                {
                    MessageBox.Show("El servicio termina después de las 8:00 PM");
                    return;
                }

                citasAdapter.Insert(idCliente,idBarbero,idServicio,fechaHora,"Pendiente",DateTime.Now,txtNota.Text.Trim());

                MessageBox.Show("Cita agendada exitosamente");
                CargarMisCitas();
                // Opcional: limpiar campos
                cmbClientes.SelectedIndex = -1;
                cmbServicios.SelectedIndex = -1;
                txtNota.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgMisCitas_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgMisCitas.SelectedItem is DataRowView row)
            {
                int idCita = Convert.ToInt32(row["IdCita"]);
                VentanaEditarCita ventana = new VentanaEditarCita(idCita);
                ventana.Owner = this;
                ventana.ShowDialog();
                CargarMisCitas();
            }
        }

        private void btnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            CargarMisCitas();
        }

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }

        private void btnCambiarPass_Click(object sender, RoutedEventArgs e)
        {
            string nueva = Microsoft.VisualBasic.Interaction.InputBox("Nueva contraseña:", "Cambiar contraseña", "");
            if (!string.IsNullOrEmpty(nueva) && nueva.Length >= 6)
            {
                var usuario = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == idBarbero);
                if (usuario != null)
                {
                    usuario.Contrasena = nueva;
                    usuariosAdapter.Update(usuario);
                    MessageBox.Show("Contraseña actualizada");
                }
            }
            else if (!string.IsNullOrEmpty(nueva)) MessageBox.Show("Mínimo 6 caracteres");
        }
    }
}