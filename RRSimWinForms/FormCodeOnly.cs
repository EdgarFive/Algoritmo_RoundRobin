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
    public partial class FormCodeOnly : Form
    {
        // ====== Campos ======
        private Modelo.RoudRobinController controlador;

        private Label label1;
        private Label label_RAFAGA;
        private Label label_TIEMPO;
        private TextBox textBox_PROCESO;
        private TextBox textBox_RAFAGA;
        private TextBox textBox_TIEMPO;
        private Button bt_agregar;
        private Button button_iniciar;
        private Button button_LIMPIAR;
        private DataGridView dataGridView_PROCESOS;
        private Label label_TIEMPO_PROM_RET;
        private Label label_TIEMPO_PRO_ESP;
        private Label label_POR_RET;
        private Label label_POR_ESP;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private Label label_QUANTUM;
        private ComboBox comboBox_QUANTUM;
        private DataGridView dataGridView1_RESPUESTAS;

        // Paleta
        private readonly Color bgDark = Color.FromArgb(22, 27, 34);        // Fondo principal más suave
        private readonly Color bgPanel = Color.FromArgb(33, 38, 45);       // Fondo de paneles más suave
        private readonly Color green = Color.FromArgb(46, 160, 67);        // Verde GitHub-style
        private readonly Color greenDark = Color.FromArgb(35, 134, 54);    // Verde oscuro para hover
        private readonly Color textLight = Color.FromArgb(230, 237, 243);  // Texto principal más suave
        private readonly Color textMuted = Color.FromArgb(139, 148, 158);  // Texto secundario más suave



        public FormCodeOnly()
        {
            InitializeComponent();

            // Config general del form
            Text = "Algoritmo Round Robin";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1003, 555);
            BackColor = bgDark;
            ForeColor = textLight;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);


            // Construir UI, estilos y eventos
            BuildUi();
            WireEvents();

            // Config inicial (igual que en tu Form1)
            ConfigurarComboBoxQuantum();
            controlador = new Modelo.RoudRobinController((int)comboBox_QUANTUM.SelectedItem);
            ConfigurarDataGridView();
            ConfigurarDataGridViewResultados();
        }

        // ======================= UI =======================
        private void BuildUi()
        {
            // Labels
            label1 = MakeLabel("NOMBRE", new Point(26, 59), green);
            label_RAFAGA = MakeLabel("RAFAGA", new Point(177, 59), green);
            label_TIEMPO = MakeLabel("TIEM LLEGADA", new Point(328, 59), green);

            //label_TIEMPO_PROM_RET = MakeLabel2("Tiempo Medio de Retorno:", new Point(25, 379), textMuted,new Size(50,500));
            label_TIEMPO_PROM_RET = MakeLabel("Tiempo Medio de Retorno:", new Point(25, 379), textMuted);
            label_TIEMPO_PRO_ESP = MakeLabel("Tiempo Medio de Espera:", new Point(25, 420), textMuted);
            label_POR_RET = MakeLabel("%", new Point(385, 379), green);
            label_POR_ESP = MakeLabel("%", new Point(385, 415), green);

            label_QUANTUM = MakeLabel("QUANTUM", new Point(479, 58), green);

            // TextBoxes
            textBox_PROCESO = MakeTextBox(new Point(26, 82), new Size(125, 27));
            textBox_RAFAGA = MakeTextBox(new Point(177, 82), new Size(125, 27));
            textBox_TIEMPO = MakeTextBox(new Point(328, 82), new Size(125, 27));

            // Botones
            bt_agregar = MakeButton("Agregar", new Point(26, 117), primary: false);
            button_iniciar = MakeButton("Iniciar", new Point(572, 117), primary: true);
            button_LIMPIAR = MakeButton("Limpiar", new Point(883, 117), primary: false);

            // ComboBox Quantum
            comboBox_QUANTUM = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(479, 81),
                Name = "comboBox_QUANTUM",
                Size = new Size(60, 28),
                BackColor = bgPanel,
                ForeColor = textLight,
                FlatStyle = FlatStyle.Flat
            };

            // DataGridView PROCESOS
            dataGridView_PROCESOS = MakeGrid();
            dataGridView_PROCESOS.Location = new Point(26, 160);
            dataGridView_PROCESOS.Size = new Size(520, 188);

            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn { HeaderText = "Nombre", Name = "dataGridViewTextBoxColumn1" };
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn { HeaderText = "Ráfaga", Name = "dataGridViewTextBoxColumn2" };
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn { HeaderText = "Tiempo de llegada", Name = "dataGridViewTextBoxColumn3" };
            dataGridView_PROCESOS.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });

            // DataGridView RESULTADOS
            dataGridView1_RESPUESTAS = MakeGrid();
            dataGridView1_RESPUESTAS.Location = new Point(572, 160);
            dataGridView1_RESPUESTAS.Size = new Size(405, 188);

            // Agregar controles
            Controls.AddRange(new Control[]
            {
                dataGridView1_RESPUESTAS,
                comboBox_QUANTUM,
                label_QUANTUM,
                label_POR_ESP,
                label_POR_RET,
                label_TIEMPO_PRO_ESP,
                label_TIEMPO_PROM_RET,
                dataGridView_PROCESOS,
                button_LIMPIAR,
                button_iniciar,
                bt_agregar,
                textBox_TIEMPO,
                textBox_RAFAGA,
                textBox_PROCESO,
                label_TIEMPO,
                label_RAFAGA,
                label1
            });
        }

        //HACEMOS LOS LABELS
        private Label MakeLabel(string text, Point location, Color color)
        {
            return new Label
            {
                AutoSize = true,
                Location = location,
                Text = text,
                ForeColor = color
            };
        }

        private Label MakeLabel2(string text, Point location, Color color, Size size)
        {
            return new Label
            {
                Size = size,
                Location = location,
                Text = text,
                ForeColor = color
            };
        }

        //HACEMOS LOS TEXTBOX
        private TextBox MakeTextBox(Point location, Size size)
        {
            return new TextBox
            {
                Location = location,
                Size = size,
                BackColor = bgPanel,
                ForeColor = textLight,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        //HACEMOS LOS BOTONES
        private Button MakeButton(string text, Point location, bool primary)
        {
            var btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(94, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = primary ? green : Color.FromArgb(24, 24, 24),
                ForeColor = primary ? Color.Black : textLight
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = primary ? green : greenDark;
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = primary ? greenDark : Color.FromArgb(35, 35, 35);
            btn.MouseLeave += (s, e) => btn.BackColor = primary ? green : Color.FromArgb(24, 24, 24);
            return btn;
        }

        //HACEMOS EL GRID
        private DataGridView MakeGrid()
        {
            var grid = new DataGridView
            {
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                BackgroundColor = bgPanel,
                BorderStyle = BorderStyle.None,
                GridColor = greenDark,
                EnableHeadersVisualStyles = false,
                RowHeadersWidth = 51
            };

            var header = new DataGridViewCellStyle
            {
                BackColor = greenDark,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };
            grid.ColumnHeadersDefaultCellStyle = header;

            var body = new DataGridViewCellStyle
            {
                BackColor = bgPanel,
                ForeColor = textLight,
                SelectionBackColor = Color.FromArgb(0, 120, 60),
                SelectionForeColor = Color.White
            };
            grid.DefaultCellStyle = body;

            return grid;
        }

        //EVENTO
        private void WireEvents()
        {
            label1.Click += label1_Click;

            textBox_PROCESO.TextChanged += textBox_PROCESO_TextChanged;
            textBox_RAFAGA.TextChanged += textBox_RAFAGA_TextChanged;
            textBox_TIEMPO.TextChanged += textBox_TIEMPO_TextChanged;

            bt_agregar.Click += bt_agregar_Click;
            button_iniciar.Click += button_iniciar_Click;
            button_LIMPIAR.Click += button_LIMPIAR_Click;

            comboBox_QUANTUM.SelectedIndexChanged += comboBox_QUANTUM_SelectedIndexChanged;

            dataGridView_PROCESOS.CellContentClick += dataGridView_PROCESOS_CellContentClick;
            dataGridView1_RESPUESTAS.CellContentClick += dataGridView1_RESPUESTAS_CellContentClick;
        }

        // ======================= Config inicial (igual que tu Form1) =======================
        private void ConfigurarDataGridView()
        {
            dataGridView_PROCESOS.AutoGenerateColumns = false;
            dataGridView_PROCESOS.Columns.Clear();

            dataGridView_PROCESOS.Columns.Add("Nombre", "Nombre");
            dataGridView_PROCESOS.Columns.Add("Rafaga", "Rafaga");
            dataGridView_PROCESOS.Columns.Add("TiempoLlegada", "Tiempo Llegada");
        }

        private void ConfigurarDataGridViewResultados()
        {
            dataGridView1_RESPUESTAS.AutoGenerateColumns = false;
            dataGridView1_RESPUESTAS.Columns.Clear();

            dataGridView1_RESPUESTAS.Columns.Add("Proceso", "Proceso");
            dataGridView1_RESPUESTAS.Columns.Add("Espera", "Espera");
            dataGridView1_RESPUESTAS.Columns.Add("Fin", "Retorno");
        }

        private void ConfigurarComboBoxQuantum()
        {
            comboBox_QUANTUM.Items.AddRange(new object[] { 2, 3, 4, 5, 6, 7, 8, 9, 10 });
            comboBox_QUANTUM.SelectedItem = 3; // por defecto
        }

        // ======================= Handlers (tu lógica pegada) =======================
        private void label1_Click(object sender, EventArgs e) { /* sin función */ }

        private void textBox_PROCESO_TextChanged(object sender, EventArgs e) { }
        private void textBox_RAFAGA_TextChanged(object sender, EventArgs e) { }
        private void textBox_TIEMPO_TextChanged(object sender, EventArgs e) { }

        private void comboBox_QUANTUM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_QUANTUM.SelectedItem != null)
            {
                int quantum = (int)comboBox_QUANTUM.SelectedItem;

                // reinicializa el controlador
                controlador = new Modelo.RoudRobinController(quantum);

                // Limpia UI
                dataGridView_PROCESOS.Rows.Clear();
                dataGridView1_RESPUESTAS.Rows.Clear();
                label_POR_RET.Text = "%";
                label_POR_ESP.Text = "%";
            }
        }

        private void bt_agregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = textBox_PROCESO.Text.Trim();
                if (string.IsNullOrWhiteSpace(nombre))
                    throw new Exception("El nombre del proceso no puede estar vacío.");

                int rafaga = int.Parse(textBox_RAFAGA.Text);
                if (rafaga <= 0) throw new Exception("La ráfaga debe ser > 0.");

                int tiempoLlegada = int.Parse(textBox_TIEMPO.Text);
                if (tiempoLlegada < 0) throw new Exception("El tiempo de llegada debe ser ≥ 0.");

                // Agrega al controlador (SOLO datos, SIN simular)
                controlador.AgregarProceso(nombre, rafaga, tiempoLlegada);

                // Refresca la tabla de ENTRADA (NO simular aquí)
                AgregarFilaDataGrid(nombre, rafaga, tiempoLlegada);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Por favor, ingrese valores válidos: " + ex.Message);
            }
        }

        private void button_iniciar_Click(object sender, EventArgs e)
        {
            var resultados = controlador.EjecutarRoundRobin();
            var promedios = controlador.CalcularPromedios();

            label_POR_RET.Text = promedios.promedioRetorno.ToString("F2");
            label_POR_ESP.Text = promedios.promedioEspera.ToString("F2");

            // Ordenar por primer instante de ejecución (Fin)
            var ordenados = resultados
                .OrderBy(p => p.Fin)          // o .OrderBy(p => p.TiempoRetorno) (son iguales en tu controlador)
                .ThenBy(p => p.Nombre)        // desempate estable opcional
                .ToList();

            // Llenar el grid de resultados con la MISMA lista 'resultados'
            LlenarGridResultados(ordenados);
        }

        private void button_LIMPIAR_Click(object sender, EventArgs e)
        {
            int quantum = (int)comboBox_QUANTUM.SelectedItem; // conserva quantum
            controlador = new Modelo.RoudRobinController(quantum);

            dataGridView_PROCESOS.Rows.Clear();
            dataGridView1_RESPUESTAS.Rows.Clear();
            LimpiarCampos();
            label_POR_RET.Text = "%";
            label_POR_ESP.Text = "%";
        }

        private void dataGridView_PROCESOS_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_RESPUESTAS_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // ======================= Auxiliares =======================
        private void AgregarFilaDataGrid(string nombre, int rafaga, int llegada)
        {
            dataGridView_PROCESOS.Rows.Add(nombre, rafaga, llegada);
        }

        private void LlenarGridResultados(List<Modelo.RobinModel> resultados)
        {
            dataGridView1_RESPUESTAS.Rows.Clear();

            foreach (var p in resultados)
            {
                dataGridView1_RESPUESTAS.Rows.Add(
                    p.Nombre,        // Proceso
                    p.TiempoEspera,  // Espera
                    p.Fin            // Retorno (Fin)
                );
            }
        }

        private void LimpiarCampos()
        {
            textBox_PROCESO.Clear();
            textBox_RAFAGA.Clear();
            textBox_TIEMPO.Clear();
            textBox_PROCESO.Focus();
        }

        private void FormCodeOnly_Load(object sender, EventArgs e)
        {

        }
    }
}
