namespace MenuPrincipal
{
    partial class Filtro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.filtroDataView = new System.Windows.Forms.DataGridView();
            this.aceptarBTN = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.filtroDataView)).BeginInit();
            this.SuspendLayout();
            // 
            // filtroDataView
            // 
            this.filtroDataView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.filtroDataView.Location = new System.Drawing.Point(80, 98);
            this.filtroDataView.Name = "filtroDataView";
            this.filtroDataView.RowHeadersWidth = 51;
            this.filtroDataView.RowTemplate.Height = 24;
            this.filtroDataView.Size = new System.Drawing.Size(604, 177);
            this.filtroDataView.TabIndex = 0;
            // 
            // aceptarBTN
            // 
            this.aceptarBTN.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aceptarBTN.Location = new System.Drawing.Point(336, 299);
            this.aceptarBTN.Name = "aceptarBTN";
            this.aceptarBTN.Size = new System.Drawing.Size(117, 29);
            this.aceptarBTN.TabIndex = 1;
            this.aceptarBTN.Text = "Aplicar flitro";
            this.aceptarBTN.UseVisualStyleBackColor = true;
            this.aceptarBTN.Click += new System.EventHandler(this.aceptarBTN_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(146, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(479, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "A continuación se muestran todos los vuelos del espacio aéreo actual";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(189, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(388, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Selecciona los vuelos a filtrar en el nuevo espacio aéreo";
            // 
            // Filtro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(755, 352);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.aceptarBTN);
            this.Controls.Add(this.filtroDataView);
            this.Name = "Filtro";
            this.Text = "Filtro";
            this.Load += new System.EventHandler(this.Filtro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.filtroDataView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView filtroDataView;
        private System.Windows.Forms.Button aceptarBTN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}