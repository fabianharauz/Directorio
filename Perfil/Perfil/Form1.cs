using System;
using System.Data.SqlClient; // Usar cuando tengas la BD
using System.Drawing;
using System.Windows.Forms;

namespace Perfil
{
    public partial class Form1 : Form
    {
        // ID del servicio a mostrar (puedes pasarlo desde otro formulario)
        private int servicioId;

        // Cadena de conexión (modificar cuando tengas la BD)
        private string connectionString =
            "Data Source=TU_SERVIDOR;Initial Catalog=TU_BASE_DE_DATOS;Integrated Security=True";
        // Ejemplo: "Server=localhost;Database=ServiciosDB;Trusted_Connection=True;";

        public Form1(int id)
        {
            InitializeComponent();
            this.servicioId = id;
            this.Load += Form1_Load; // Evento al cargar el formulario
        }

        /// <summary>
        /// Evento: Se ejecuta al cargar el formulario
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatosServicio();
        }

        /// <summary>
        /// Carga los datos del servicio desde la base de datos y los muestra en los controles
        /// </summary>
        private void CargarDatosServicio()
        {
            try
            {
                // using SqlConnection conn = new SqlConnection(connectionString);
                // conn.Open();

                // TODO: Reemplazar con tu consulta real
                /*
                string query = @"
                    SELECT 
                        NombreServicio, Puntaje, Descripcion, Ubicacion, Precio,
                        PaginaWeb, NombreUsuario, AñosEnServicio, Telefono, RedesSociales,
                        Categoria, ImagenServicio, LogoEmpresa
                    FROM Servicios
                    WHERE Id = @Id";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", servicioId);

                using SqlDataReader reader = cmd.ExecuteReader();
                */

                // --- SIMULACIÓN DE DATOS (hasta que tengas la BD) ---
                SimularDatosDesdeBaseDeDatos();
                // ----------------------------------------------------

                /*
                if (reader.Read())
                {
                    Nombreservicio.Text = reader["NombreServicio"]?.ToString() ?? "Sin nombre";
                    puntaje.Text = reader["Puntaje"]?.ToString() ?? "0";
                    Descripcionservicio.Text = reader["Descripcion"]?.ToString() ?? "Sin descripción";
                    ubicacion.Text = reader["Ubicacion"]?.ToString() ?? "No disponible";
                    precioservicio.Text = "$" + (reader["Precio"]?.ToString() ?? "0");
                    Paginawebservicio.Text = reader["PaginaWeb"]?.ToString() ?? "No tiene sitio web";

                    nombreservidor.Text = reader["NombreUsuario"]?.ToString() ?? "Anónimo";
                    añosservicio.Text = "Años en servicio: " + (reader["AñosEnServicio"]?.ToString() ?? "0");
                    telefonoservidor.Text = reader["Telefono"]?.ToString() ?? "No disponible";
                    redesservicio.Text = reader["RedesSociales"]?.ToString() ?? "Ninguna";
                    categoriaservicio.Text = reader["Categoria"]?.ToString() ?? "General";

                    // Cargar imágenes (si hay datos binarios o rutas)
                    CargarImagen(imgservicio, reader["ImagenServicio"]);
                    CargarImagen(logo, reader["LogoEmpresa"]);
                }
                else
                {
                    MostrarError("No se encontró el servicio con ID: " + servicioId);
                }
                */
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar los datos del servicio: " + ex.Message);
            }
        }

        /// <summary>
        /// Simula datos mientras no tienes la base de datos
        /// </summary>
        private void SimularDatosDesdeBaseDeDatos()
        {
            Nombreservicio.Text = "Jardinería Profesional López";
            puntaje.Text = "4.8";
            Descripcionservicio.Text = "Servicio de mantenimiento de jardines, poda y diseño paisajístico.";
            ubicacion.Text = "CDMX, Coyoacán";
            precioservicio.Text = "30$";
            Paginawebservicio.Text = "www.jardinerialopez.com";

            nombreservidor.Text = "Maria López";
            añosservicio.Text = "Años en servicio: 8";
            telefonoservidor.Text = "+52 55 1234 5678";
            redesservicio.Text = "@jardinlopez (Instagram)";
            categoriaservicio.Text = "Jardinería";

            // Imágenes de ejemplo (usa recursos embebidos o rutas locales)
            try
            {
                imgservicio.Image = Image.FromFile(@"C:\ruta\imgservicio.jpg"); // Cambia por recurso
                logo.Image = Image.FromFile(@"C:\ruta\logo.jpg");
            }
            catch
            {
                // Si no hay imagen, dejar en blanco
                imgservicio.Image = null;
                logo.Image = null;
            }
        }

        /// <summary>
        /// Carga una imagen desde datos binarios o ruta
        /// </summary>
        private void CargarImagen(PictureBox pictureBox, object data)
        {
            try
            {
                if (data == null || data == DBNull.Value) return;

                byte[] imagenBytes = data as byte[];
                if (imagenBytes != null && imagenBytes.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(imagenBytes))
                    {
                        pictureBox.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    string ruta = data.ToString();
                    if (!string.IsNullOrEmpty(ruta) && System.IO.File.Exists(ruta))
                    {
                        pictureBox.Image = Image.FromFile(ruta);
                    }
                }
            }
            catch
            {
                pictureBox.Image = null; // En caso de error
            }
        }

        /// <summary>
        /// Muestra un mensaje de error estilizado
        /// </summary>
        private void MostrarError(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        // --- EVENTOS DE CLIC (puedes usar para navegar, copiar, etc.) ---

        private void Nombreservicio_Click(object sender, EventArgs e) => Clipboard.SetText(Nombreservicio.Text);
        private void puntaje_Click(object sender, EventArgs e) => Clipboard.SetText(puntaje.Text);
        private void Descripcionservicio_Click(object sender, EventArgs e) => Clipboard.SetText(Descripcionservicio.Text);
        private void ubicacion_Click(object sender, EventArgs e) => Clipboard.SetText(ubicacion.Text);
        private void precioservicio_Click(object sender, EventArgs e) => Clipboard.SetText(precioservicio.Text.Split('$')[0].Trim());
        private void Paginawebservicio_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Paginawebservicio.Text) && Paginawebservicio.Text.Contains("http"))
            {
                try { System.Diagnostics.Process.Start(Paginawebservicio.Text); }
                catch { MostrarError("No se pudo abrir el enlace."); }
            }
        }

        private void nombreservidor_Click(object sender, EventArgs e) => Clipboard.SetText(nombreservidor.Text);
        private void añosservicio_Click(object sender, EventArgs e) => Clipboard.SetText(añosservicio.Text);
        private void telefonoservidor_Click(object sender, EventArgs e) => Clipboard.SetText(telefonoservidor.Text);
        private void redesservicio_Click(object sender, EventArgs e) => Clipboard.SetText(redesservicio.Text);
        private void categoriaservicio_Click(object sender, EventArgs e) => Clipboard.SetText(categoriaservicio.Text);

        private void logo_Click(object sender, EventArgs e)
        {
            // Puedes abrir sitio web de la empresa
            MessageBox.Show("Logo de la empresa", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void imgservicio_Click(object sender, EventArgs e)
        {
            // Mostrar imagen ampliada
            if (imgservicio.Image != null)
            {
                Form vista = new Form
                {
                    Text = "Vista previa",
                    Size = new Size(600, 400),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog
                };
                PictureBox pb = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = imgservicio.Image
                };
                vista.Controls.Add(pb);
                vista.ShowDialog();
            }
        }

        // Eventos de panel (opcional)
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
    }
}