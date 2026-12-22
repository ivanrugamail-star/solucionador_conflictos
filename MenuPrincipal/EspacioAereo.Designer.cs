namespace MenuPrincipal
{
    partial class EspacioAereo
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
            this.components = new System.ComponentModel.Container();
            this.SimPanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.MoverBtn = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.IniciarPic = new System.Windows.Forms.Button();
            this.DetenerPic = new System.Windows.Forms.Button();
            this.datosPlanesVueloBtn = new System.Windows.Forms.Button();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.alarmaLbl = new System.Windows.Forms.Label();
            this.conflictoBtn = new System.Windows.Forms.Button();
            this.DeshacerBtn = new System.Windows.Forms.Button();
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.guardarBtn = new System.Windows.Forms.Button();
            this.duplicarvelocidadBtn = new System.Windows.Forms.Button();
            this.FiltroBtn = new System.Windows.Forms.Button();
            this.desactivarBtn = new System.Windows.Forms.Button();
            this.reiniciarBtn = new System.Windows.Forms.Button();
            this.pdfBtn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // SimPanel
            // 
            this.SimPanel.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.SimPanel.Location = new System.Drawing.Point(265, 78);
            this.SimPanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SimPanel.Name = "SimPanel";
            this.SimPanel.Size = new System.Drawing.Size(914, 600);
            this.SimPanel.TabIndex = 1;
            this.SimPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.SimPanel_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(244, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(19, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = " 0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(262, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(15, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "0";
            // 
            // MoverBtn
            // 
            this.MoverBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MoverBtn.Location = new System.Drawing.Point(174, 112);
            this.MoverBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MoverBtn.Name = "MoverBtn";
            this.MoverBtn.Size = new System.Drawing.Size(75, 32);
            this.MoverBtn.TabIndex = 5;
            this.MoverBtn.Text = "Mover";
            this.MoverBtn.UseVisualStyleBackColor = true;
            this.MoverBtn.Click += new System.EventHandler(this.MoverBtn_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // IniciarPic
            // 
            this.IniciarPic.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IniciarPic.Location = new System.Drawing.Point(93, 112);
            this.IniciarPic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.IniciarPic.Name = "IniciarPic";
            this.IniciarPic.Size = new System.Drawing.Size(75, 32);
            this.IniciarPic.TabIndex = 6;
            this.IniciarPic.Text = "Iniciar";
            this.IniciarPic.UseVisualStyleBackColor = true;
            this.IniciarPic.Click += new System.EventHandler(this.IniciarPic_Click);
            // 
            // DetenerPic
            // 
            this.DetenerPic.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DetenerPic.Location = new System.Drawing.Point(12, 112);
            this.DetenerPic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DetenerPic.Name = "DetenerPic";
            this.DetenerPic.Size = new System.Drawing.Size(75, 32);
            this.DetenerPic.TabIndex = 7;
            this.DetenerPic.Text = "Detener";
            this.DetenerPic.UseVisualStyleBackColor = true;
            this.DetenerPic.Click += new System.EventHandler(this.DetenerPic_Click);
            // 
            // datosPlanesVueloBtn
            // 
            this.datosPlanesVueloBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datosPlanesVueloBtn.Location = new System.Drawing.Point(49, 163);
            this.datosPlanesVueloBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.datosPlanesVueloBtn.Name = "datosPlanesVueloBtn";
            this.datosPlanesVueloBtn.Size = new System.Drawing.Size(164, 63);
            this.datosPlanesVueloBtn.TabIndex = 8;
            this.datosPlanesVueloBtn.Text = "Mostrar datos de los vuelos";
            this.datosPlanesVueloBtn.UseVisualStyleBackColor = true;
            this.datosPlanesVueloBtn.Click += new System.EventHandler(this.datosPlanesVueloBtn_Click);
            // 
            // timer2
            // 
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // alarmaLbl
            // 
            this.alarmaLbl.AutoSize = true;
            this.alarmaLbl.BackColor = System.Drawing.Color.Transparent;
            this.alarmaLbl.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.alarmaLbl.ForeColor = System.Drawing.Color.Red;
            this.alarmaLbl.Location = new System.Drawing.Point(579, 43);
            this.alarmaLbl.Name = "alarmaLbl";
            this.alarmaLbl.Size = new System.Drawing.Size(300, 17);
            this.alarmaLbl.TabIndex = 9;
            this.alarmaLbl.Text = "CONFLICTO (Distancia de seguridad infringida)";
            this.alarmaLbl.Paint += new System.Windows.Forms.PaintEventHandler(this.SimPanel_Paint);
            // 
            // conflictoBtn
            // 
            this.conflictoBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.conflictoBtn.Location = new System.Drawing.Point(49, 365);
            this.conflictoBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.conflictoBtn.Name = "conflictoBtn";
            this.conflictoBtn.Size = new System.Drawing.Size(164, 63);
            this.conflictoBtn.TabIndex = 10;
            this.conflictoBtn.Text = "Mostrar posibles conflictos";
            this.conflictoBtn.UseVisualStyleBackColor = true;
            this.conflictoBtn.Click += new System.EventHandler(this.conflictoBtn_Click);
            // 
            // DeshacerBtn
            // 
            this.DeshacerBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeshacerBtn.Location = new System.Drawing.Point(174, 70);
            this.DeshacerBtn.Name = "DeshacerBtn";
            this.DeshacerBtn.Size = new System.Drawing.Size(75, 32);
            this.DeshacerBtn.TabIndex = 11;
            this.DeshacerBtn.Text = "Deshacer";
            this.DeshacerBtn.UseVisualStyleBackColor = true;
            this.DeshacerBtn.Click += new System.EventHandler(this.DeshacerBtn_Click);
            // 
            // timer3
            // 
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // guardarBtn
            // 
            this.guardarBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guardarBtn.Location = new System.Drawing.Point(49, 285);
            this.guardarBtn.Name = "guardarBtn";
            this.guardarBtn.Size = new System.Drawing.Size(164, 63);
            this.guardarBtn.TabIndex = 12;
            this.guardarBtn.Text = "Guardar planes de vuelos";
            this.guardarBtn.UseVisualStyleBackColor = true;
            this.guardarBtn.Click += new System.EventHandler(this.guardarBtn_Click);
            // 
            // duplicarvelocidadBtn
            // 
            this.duplicarvelocidadBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.duplicarvelocidadBtn.Location = new System.Drawing.Point(49, 513);
            this.duplicarvelocidadBtn.Name = "duplicarvelocidadBtn";
            this.duplicarvelocidadBtn.Size = new System.Drawing.Size(164, 41);
            this.duplicarvelocidadBtn.TabIndex = 13;
            this.duplicarvelocidadBtn.Text = "Duplicar velocidad";
            this.duplicarvelocidadBtn.UseVisualStyleBackColor = true;
            this.duplicarvelocidadBtn.Click += new System.EventHandler(this.duplicarvelocidadBtn_Click);
            // 
            // FiltroBtn
            // 
            this.FiltroBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FiltroBtn.Location = new System.Drawing.Point(49, 573);
            this.FiltroBtn.Name = "FiltroBtn";
            this.FiltroBtn.Size = new System.Drawing.Size(164, 39);
            this.FiltroBtn.TabIndex = 14;
            this.FiltroBtn.Text = "Aplicar flitro";
            this.FiltroBtn.UseVisualStyleBackColor = true;
            this.FiltroBtn.Click += new System.EventHandler(this.FiltroBtn_Click);
            // 
            // desactivarBtn
            // 
            this.desactivarBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.desactivarBtn.Location = new System.Drawing.Point(49, 627);
            this.desactivarBtn.Name = "desactivarBtn";
            this.desactivarBtn.Size = new System.Drawing.Size(164, 38);
            this.desactivarBtn.TabIndex = 14;
            this.desactivarBtn.Text = "Desactivar filtro";
            this.desactivarBtn.UseVisualStyleBackColor = true;
            this.desactivarBtn.Click += new System.EventHandler(this.desactivarBtn_Click);
            // 
            // reiniciarBtn
            // 
            this.reiniciarBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reiniciarBtn.Location = new System.Drawing.Point(93, 72);
            this.reiniciarBtn.Name = "reiniciarBtn";
            this.reiniciarBtn.Size = new System.Drawing.Size(75, 29);
            this.reiniciarBtn.TabIndex = 15;
            this.reiniciarBtn.Text = "Reiniciar";
            this.reiniciarBtn.UseVisualStyleBackColor = true;
            this.reiniciarBtn.Click += new System.EventHandler(this.reiniciarBtn_Click);
            // 
            // pdfBtn
            // 
            this.pdfBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pdfBtn.Location = new System.Drawing.Point(49, 442);
            this.pdfBtn.Name = "pdfBtn";
            this.pdfBtn.Size = new System.Drawing.Size(164, 55);
            this.pdfBtn.TabIndex = 16;
            this.pdfBtn.Text = "Crear PDF de los conflictos existentes";
            this.pdfBtn.UseVisualStyleBackColor = true;
            this.pdfBtn.Click += new System.EventHandler(this.pdfBtn_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(49, 231);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(164, 39);
            this.button1.TabIndex = 17;
            this.button1.Text = "Mostrar distancias";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // EspacioAereo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1249, 736);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pdfBtn);
            this.Controls.Add(this.reiniciarBtn);
            this.Controls.Add(this.desactivarBtn);
            this.Controls.Add(this.FiltroBtn);
            this.Controls.Add(this.duplicarvelocidadBtn);
            this.Controls.Add(this.conflictoBtn);
            this.Controls.Add(this.DeshacerBtn);
            this.Controls.Add(this.guardarBtn);
            this.Controls.Add(this.alarmaLbl);
            this.Controls.Add(this.datosPlanesVueloBtn);
            this.Controls.Add(this.DetenerPic);
            this.Controls.Add(this.IniciarPic);
            this.Controls.Add(this.MoverBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SimPanel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "EspacioAereo";
            this.Text = "EspacioAereo";
            this.Load += new System.EventHandler(this.EspacioAereo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel SimPanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button MoverBtn;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button IniciarPic;
        private System.Windows.Forms.Button DetenerPic;
        private System.Windows.Forms.Button datosPlanesVueloBtn;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Label alarmaLbl;
        private System.Windows.Forms.Button conflictoBtn;
        private System.Windows.Forms.Button DeshacerBtn;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Button guardarBtn;
        private System.Windows.Forms.Button duplicarvelocidadBtn;
        private System.Windows.Forms.Button FiltroBtn;
        private System.Windows.Forms.Button desactivarBtn;
        private System.Windows.Forms.Button reiniciarBtn;
        private System.Windows.Forms.Button pdfBtn;
        private System.Windows.Forms.Button button1;
    }
}