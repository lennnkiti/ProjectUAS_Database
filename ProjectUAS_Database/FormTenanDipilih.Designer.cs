namespace ProjectUAS_Database
{
    partial class FormTenanDipilih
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
            this.labelNamaTenan = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBoxMenu = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelNamaTenan
            // 
            this.labelNamaTenan.AutoSize = true;
            this.labelNamaTenan.BackColor = System.Drawing.Color.Khaki;
            this.labelNamaTenan.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNamaTenan.Location = new System.Drawing.Point(223, 18);
            this.labelNamaTenan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNamaTenan.Name = "labelNamaTenan";
            this.labelNamaTenan.Size = new System.Drawing.Size(224, 41);
            this.labelNamaTenan.TabIndex = 65;
            this.labelNamaTenan.Text = "NAMA TENAN";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Khaki;
            this.panel1.Controls.Add(this.labelNamaTenan);
            this.panel1.Location = new System.Drawing.Point(13, 13);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(600, 76);
            this.panel1.TabIndex = 68;
            // 
            // comboBoxMenu
            // 
            this.comboBoxMenu.FormattingEnabled = true;
            this.comboBoxMenu.Location = new System.Drawing.Point(86, 142);
            this.comboBoxMenu.Name = "comboBoxMenu";
            this.comboBoxMenu.Size = new System.Drawing.Size(121, 24);
            this.comboBoxMenu.TabIndex = 69;
            // 
            // FormTenanDipilih
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1495, 913);
            this.Controls.Add(this.comboBoxMenu);
            this.Controls.Add(this.panel1);
            this.Name = "FormTenanDipilih";
            this.Text = "FormGassKanLanjut";
            this.Load += new System.EventHandler(this.FormGassKanLanjut_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelNamaTenan;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBoxMenu;
    }
}