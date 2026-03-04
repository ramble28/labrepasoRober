namespace labrepasoRober
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.labelNUM = new System.Windows.Forms.Label();
            this.labelnombre = new System.Windows.Forms.Label();
            this.labelapellido = new System.Windows.Forms.Label();
            this.labelsueldo = new System.Windows.Forms.Label();
            this.numericEmpleado = new System.Windows.Forms.NumericUpDown();
            this.numericSueldo = new System.Windows.Forms.NumericUpDown();
            this.textBoxNombre = new System.Windows.Forms.TextBox();
            this.textBoxApellido = new System.Windows.Forms.TextBox();
            this.dataGridViewEmpleados = new System.Windows.Forms.DataGridView();
            this.numericMesAsistencia = new System.Windows.Forms.NumericUpDown();
            this.numericHorasTrabajadasAsistencia = new System.Windows.Forms.NumericUpDown();
            this.numericEmpleadoAsistencia = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewAsistencia = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonReporte = new System.Windows.Forms.Button();
            this.dataGridViewReporte = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericEmpleado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericSueldo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEmpleados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMesAsistencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericHorasTrabajadasAsistencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEmpleadoAsistencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAsistencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReporte)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(35, 28);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(930, 450);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.button2);
            this.tabPage1.Controls.Add(this.dataGridViewEmpleados);
            this.tabPage1.Controls.Add(this.textBoxApellido);
            this.tabPage1.Controls.Add(this.textBoxNombre);
            this.tabPage1.Controls.Add(this.numericSueldo);
            this.tabPage1.Controls.Add(this.numericEmpleado);
            this.tabPage1.Controls.Add(this.labelsueldo);
            this.tabPage1.Controls.Add(this.labelapellido);
            this.tabPage1.Controls.Add(this.labelnombre);
            this.tabPage1.Controls.Add(this.labelNUM);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(922, 421);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "empleados";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.dataGridViewAsistencia);
            this.tabPage2.Controls.Add(this.numericMesAsistencia);
            this.tabPage2.Controls.Add(this.numericHorasTrabajadasAsistencia);
            this.tabPage2.Controls.Add(this.numericEmpleadoAsistencia);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(922, 421);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "asistencia";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.buttonReporte);
            this.tabPage3.Controls.Add(this.dataGridViewReporte);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(922, 421);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "reporte";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // labelNUM
            // 
            this.labelNUM.AutoSize = true;
            this.labelNUM.Location = new System.Drawing.Point(31, 30);
            this.labelNUM.Name = "labelNUM";
            this.labelNUM.Size = new System.Drawing.Size(144, 16);
            this.labelNUM.TabIndex = 0;
            this.labelNUM.Text = "NUMERO EMPLEADO";
            // 
            // labelnombre
            // 
            this.labelnombre.AutoSize = true;
            this.labelnombre.Location = new System.Drawing.Point(31, 78);
            this.labelnombre.Name = "labelnombre";
            this.labelnombre.Size = new System.Drawing.Size(143, 16);
            this.labelnombre.TabIndex = 1;
            this.labelnombre.Text = "NOMBRE EMPLEADO";
            // 
            // labelapellido
            // 
            this.labelapellido.AutoSize = true;
            this.labelapellido.Location = new System.Drawing.Point(31, 142);
            this.labelapellido.Name = "labelapellido";
            this.labelapellido.Size = new System.Drawing.Size(148, 16);
            this.labelapellido.TabIndex = 2;
            this.labelapellido.Text = "APELLIDO EMPLEADO";
            // 
            // labelsueldo
            // 
            this.labelsueldo.AutoSize = true;
            this.labelsueldo.Location = new System.Drawing.Point(30, 230);
            this.labelsueldo.Name = "labelsueldo";
            this.labelsueldo.Size = new System.Drawing.Size(115, 16);
            this.labelsueldo.TabIndex = 3;
            this.labelsueldo.Text = "SUELDO X HORA";
            // 
            // numericEmpleado
            // 
            this.numericEmpleado.Location = new System.Drawing.Point(268, 24);
            this.numericEmpleado.Name = "numericEmpleado";
            this.numericEmpleado.Size = new System.Drawing.Size(120, 22);
            this.numericEmpleado.TabIndex = 4;
            // 
            // numericSueldo
            // 
            this.numericSueldo.DecimalPlaces = 2;
            this.numericSueldo.Location = new System.Drawing.Point(268, 230);
            this.numericSueldo.Name = "numericSueldo";
            this.numericSueldo.Size = new System.Drawing.Size(120, 22);
            this.numericSueldo.TabIndex = 5;
            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Location = new System.Drawing.Point(268, 72);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(158, 22);
            this.textBoxNombre.TabIndex = 6;
            // 
            // textBoxApellido
            // 
            this.textBoxApellido.Location = new System.Drawing.Point(268, 136);
            this.textBoxApellido.Name = "textBoxApellido";
            this.textBoxApellido.Size = new System.Drawing.Size(158, 22);
            this.textBoxApellido.TabIndex = 7;
            // 
            // dataGridViewEmpleados
            // 
            this.dataGridViewEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEmpleados.Location = new System.Drawing.Point(490, 33);
            this.dataGridViewEmpleados.Name = "dataGridViewEmpleados";
            this.dataGridViewEmpleados.RowHeadersWidth = 51;
            this.dataGridViewEmpleados.RowTemplate.Height = 24;
            this.dataGridViewEmpleados.Size = new System.Drawing.Size(367, 256);
            this.dataGridViewEmpleados.TabIndex = 8;
            // 
            // numericMesAsistencia
            // 
            this.numericMesAsistencia.Location = new System.Drawing.Point(255, 171);
            this.numericMesAsistencia.Name = "numericMesAsistencia";
            this.numericMesAsistencia.Size = new System.Drawing.Size(146, 22);
            this.numericMesAsistencia.TabIndex = 13;
            // 
            // numericHorasTrabajadasAsistencia
            // 
            this.numericHorasTrabajadasAsistencia.Location = new System.Drawing.Point(255, 93);
            this.numericHorasTrabajadasAsistencia.Name = "numericHorasTrabajadasAsistencia";
            this.numericHorasTrabajadasAsistencia.Size = new System.Drawing.Size(146, 22);
            this.numericHorasTrabajadasAsistencia.TabIndex = 12;
            // 
            // numericEmpleadoAsistencia
            // 
            this.numericEmpleadoAsistencia.Location = new System.Drawing.Point(255, 29);
            this.numericEmpleadoAsistencia.Name = "numericEmpleadoAsistencia";
            this.numericEmpleadoAsistencia.Size = new System.Drawing.Size(146, 22);
            this.numericEmpleadoAsistencia.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(72, 171);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Mes";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(72, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Horas trabajadas";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "No empleado";
            // 
            // dataGridViewAsistencia
            // 
            this.dataGridViewAsistencia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAsistencia.Location = new System.Drawing.Point(445, 29);
            this.dataGridViewAsistencia.Name = "dataGridViewAsistencia";
            this.dataGridViewAsistencia.RowHeadersWidth = 51;
            this.dataGridViewAsistencia.RowTemplate.Height = 24;
            this.dataGridViewAsistencia.Size = new System.Drawing.Size(433, 247);
            this.dataGridViewAsistencia.TabIndex = 14;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(92, 238);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(233, 52);
            this.button1.TabIndex = 15;
            this.button1.Text = "ASISTENCIA";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonReporte
            // 
            this.buttonReporte.Location = new System.Drawing.Point(363, 326);
            this.buttonReporte.Name = "buttonReporte";
            this.buttonReporte.Size = new System.Drawing.Size(192, 49);
            this.buttonReporte.TabIndex = 3;
            this.buttonReporte.Text = "Generar reporte";
            this.buttonReporte.UseVisualStyleBackColor = true;
            this.buttonReporte.Click += new System.EventHandler(this.buttonReporte_Click);
            // 
            // dataGridViewReporte
            // 
            this.dataGridViewReporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReporte.Location = new System.Drawing.Point(89, 15);
            this.dataGridViewReporte.Name = "dataGridViewReporte";
            this.dataGridViewReporte.RowHeadersWidth = 51;
            this.dataGridViewReporte.RowTemplate.Height = 24;
            this.dataGridViewReporte.Size = new System.Drawing.Size(645, 259);
            this.dataGridViewReporte.TabIndex = 2;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(325, 320);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(192, 49);
            this.button2.TabIndex = 9;
            this.button2.Text = "Generar reporte";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1010, 520);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericEmpleado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericSueldo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEmpleados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMesAsistencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericHorasTrabajadasAsistencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEmpleadoAsistencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAsistencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReporte)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label labelsueldo;
        private System.Windows.Forms.Label labelapellido;
        private System.Windows.Forms.Label labelnombre;
        private System.Windows.Forms.Label labelNUM;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dataGridViewEmpleados;
        private System.Windows.Forms.TextBox textBoxApellido;
        private System.Windows.Forms.TextBox textBoxNombre;
        private System.Windows.Forms.NumericUpDown numericSueldo;
        private System.Windows.Forms.NumericUpDown numericEmpleado;
        private System.Windows.Forms.NumericUpDown numericMesAsistencia;
        private System.Windows.Forms.NumericUpDown numericHorasTrabajadasAsistencia;
        private System.Windows.Forms.NumericUpDown numericEmpleadoAsistencia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridViewAsistencia;
        private System.Windows.Forms.Button buttonReporte;
        private System.Windows.Forms.DataGridView dataGridViewReporte;
        private System.Windows.Forms.Button button2;
    }
}

