namespace RRSimWinForms
{
    public partial class Form1 : Form
    {

        private Modelo.RoudRobinController controlador;


        //CONFIGURACIONES DE INICIALES ===========================
        public Form1()
        {
            InitializeComponent();
            ConfigurarComboBoxQuantum();
            controlador = new Modelo.RoudRobinController((int)comboBox_QUANTUM.SelectedItem);
            ConfigurarDataGridView();
            ConfigurarDataGridViewResultados();
        }

        private void ConfigurarDataGridView()
        {
            dataGridView_PROCESOS.AutoGenerateColumns = false;
            dataGridView_PROCESOS.Columns.Clear();

            dataGridView_PROCESOS.Columns.Add("Nombre", "Nombre");
            dataGridView_PROCESOS.Columns.Add("Rafaga", "Rafaga");
            dataGridView_PROCESOS.Columns.Add("TiempoLlegada", "Tiempo Llegada");
        }

         // <<< NUEVO: configuración del grid de resultados >>>
        private void ConfigurarDataGridViewResultados()
        {
            dataGridView1_RESPUESTAS.AutoGenerateColumns = false;
            dataGridView1_RESPUESTAS.Columns.Clear();

            dataGridView1_RESPUESTAS.Columns.Add("Proceso", "Proceso");
            dataGridView1_RESPUESTAS.Columns.Add("Espera", "Espera");
            dataGridView1_RESPUESTAS.Columns.Add("Fin", "Retorno (Fin)"); // así lo piden en tu curso
        }

        private void ConfigurarComboBoxQuantum()
        {
            comboBox_QUANTUM.Items.AddRange(new object[] { 2, 3, 4, 5, 6, 7, 8, 9, 10 });
            comboBox_QUANTUM.SelectedItem = 3; // Valor por defecto
        }


        // ES EL LABEL NO TIENE FUNCION ===============================
        private void label1_Click(object sender, EventArgs e) // ESTE NO TIENE FUNCON
        {

        }
        // ============================================================


        // TEXTBOX DE ENTRADA DE DATOS ================================
        private void textBox_PROCESO_TextChanged(object sender, EventArgs e) { }
        private void textBox_RAFAGA_TextChanged(object sender, EventArgs e) { }
        private void textBox_TIEMPO_TextChanged(object sender, EventArgs e) { }

        private void comboBox_QUANTUM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_QUANTUM.SelectedItem != null)
            {
                int quantum = (int)comboBox_QUANTUM.SelectedItem;

                // REINICIALIZA EL CONTROLADOR para no arrastrar procesos anteriores
                controlador = new Modelo.RoudRobinController(quantum);

                // Limpia UI
                dataGridView_PROCESOS.Rows.Clear();
                dataGridView1_RESPUESTAS.Rows.Clear();
                label_POR_RET.Text = "%";
                label_POR_ESP.Text = "%";
            }

        }
        // ============================================================


        //BOTONES =====================================================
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

                // Refresca la tabla de ENTRADA (NO ejecutar la simulación aquí)
                AgregarFilaDataGrid(nombre, rafaga, tiempoLlegada);

                //ActualizarDataGridView();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Por favor, ingrese valores validos: " + ex.Message);
            }
        }

        private void button_iniciar_Click(object sender, EventArgs e)
        {
            var resultados = controlador.EjecutarRoundRobin();
            var promedios = controlador.CalcularPromedios();

            label_POR_RET.Text = promedios.promedioRetorno.ToString("F2");
            label_POR_ESP.Text = promedios.promedioEspera.ToString("F2");

             // Llenar el grid de resultados con la MISMA lista 'resultados' (no re-simular)
            LlenarGridResultados(resultados);

        }

        private void button_LIMPIAR_Click(object sender, EventArgs e)
        {
            // 1) REINICIAR el controlador para borrar la lista interna de procesos
            int quantum = (int)comboBox_QUANTUM.SelectedItem; // conserva el quantum elegido
            controlador = new Modelo.RoudRobinController(quantum);

            // 2) LIMPIAR la tabla y los campos de entrada
            dataGridView_PROCESOS.Rows.Clear();
            dataGridView1_RESPUESTAS.Rows.Clear();
            LimpiarCampos();
            label_POR_RET.Text = "%";
            label_POR_ESP.Text = "%";

        }


        // ============================================================


        // TABLA ======================================================
        private void dataGridView_PROCESOS_CellContentClick(object sender, DataGridViewCellEventArgs e){}

        private void dataGridView1_RESPUESTAS_CellContentClick(object sender, DataGridViewCellEventArgs e){}
        // ============================================================

        // METODOS AUXILIARES =========================================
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
                    p.Nombre,          // Proceso
                    p.TiempoEspera,    // Espera (ya calculada en el controller)
                    p.Fin              // Retorno (Fin absoluto)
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

       
    }
}
