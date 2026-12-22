namespace MenuPrincipal
{
    partial class MostrarDatosVuelos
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
            this.VuelosGridView = new System.Windows.Forms.DataGridView();
            this.CerrarBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.VuelosGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // VuelosGridView
            // 
            this.VuelosGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.VuelosGridView.Location = new System.Drawing.Point(32, 33);
            this.VuelosGridView.Name = "VuelosGridView";
            this.VuelosGridView.RowHeadersWidth = 51;
            this.VuelosGridView.RowTemplate.Height = 24;
            this.VuelosGridView.Size = new System.Drawing.Size(732, 214);
            this.VuelosGridView.TabIndex = 0;
            this.VuelosGridView.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.VuelosView_CellEndEdit);
            // 
            // CerrarBtn
            // 
            this.CerrarBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CerrarBtn.Location = new System.Drawing.Point(364, 307);
            this.CerrarBtn.Name = "CerrarBtn";
            this.CerrarBtn.Size = new System.Drawing.Size(75, 28);
            this.CerrarBtn.TabIndex = 1;
            this.CerrarBtn.Text = "Cerrar";
            this.CerrarBtn.UseVisualStyleBackColor = true;
            this.CerrarBtn.Click += new System.EventHandler(this.CerrarBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(29, 267);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(588, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Cambie las velocidades en cualquier momento de la simulación, reiniciando así la " +
    "simulación.";
            // 
            // MostrarDatosVuelos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 347);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CerrarBtn);
            this.Controls.Add(this.VuelosGridView);
            this.Name = "MostrarDatosVuelos";
            this.Text = "MostrarDatosVuelos";
            this.Load += new System.EventHandler(this.MostrarDatosVuelos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.VuelosGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView VuelosGridView;
        private System.Windows.Forms.Button CerrarBtn;
        private System.Windows.Forms.Label label1;
    }
}