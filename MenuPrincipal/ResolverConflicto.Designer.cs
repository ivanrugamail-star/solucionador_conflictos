namespace MenuPrincipal
{
    partial class ResolverConflicto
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.velocidadesGridView = new System.Windows.Forms.DataGridView();
            this.CambiarTodasBtn = new System.Windows.Forms.Button();
            this.cambiarSeleccionadasBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.velocidadesGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(261, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Los vuelos entrarán en conflicto.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(141, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(455, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Selecciona las velocidades que deseas editar para resolver los conflictos:";
            // 
            // velocidadesGridView
            // 
            this.velocidadesGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.velocidadesGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.velocidadesGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.velocidadesGridView.Location = new System.Drawing.Point(144, 125);
            this.velocidadesGridView.Name = "velocidadesGridView";
            this.velocidadesGridView.RowHeadersWidth = 51;
            this.velocidadesGridView.RowTemplate.Height = 24;
            this.velocidadesGridView.Size = new System.Drawing.Size(449, 164);
            this.velocidadesGridView.TabIndex = 2;
            // 
            // CambiarTodasBtn
            // 
            this.CambiarTodasBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CambiarTodasBtn.Location = new System.Drawing.Point(410, 333);
            this.CambiarTodasBtn.Name = "CambiarTodasBtn";
            this.CambiarTodasBtn.Size = new System.Drawing.Size(149, 42);
            this.CambiarTodasBtn.TabIndex = 4;
            this.CambiarTodasBtn.Text = "Editar todas las velocidades";
            this.CambiarTodasBtn.UseVisualStyleBackColor = true;
            this.CambiarTodasBtn.Click += new System.EventHandler(this.CambiarTodasBtn_Click);
            // 
            // cambiarSeleccionadasBtn
            // 
            this.cambiarSeleccionadasBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cambiarSeleccionadasBtn.Location = new System.Drawing.Point(185, 333);
            this.cambiarSeleccionadasBtn.Name = "cambiarSeleccionadasBtn";
            this.cambiarSeleccionadasBtn.Size = new System.Drawing.Size(149, 44);
            this.cambiarSeleccionadasBtn.TabIndex = 5;
            this.cambiarSeleccionadasBtn.Text = "Editar velocidades seleccionadas";
            this.cambiarSeleccionadasBtn.UseVisualStyleBackColor = true;
            this.cambiarSeleccionadasBtn.Click += new System.EventHandler(this.cambiarSeleccionadasBtn_Click);
            // 
            // ResolverConflicto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(722, 426);
            this.Controls.Add(this.cambiarSeleccionadasBtn);
            this.Controls.Add(this.CambiarTodasBtn);
            this.Controls.Add(this.velocidadesGridView);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ResolverConflicto";
            this.Text = "ResolverConflicto";
            this.Load += new System.EventHandler(this.ResolverConflicto_Load);
            ((System.ComponentModel.ISupportInitialize)(this.velocidadesGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView velocidadesGridView;
        private System.Windows.Forms.Button CambiarTodasBtn;
        private System.Windows.Forms.Button cambiarSeleccionadasBtn;
    }
}