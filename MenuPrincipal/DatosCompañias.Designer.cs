namespace MenuPrincipal
{
    partial class DatosCompañias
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

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.eliminarBtn = new System.Windows.Forms.Button();
            this.cerrarBtn = new System.Windows.Forms.Button();
            this.compañiasTabla = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.compañiasTabla)).BeginInit();
            this.SuspendLayout();
            // 
            // eliminarBtn
            // 
            this.eliminarBtn.BackColor = System.Drawing.SystemColors.Control;
            this.eliminarBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eliminarBtn.Location = new System.Drawing.Point(260, 320);
            this.eliminarBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.eliminarBtn.Name = "eliminarBtn";
            this.eliminarBtn.Size = new System.Drawing.Size(197, 30);
            this.eliminarBtn.TabIndex = 10;
            this.eliminarBtn.Text = "Eliminar Compañía";
            this.eliminarBtn.UseVisualStyleBackColor = false;
            this.eliminarBtn.Click += new System.EventHandler(this.eliminarBtn_Click);
            // 
            // cerrarBtn
            // 
            this.cerrarBtn.BackColor = System.Drawing.SystemColors.Control;
            this.cerrarBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cerrarBtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cerrarBtn.Location = new System.Drawing.Point(574, 320);
            this.cerrarBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cerrarBtn.Name = "cerrarBtn";
            this.cerrarBtn.Size = new System.Drawing.Size(83, 30);
            this.cerrarBtn.TabIndex = 9;
            this.cerrarBtn.Text = "Cerrar";
            this.cerrarBtn.UseVisualStyleBackColor = false;
            this.cerrarBtn.Click += new System.EventHandler(this.cerrarBtn_Click);
            // 
            // compañiasTabla
            // 
            this.compañiasTabla.AllowUserToAddRows = false;
            this.compañiasTabla.AllowUserToDeleteRows = false;
            this.compañiasTabla.AllowUserToResizeColumns = false;
            this.compañiasTabla.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.compañiasTabla.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.compañiasTabla.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.compañiasTabla.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.compañiasTabla.BackgroundColor = System.Drawing.Color.SteelBlue;
            this.compañiasTabla.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.compañiasTabla.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.compañiasTabla.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.compañiasTabla.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.compañiasTabla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.RoyalBlue;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.compañiasTabla.DefaultCellStyle = dataGridViewCellStyle3;
            this.compañiasTabla.EnableHeadersVisualStyles = false;
            this.compañiasTabla.Location = new System.Drawing.Point(55, 44);
            this.compañiasTabla.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.compañiasTabla.Name = "compañiasTabla";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.compañiasTabla.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.compañiasTabla.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.compañiasTabla.RowTemplate.Height = 28;
            this.compañiasTabla.Size = new System.Drawing.Size(602, 257);
            this.compañiasTabla.TabIndex = 8;
            // 
            // DatosCompañias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(723, 402);
            this.Controls.Add(this.eliminarBtn);
            this.Controls.Add(this.cerrarBtn);
            this.Controls.Add(this.compañiasTabla);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "DatosCompañias";
            this.Text = "Companies Data";
            this.Load += new System.EventHandler(this.DatosCompañias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.compañiasTabla)).EndInit();
            this.ResumeLayout(false);

        }
    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>

        #endregion

        private System.Windows.Forms.Button cerrarBtn;
        private System.Windows.Forms.Button eliminarBtn;
        private System.Windows.Forms.DataGridView compañiasTabla;
    }
}