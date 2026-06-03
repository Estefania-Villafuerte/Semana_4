using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoEventos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Suscripción a eventos usando el operador += y expresiones lambda.
            // += añade un manejador al evento; las lambdas ofrecen una forma concisa
            // de definir el método inline: (sender, e) => { ... }

            // Click en label cambia su texto
            this.labelStatus.Click += (s, e) =>
            {
                labelStatus.Text = "Estado: clicado a las " + DateTime.Now.ToLongTimeString();
            };

            // Validar que textBoxDigits sólo acepte dígitos en KeyPress
            this.textBoxDigits.KeyPress += (s, e) =>
            {
                // Permitir control chars (p. ej. backspace)
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true; // cancela el carácter
                }
            };

            // Panel acepta arrastrar y soltar imágenes
            this.panelDrop.DragEnter += (s, e) =>
            {
                if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (files.Length > 0 && IsImageFile(files[0]))
                        e.Effect = DragDropEffects.Copy;
                    else
                        e.Effect = DragDropEffects.None;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            };

            this.panelDrop.DragDrop += (s, e) =>
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0 && IsImageFile(files[0]))
                {
                    try
                    {
                        var img = Image.FromFile(files[0]);
                        // Mostrar la imagen dentro del panel usando un PictureBox
                        var pb = new PictureBox
                        {
                            Image = img,
                            SizeMode = PictureBoxSizeMode.Zoom,
                            Dock = DockStyle.Fill
                        };
                        panelDrop.Controls.Clear();
                        panelDrop.Controls.Add(pb);
                        labelStatus.Text = "Imagen cargada: " + System.IO.Path.GetFileName(files[0]);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo cargar la imagen: " + ex.Message);
                    }
                }
            };

            // Botón inicia/para el timer
            this.buttonStartTimer.Click += (s, e) =>
            {
                if (timer1.Enabled)
                {
                    timer1.Stop();
                    buttonStartTimer.Text = "Iniciar Timer";
                    labelStatus.Text = "Timer parado";
                }
                else
                {
                    timer1.Start();
                    buttonStartTimer.Text = "Parar Timer";
                    labelStatus.Text = "Timer iniciado";
                }
            };

            // Tick del timer: actualizar label con la hora
            this.timer1.Tick += (s, e) =>
            {
                labelStatus.Text = "Tick: " + DateTime.Now.ToLongTimeString();
            };

            // Pruebas: invocar algunos eventos programáticamente
            // Simular click en label: no existe PerformClick en Label, actualizar texto directamente
            this.labelStatus.Text = "Estado: simulado (constructor) " + DateTime.Now.ToLongTimeString();
        }

        private bool IsImageFile(string path)
        {
            string ext = System.IO.Path.GetExtension(path).ToLowerInvariant();
            return ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp" || ext == ".gif";
        }

        private void labelStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
