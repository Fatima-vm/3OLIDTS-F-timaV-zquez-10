namespace _3OLIDTS_FátimaVázquez_10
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
            this.dgvConsultas = new System.Windows.Forms.DataGridView();
            this.tbparametro2 = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lbParametro2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvConsultas
            // 
            this.dgvConsultas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConsultas.Location = new System.Drawing.Point(63, 134);
            this.dgvConsultas.Name = "dgvConsultas";
            this.dgvConsultas.Size = new System.Drawing.Size(398, 167);
            this.dgvConsultas.TabIndex = 0;
            // 
            // tbparametro2
            // 
            this.tbparametro2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbparametro2.Location = new System.Drawing.Point(158, 74);
            this.tbparametro2.Name = "tbparametro2";
            this.tbparametro2.Size = new System.Drawing.Size(176, 23);
            this.tbparametro2.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.Location = new System.Drawing.Point(395, 64);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(90, 36);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lbParametro2
            // 
            this.lbParametro2.AutoSize = true;
            this.lbParametro2.BackColor = System.Drawing.Color.Gainsboro;
            this.lbParametro2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbParametro2.Location = new System.Drawing.Point(34, 69);
            this.lbParametro2.Name = "lbParametro2";
            this.lbParametro2.Size = new System.Drawing.Size(102, 25);
            this.lbParametro2.TabIndex = 3;
            this.lbParametro2.Text = "Parametro";
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.IndianRed;
            this.ClientSize = new System.Drawing.Size(544, 400);
            this.Controls.Add(this.lbParametro2);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.tbparametro2);
            this.Controls.Add(this.dgvConsultas);
            this.Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbParametro;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbParametro;
        private System.Windows.Forms.Button btBuscar;
        private System.Windows.Forms.DataGridView dgvConsulta;
        private System.Windows.Forms.DataGridView dgvConsultas;
        private System.Windows.Forms.TextBox tbparametro2;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lbParametro2;
    }
}

