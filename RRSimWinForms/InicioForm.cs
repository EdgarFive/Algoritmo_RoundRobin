using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RRSimWinForms
{
    public partial class InicioForm : Form
    {
        public InicioForm()
        {
            InitializeComponent();

            // ======= PALETA DE COLORES =======
            Color bgDark = Color.FromArgb(22, 27, 34);         // fondo principal más suave
            Color green = Color.FromArgb(46, 160, 67);         // verde GitHub-style
            Color greenHover = Color.FromArgb(35, 134, 54);    // verde hover más suave
            Color textLight = Color.FromArgb(230, 237, 243);   // texto principal más suave

            // ======= CONFIGURACIÓN GENERAL =======
            this.Text = "Bienvenida";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = bgDark;
            this.ClientSize = new Size(1003, 555);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ======= LABEL DE TÍTULO =======
            Label lblTitulo = new Label();
            lblTitulo.Text = "ALGORITMO ROUND ROBIN";
            lblTitulo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitulo.ForeColor = green;
            lblTitulo.AutoSize = false;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Height = 150;
            this.Controls.Add(lblTitulo);

            // ======= SEPARADOR VISUAL =======
            Panel linea = new Panel();
            linea.Height = 2;
            linea.Dock = DockStyle.Top;
            linea.BackColor = green;
            this.Controls.Add(linea);

            // ======= LABELS DE GRUPO =======
            Label lblGrupo = new Label();
            lblGrupo.Text = "GRUPO SO";
            lblGrupo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblGrupo.ForeColor = green;
            lblGrupo.AutoSize = true;
            lblGrupo.Location = new Point((this.ClientSize.Width - lblGrupo.PreferredWidth) / 2, 150);
            this.Controls.Add(lblGrupo);

            // Array con los nombres y carnés
            string[] integrantes = new string[]
            {
                "Jesus Andres Perez Ramirez",
                "Manuel Alexander Monzón Palma",
                "Víctor Daniel Sosa López",
                "Keylie Vanessa Sánchez Pérez",
                "Oliver Isaac Godoy Salguero",
                "Edgar Guillermo Chinchilla Chinchilla"
            };

            int startY = 220;
            foreach (string integrante in integrantes)
            {
                Label lblIntegrante = new Label();
                lblIntegrante.Text = integrante;
                lblIntegrante.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                lblIntegrante.ForeColor = textLight;
                lblIntegrante.AutoSize = true;
                this.Controls.Add(lblIntegrante);

                // Fuerza a medir el texto antes de posicionar
                lblIntegrante.Update();

                // Centrar horizontalmente en el formulario
                int x = (this.ClientSize.Width - lblIntegrante.Width) / 2;
                lblIntegrante.Location = new Point(x, startY);

                startY += 30;
            }

            // ======= BOTÓN INICIAR (movido al final) =======
            Button btnIniciar = new Button();
            btnIniciar.Text = "INICIAR";
            btnIniciar.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnIniciar.ForeColor = textLight;
            btnIniciar.BackColor = Color.FromArgb(24, 24, 24);
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.FlatAppearance.BorderColor = green;
            btnIniciar.FlatAppearance.BorderSize = 2;
            btnIniciar.Width = 160;
            btnIniciar.Height = 50;
            btnIniciar.Location = new Point((this.ClientSize.Width - btnIniciar.Width) / 2, startY + 26);
            btnIniciar.Cursor = Cursors.Hand;

            // Evento de clic
            btnIniciar.Click += button_INICIOPROGRAM_Click;

            // Efecto hover
            btnIniciar.MouseEnter += (s, e) => { btnIniciar.BackColor = greenHover; };
            btnIniciar.MouseLeave += (s, e) => { btnIniciar.BackColor = Color.FromArgb(24, 24, 24); };

            this.Controls.Add(btnIniciar);

            // ======= TEXTO INFERIOR =======
            Label lblFooter = new Label();
            lblFooter.Text = "Simulador RR - Universidad Mariano Gálvez";
            lblFooter.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblFooter.ForeColor = Color.Gray;
            lblFooter.AutoSize = false;
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            lblFooter.Dock = DockStyle.Bottom;
            lblFooter.Height = 30;
            this.Controls.Add(lblFooter);
        }

        // ======= EVENTO DE INICIO =======
        private void button_INICIOPROGRAM_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormCodeOnly ventanaPrincipal = new FormCodeOnly();
            ventanaPrincipal.ShowDialog();
            this.Close();
        }



        private void InicioForm_Load(object sender, EventArgs e)
        {

        }
    }
}
