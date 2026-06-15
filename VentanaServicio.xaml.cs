using System;
using System.Linq;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class VentanaServicio : Window
    {
        private BarberiaDataSetTableAdapters.ServiciosTableAdapter serviciosAdapter = new BarberiaDataSetTableAdapters.ServiciosTableAdapter();
        private BarberiaDataSet ds = new BarberiaDataSet();
        private int? idServicioEditando = null;

        public VentanaServicio()
        {
            InitializeComponent();
            lblTitulo.Text = "NUEVO SERVICIO";
        }

        public VentanaServicio(int id)
        {
            InitializeComponent();
            lblTitulo.Text = "EDITAR SERVICIO";
            idServicioEditando = id;
            CargarDatos();
        }

        private void CargarDatos()
        {
            serviciosAdapter.Fill(ds.Servicios);
            var servicio = ds.Servicios.FindByIdServicio(idServicioEditando.Value);
            if (servicio != null)
            {
                txtNombre.Text = servicio.NombreServicio;
                txtPrecio.Text = servicio.Precio.ToString();
                txtDuracion.Text = servicio.DuracionMinutos.ToString();
                txtDescripcion.Text = servicio.Descripcion;
                chkActivo.IsChecked = servicio.Activo;
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Nombre obligatorio");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Precio inválido");
                return;
            }

            if (!int.TryParse(txtDuracion.Text, out int duracion))
            {
                MessageBox.Show("Duración inválida");
                return;
            }

            if (idServicioEditando == null)
            {
                serviciosAdapter.Insert(
                    txtNombre.Text.Trim(),
                    precio,
                    duracion,
                    txtDescripcion.Text.Trim(),
                    chkActivo.IsChecked ?? true
                );
            }
            else
            {
                var ds = new BarberiaDataSet();
                serviciosAdapter.Fill(ds.Servicios);

                var servicio = ds.Servicios.FirstOrDefault(s => s.IdServicio == idServicioEditando);

                if (servicio == null)
                {
                    MessageBox.Show("Servicio no encontrado");
                    return;
                }

                servicio.NombreServicio = txtNombre.Text.Trim();
                servicio.Precio = precio;
                servicio.DuracionMinutos = duracion;
                servicio.Descripcion = txtDescripcion.Text.Trim();
                servicio.Activo = chkActivo.IsChecked ?? true;

                serviciosAdapter.Update(servicio);
            }

            DialogResult = true;
            Close();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}