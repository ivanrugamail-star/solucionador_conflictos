namespace MenuPrincipal
{
    partial class MenuPrincipal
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.simulaciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.introducirPlanesDeVueloToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.introducirParámetrosDeVueloToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iniciarSimulaciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.menuStrip3 = new System.Windows.Forms.MenuStrip();
            this.compañiasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verCompañiaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.añadirCompañiasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.funcionesBtn = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.menuStrip3.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.simulaciónToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // simulaciónToolStripMenuItem
            // 
            this.simulaciónToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
            this.simulaciónToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.introducirPlanesDeVueloToolStripMenuItem,
            this.introducirParámetrosDeVueloToolStripMenuItem,
            this.iniciarSimulaciónToolStripMenuItem});
            this.simulaciónToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simulaciónToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.simulaciónToolStripMenuItem.Name = "simulaciónToolStripMenuItem";
            this.simulaciónToolStripMenuItem.Size = new System.Drawing.Size(99, 24);
            this.simulaciónToolStripMenuItem.Text = "Simulación";
            // 
            // introducirPlanesDeVueloToolStripMenuItem
            // 
            this.introducirPlanesDeVueloToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
            this.introducirPlanesDeVueloToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.introducirPlanesDeVueloToolStripMenuItem.Name = "introducirPlanesDeVueloToolStripMenuItem";
            this.introducirPlanesDeVueloToolStripMenuItem.Size = new System.Drawing.Size(305, 26);
            this.introducirPlanesDeVueloToolStripMenuItem.Text = "Introducir planes de vuelo";
            this.introducirPlanesDeVueloToolStripMenuItem.Click += new System.EventHandler(this.introducirPlanesDeVueloToolStripMenuItem_Click);
            // 
            // introducirParámetrosDeVueloToolStripMenuItem
            // 
            this.introducirParámetrosDeVueloToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
            this.introducirParámetrosDeVueloToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.introducirParámetrosDeVueloToolStripMenuItem.Name = "introducirParámetrosDeVueloToolStripMenuItem";
            this.introducirParámetrosDeVueloToolStripMenuItem.Size = new System.Drawing.Size(305, 26);
            this.introducirParámetrosDeVueloToolStripMenuItem.Text = "Introducir parámetros de vuelo";
            this.introducirParámetrosDeVueloToolStripMenuItem.Click += new System.EventHandler(this.introducirParametrosSimulacionToolStripMenuItem_Click);
            // 
            // iniciarSimulaciónToolStripMenuItem
            // 
            this.iniciarSimulaciónToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
            this.iniciarSimulaciónToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iniciarSimulaciónToolStripMenuItem.Name = "iniciarSimulaciónToolStripMenuItem";
            this.iniciarSimulaciónToolStripMenuItem.Size = new System.Drawing.Size(305, 26);
            this.iniciarSimulaciónToolStripMenuItem.Text = "Iniciar simulación";
            this.iniciarSimulaciónToolStripMenuItem.Click += new System.EventHandler(this.iniciarSimulaciónToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(69, 353);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Simulador de vuelo";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(72, 396);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(367, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Isaac Johera, Iván Ruiz, Martín Manzanero, Nemanja Cosic";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // menuStrip3
            // 
            this.menuStrip3.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip3.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.compañiasToolStripMenuItem});
            this.menuStrip3.Location = new System.Drawing.Point(0, 28);
            this.menuStrip3.Name = "menuStrip3";
            this.menuStrip3.Size = new System.Drawing.Size(800, 28);
            this.menuStrip3.TabIndex = 4;
            this.menuStrip3.Text = "menuStrip3";
            // 
            // compañiasToolStripMenuItem
            // 
            this.compañiasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.verCompañiaToolStripMenuItem,
            this.añadirCompañiasToolStripMenuItem});
            this.compañiasToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.compañiasToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.compañiasToolStripMenuItem.Name = "compañiasToolStripMenuItem";
            this.compañiasToolStripMenuItem.Size = new System.Drawing.Size(100, 24);
            this.compañiasToolStripMenuItem.Text = "Compañias";
            // 
            // verCompañiaToolStripMenuItem
            // 
            this.verCompañiaToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.verCompañiaToolStripMenuItem.Name = "verCompañiaToolStripMenuItem";
            this.verCompañiaToolStripMenuItem.Size = new System.Drawing.Size(238, 26);
            this.verCompañiaToolStripMenuItem.Text = "Compañias existentes";
            this.verCompañiaToolStripMenuItem.Click += new System.EventHandler(this.verCompañiaToolStripMenuItem_Click);
            // 
            // añadirCompañiasToolStripMenuItem
            // 
            this.añadirCompañiasToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.añadirCompañiasToolStripMenuItem.Name = "añadirCompañiasToolStripMenuItem";
            this.añadirCompañiasToolStripMenuItem.Size = new System.Drawing.Size(238, 26);
            this.añadirCompañiasToolStripMenuItem.Text = "Añadir compañias";
            this.añadirCompañiasToolStripMenuItem.Click += new System.EventHandler(this.añadirCompañiasToolStripMenuItem_Click);
            // 
            // funcionesBtn
            // 
            this.funcionesBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.funcionesBtn.Location = new System.Drawing.Point(495, 28);
            this.funcionesBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.funcionesBtn.Name = "funcionesBtn";
            this.funcionesBtn.Size = new System.Drawing.Size(257, 49);
            this.funcionesBtn.TabIndex = 7;
            this.funcionesBtn.Text = "¿Qué nos hace especial? Consulta aquí nuestras funciones";
            this.funcionesBtn.UseVisualStyleBackColor = true;
            this.funcionesBtn.Click += new System.EventHandler(this.funcionesBtn_Click);
            // 
            // MenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.funcionesBtn);
            this.Controls.Add(this.menuStrip3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú Principal";
            this.LocationChanged += new System.EventHandler(this.MenuPrincipal_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.menuStrip3.ResumeLayout(false);
            this.menuStrip3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem simulaciónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem introducirPlanesDeVueloToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem introducirParámetrosDeVueloToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iniciarSimulaciónToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MenuStrip menuStrip3;
        private System.Windows.Forms.ToolStripMenuItem compañiasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verCompañiaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem añadirCompañiasToolStripMenuItem;
        private System.Windows.Forms.Button funcionesBtn;
    }
}

