namespace MenuPrincipal
{
    partial class Distancia_Ciclos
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
            this.DistanciaSeguridadBox = new System.Windows.Forms.TextBox();
            this.TiempoCicloBox = new System.Windows.Forms.TextBox();
            this.AutorellenoBtn = new System.Windows.Forms.Button();
            this.AceptarBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(65, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Distancia de seguridad:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(107, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tiempo de ciclo:";
            // 
            // DistanciaSeguridadBox
            // 
            this.DistanciaSeguridadBox.Location = new System.Drawing.Point(274, 79);
            this.DistanciaSeguridadBox.Name = "DistanciaSeguridadBox";
            this.DistanciaSeguridadBox.Size = new System.Drawing.Size(100, 22);
            this.DistanciaSeguridadBox.TabIndex = 2;
            // 
            // TiempoCicloBox
            // 
            this.TiempoCicloBox.Location = new System.Drawing.Point(274, 142);
            this.TiempoCicloBox.Name = "TiempoCicloBox";
            this.TiempoCicloBox.Size = new System.Drawing.Size(100, 22);
            this.TiempoCicloBox.TabIndex = 3;
            // 
            // AutorellenoBtn
            // 
            this.AutorellenoBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AutorellenoBtn.Location = new System.Drawing.Point(110, 213);
            this.AutorellenoBtn.Name = "AutorellenoBtn";
            this.AutorellenoBtn.Size = new System.Drawing.Size(108, 30);
            this.AutorellenoBtn.TabIndex = 4;
            this.AutorellenoBtn.Text = "Autorellenar";
            this.AutorellenoBtn.UseVisualStyleBackColor = true;
            this.AutorellenoBtn.Click += new System.EventHandler(this.AutorellenoBtn_Click);
            // 
            // AceptarBtn
            // 
            this.AceptarBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AceptarBtn.Location = new System.Drawing.Point(287, 213);
            this.AceptarBtn.Name = "AceptarBtn";
            this.AceptarBtn.Size = new System.Drawing.Size(75, 30);
            this.AceptarBtn.TabIndex = 5;
            this.AceptarBtn.Text = "Aplicar";
            this.AceptarBtn.UseVisualStyleBackColor = true;
            this.AceptarBtn.Click += new System.EventHandler(this.AceptarBtn_Click);
            // 
            // Distancia_Ciclos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(489, 314);
            this.Controls.Add(this.AceptarBtn);
            this.Controls.Add(this.AutorellenoBtn);
            this.Controls.Add(this.TiempoCicloBox);
            this.Controls.Add(this.DistanciaSeguridadBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Distancia_Ciclos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Distancia_Ciclos";
            this.Load += new System.EventHandler(this.Distancia_Ciclos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox DistanciaSeguridadBox;
        private System.Windows.Forms.TextBox TiempoCicloBox;
        private System.Windows.Forms.Button AutorellenoBtn;
        private System.Windows.Forms.Button AceptarBtn;
    }
}