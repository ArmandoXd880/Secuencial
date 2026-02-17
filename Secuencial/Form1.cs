using System;
using System.IO;
using System.Windows.Forms;

namespace Secuencial
{
    public partial class Form1 : Form
    {
        string rutaArchivo = "agenda.txt";

        public Form1()
        {
            InitializeComponent();
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvDatos.ColumnCount = 3;
            dgvDatos.Columns[0].Name = "Nombre";
            dgvDatos.Columns[1].Name = "Edad";
            dgvDatos.Columns[2].Name = "Email";
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarDatos()
        {
            dgvDatos.Rows.Clear(); 

            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    if (datos.Length == 3)
                    {
                        dgvDatos.Rows.Add(datos[0], datos[1], datos[2]);
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                MessageBox.Show("Por favor llena los datos.");
                return;
            }

            string nuevaLinea = $"{txtNombre.Text},{txtEdad.Text},{txtEmail.Text}" + Environment.NewLine;

            File.AppendAllText(rutaArchivo, nuevaLinea);

            MessageBox.Show("Guardado correctamente.");

            txtNombre.Clear();
            txtEdad.Clear();
            txtEmail.Clear();
            CargarDatos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (File.Exists(rutaArchivo))
            {
                DialogResult respuesta = MessageBox.Show("¿Seguro que deseas eliminar el archivo completo?", "Confirmar", MessageBoxButtons.YesNo);

                if (respuesta == DialogResult.Yes)
                {
                    File.Delete(rutaArchivo);
                    CargarDatos();
                    MessageBox.Show("Archivo eliminado.");
                }
            }
            else
            {
                MessageBox.Show("El archivo no existe.");
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (!File.Exists(rutaArchivo))
            {
                MessageBox.Show("No hay archivo para copiar. Guarda datos primero.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo de texto|*.txt";
            sfd.Title = "Guardar copia como...";
            sfd.FileName = "copia_agenda.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(rutaArchivo, sfd.FileName, true);
                    MessageBox.Show("Archivo copiado exitosamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al copiar: " + ex.Message);
                }
            }
        }

        private void btnMover_Click(object sender, EventArgs e)
        {
            if (!File.Exists(rutaArchivo))
            {
                MessageBox.Show("No hay archivo para mover.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo de texto|*.txt";
            sfd.Title = "Mover archivo a......";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (File.Exists(sfd.FileName)) File.Delete(sfd.FileName);

                    File.Move(rutaArchivo, sfd.FileName);

                    MessageBox.Show("Archivo movido a: " + sfd.FileName);
                    CargarDatos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al mover: " + ex.Message);
                }
            }
        }
    }
}