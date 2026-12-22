namespace MenuPrincipal
{
    partial class CalcularDistancia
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
            this.distanciaLbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // distanciaLbl
            // 
            this.distanciaLbl.AutoSize = true;
            this.distanciaLbl.BackColor = System.Drawing.Color.Transparent;
            this.distanciaLbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.distanciaLbl.Location = new System.Drawing.Point(25, 25);
            this.distanciaLbl.Name = "distanciaLbl";
            this.distanciaLbl.Size = new System.Drawing.Size(70, 16);
            this.distanciaLbl.TabIndex = 0;
            this.distanciaLbl.Text = "                     ";
            // 
            // CalcularDistancia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(577, 69);
            this.Controls.Add(this.distanciaLbl);
            this.Name = "CalcularDistancia";
            this.Text = "CaulcularDistancia";
            this.Load += new System.EventHandler(this.CalcularDistancia_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label distanciaLbl;
    }
}