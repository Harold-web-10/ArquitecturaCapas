namespace ArquitecturaCapas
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
            conectar = new Button();
            btnCita = new Button();
            actualizar = new Button();
            anular = new Button();
            consulta = new Button();
            dgvCitas = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).BeginInit();
            SuspendLayout();
            // 
            // conectar
            // 
            conectar.Location = new Point(675, 32);
            conectar.Name = "conectar";
            conectar.Size = new Size(75, 23);
            conectar.TabIndex = 0;
            conectar.Text = "conectar";
            conectar.UseVisualStyleBackColor = true;
            conectar.Click += conectar_Click;
            // 
            // btnCita
            // 
            btnCita.Location = new Point(130, 245);
            btnCita.Name = "btnCita";
            btnCita.Size = new Size(75, 23);
            btnCita.TabIndex = 1;
            btnCita.Text = "Crear Cita";
            btnCita.UseVisualStyleBackColor = true;
            btnCita.Click += btnCita_Click;
            // 
            // actualizar
            // 
            actualizar.Location = new Point(228, 245);
            actualizar.Name = "actualizar";
            actualizar.Size = new Size(113, 23);
            actualizar.TabIndex = 2;
            actualizar.Text = "Actualizar Cita";
            actualizar.UseVisualStyleBackColor = true;
            actualizar.Click += actualizar_Click;
            // 
            // anular
            // 
            anular.Location = new Point(373, 245);
            anular.Name = "anular";
            anular.Size = new Size(75, 23);
            anular.TabIndex = 3;
            anular.Text = "Anular Cita";
            anular.UseVisualStyleBackColor = true;
            anular.Click += anular_Click;
            // 
            // consulta
            // 
            consulta.Location = new Point(463, 245);
            consulta.Name = "consulta";
            consulta.Size = new Size(110, 23);
            consulta.TabIndex = 4;
            consulta.Text = "Consultar Cita";
            consulta.UseVisualStyleBackColor = true;
            consulta.Click += consulta_Click;
            // 
            // dgvCitas
            // 
            dgvCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCitas.Location = new Point(57, 287);
            dgvCitas.Name = "dgvCitas";
            dgvCitas.Size = new Size(693, 150);
            dgvCitas.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 9);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 6;
            label1.Text = "cod-cita";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 36);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 7;
            label2.Text = "fecha cita";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 63);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 8;
            label3.Text = "Hora";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 94);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 9;
            label4.Text = "id-paciente";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(5, 123);
            label5.Name = "label5";
            label5.Size = new Size(62, 15);
            label5.TabIndex = 10;
            label5.Text = "id-medico";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(5, 152);
            label6.Name = "label6";
            label6.Size = new Size(33, 15);
            label6.TabIndex = 11;
            label6.Text = "valor";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(5, 184);
            label7.Name = "label7";
            label7.Size = new Size(69, 15);
            label7.TabIndex = 12;
            label7.Text = "diagnostico";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(5, 214);
            label8.Name = "label8";
            label8.Size = new Size(80, 15);
            label8.TabIndex = 13;
            label8.Text = "acompañante";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(260, 1);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 14;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(260, 28);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 15;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(260, 55);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 16;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(260, 86);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 17;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(260, 115);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 18;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(260, 144);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 23);
            textBox6.TabIndex = 19;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(260, 176);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(100, 23);
            textBox7.TabIndex = 20;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(260, 206);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(100, 23);
            textBox8.TabIndex = 21;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvCitas);
            Controls.Add(consulta);
            Controls.Add(anular);
            Controls.Add(actualizar);
            Controls.Add(btnCita);
            Controls.Add(conectar);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvCitas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void Actualizar_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button conectar;
        private Button btnCita;
        private Button actualizar;
        private Button anular;
        private Button consulta;
        private DataGridView dgvCitas;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
    }
}
