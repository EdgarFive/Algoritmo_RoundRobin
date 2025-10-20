namespace RRSimWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label_RAFAGA = new Label();
            label_TIEMPO = new Label();
            textBox_PROCESO = new TextBox();
            textBox_RAFAGA = new TextBox();
            textBox_TIEMPO = new TextBox();
            bt_agregar = new Button();
            button_iniciar = new Button();
            button_LIMPIAR = new Button();
            dataGridView_PROCESOS = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            label_TIEMPO_PROM_RET = new Label();
            label_TIEMPO_PRO_ESP = new Label();
            label_POR_RET = new Label();
            label_POR_ESP = new Label();
            label_QUANTUM = new Label();
            comboBox_QUANTUM = new ComboBox();
            dataGridView1_RESPUESTAS = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView_PROCESOS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1_RESPUESTAS).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 59);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 0;
            label1.Text = "NOMBRE";
            label1.Click += label1_Click;
            // 
            // label_RAFAGA
            // 
            label_RAFAGA.AutoSize = true;
            label_RAFAGA.Location = new Point(207, 59);
            label_RAFAGA.Name = "label_RAFAGA";
            label_RAFAGA.Size = new Size(64, 20);
            label_RAFAGA.TabIndex = 1;
            label_RAFAGA.Text = "RAFAGA";
            // 
            // label_TIEMPO
            // 
            label_TIEMPO.AutoSize = true;
            label_TIEMPO.Location = new Point(360, 59);
            label_TIEMPO.Name = "label_TIEMPO";
            label_TIEMPO.Size = new Size(151, 20);
            label_TIEMPO.TabIndex = 2;
            label_TIEMPO.Text = "TIEMPO DE LLEGADA";
            // 
            // textBox_PROCESO
            // 
            textBox_PROCESO.Location = new Point(26, 82);
            textBox_PROCESO.Name = "textBox_PROCESO";
            textBox_PROCESO.Size = new Size(153, 27);
            textBox_PROCESO.TabIndex = 3;
            textBox_PROCESO.TextChanged += textBox_PROCESO_TextChanged;
            // 
            // textBox_RAFAGA
            // 
            textBox_RAFAGA.Location = new Point(207, 82);
            textBox_RAFAGA.Name = "textBox_RAFAGA";
            textBox_RAFAGA.Size = new Size(125, 27);
            textBox_RAFAGA.TabIndex = 4;
            textBox_RAFAGA.TextChanged += textBox_RAFAGA_TextChanged;
            // 
            // textBox_TIEMPO
            // 
            textBox_TIEMPO.Location = new Point(360, 82);
            textBox_TIEMPO.Name = "textBox_TIEMPO";
            textBox_TIEMPO.Size = new Size(151, 27);
            textBox_TIEMPO.TabIndex = 5;
            textBox_TIEMPO.TextChanged += textBox_TIEMPO_TextChanged;
            // 
            // bt_agregar
            // 
            bt_agregar.Location = new Point(26, 115);
            bt_agregar.Name = "bt_agregar";
            bt_agregar.Size = new Size(94, 29);
            bt_agregar.TabIndex = 6;
            bt_agregar.Text = "Agregar";
            bt_agregar.UseVisualStyleBackColor = true;
            bt_agregar.Click += bt_agregar_Click;
            // 
            // button_iniciar
            // 
            button_iniciar.Location = new Point(571, 115);
            button_iniciar.Name = "button_iniciar";
            button_iniciar.Size = new Size(94, 29);
            button_iniciar.TabIndex = 7;
            button_iniciar.Text = "Iniciar";
            button_iniciar.UseVisualStyleBackColor = true;
            button_iniciar.Click += button_iniciar_Click;
            // 
            // button_LIMPIAR
            // 
            button_LIMPIAR.Location = new Point(685, 115);
            button_LIMPIAR.Name = "button_LIMPIAR";
            button_LIMPIAR.Size = new Size(94, 29);
            button_LIMPIAR.TabIndex = 8;
            button_LIMPIAR.Text = "Limpiar";
            button_LIMPIAR.UseVisualStyleBackColor = true;
            button_LIMPIAR.Click += button_LIMPIAR_Click;
            // 
            // dataGridView_PROCESOS
            // 
            dataGridView_PROCESOS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_PROCESOS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_PROCESOS.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            dataGridView_PROCESOS.Location = new Point(27, 160);
            dataGridView_PROCESOS.Name = "dataGridView_PROCESOS";
            dataGridView_PROCESOS.RowHeadersWidth = 51;
            dataGridView_PROCESOS.Size = new Size(638, 188);
            dataGridView_PROCESOS.TabIndex = 9;
            dataGridView_PROCESOS.CellContentClick += dataGridView_PROCESOS_CellContentClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Nombre";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Ráfaga";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Tiempo de llegada";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // label_TIEMPO_PROM_RET
            // 
            label_TIEMPO_PROM_RET.AutoSize = true;
            label_TIEMPO_PROM_RET.Location = new Point(25, 379);
            label_TIEMPO_PROM_RET.Name = "label_TIEMPO_PROM_RET";
            label_TIEMPO_PROM_RET.Size = new Size(210, 20);
            label_TIEMPO_PROM_RET.TabIndex = 10;
            label_TIEMPO_PROM_RET.Text = "Tiempo Promedio de Retorno:";
            // 
            // label_TIEMPO_PRO_ESP
            // 
            label_TIEMPO_PRO_ESP.AutoSize = true;
            label_TIEMPO_PRO_ESP.Location = new Point(25, 420);
            label_TIEMPO_PRO_ESP.Name = "label_TIEMPO_PRO_ESP";
            label_TIEMPO_PRO_ESP.Size = new Size(201, 20);
            label_TIEMPO_PRO_ESP.TabIndex = 11;
            label_TIEMPO_PRO_ESP.Text = "Tiempo Promedio de Espera:";
            // 
            // label_POR_RET
            // 
            label_POR_RET.AutoSize = true;
            label_POR_RET.Location = new Point(385, 379);
            label_POR_RET.Name = "label_POR_RET";
            label_POR_RET.Size = new Size(21, 20);
            label_POR_RET.TabIndex = 12;
            label_POR_RET.Text = "%";
            // 
            // label_POR_ESP
            // 
            label_POR_ESP.AutoSize = true;
            label_POR_ESP.Location = new Point(385, 415);
            label_POR_ESP.Name = "label_POR_ESP";
            label_POR_ESP.Size = new Size(21, 20);
            label_POR_ESP.TabIndex = 13;
            label_POR_ESP.Text = "%";
            // 
            // label_QUANTUM
            // 
            label_QUANTUM.AutoSize = true;
            label_QUANTUM.Location = new Point(551, 58);
            label_QUANTUM.Name = "label_QUANTUM";
            label_QUANTUM.Size = new Size(82, 20);
            label_QUANTUM.TabIndex = 14;
            label_QUANTUM.Text = "QUANTUM";
            // 
            // comboBox_QUANTUM
            // 
            comboBox_QUANTUM.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_QUANTUM.FormattingEnabled = true;
            comboBox_QUANTUM.Location = new Point(551, 81);
            comboBox_QUANTUM.Name = "comboBox_QUANTUM";
            comboBox_QUANTUM.Size = new Size(60, 28);
            comboBox_QUANTUM.TabIndex = 15;
            comboBox_QUANTUM.SelectedIndexChanged += comboBox_QUANTUM_SelectedIndexChanged;
            // 
            // dataGridView1_RESPUESTAS
            // 
            dataGridView1_RESPUESTAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1_RESPUESTAS.Location = new Point(685, 160);
            dataGridView1_RESPUESTAS.Name = "dataGridView1_RESPUESTAS";
            dataGridView1_RESPUESTAS.RowHeadersWidth = 51;
            dataGridView1_RESPUESTAS.Size = new Size(405, 188);
            dataGridView1_RESPUESTAS.TabIndex = 16;
            dataGridView1_RESPUESTAS.CellContentClick += dataGridView1_RESPUESTAS_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 555);
            Controls.Add(dataGridView1_RESPUESTAS);
            Controls.Add(comboBox_QUANTUM);
            Controls.Add(label_QUANTUM);
            Controls.Add(label_POR_ESP);
            Controls.Add(label_POR_RET);
            Controls.Add(label_TIEMPO_PRO_ESP);
            Controls.Add(label_TIEMPO_PROM_RET);
            Controls.Add(dataGridView_PROCESOS);
            Controls.Add(button_LIMPIAR);
            Controls.Add(button_iniciar);
            Controls.Add(bt_agregar);
            Controls.Add(textBox_TIEMPO);
            Controls.Add(textBox_RAFAGA);
            Controls.Add(textBox_PROCESO);
            Controls.Add(label_TIEMPO);
            Controls.Add(label_RAFAGA);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView_PROCESOS).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1_RESPUESTAS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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
    }
}
