namespace ProjectUAS_Database
{
    partial class FormGassKan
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
            this.buttonKembali = new System.Windows.Forms.Button();
            this.dataGridViewTenan = new System.Windows.Forms.DataGridView();
            this.buttonPesan = new System.Windows.Forms.Button();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label28 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTenan)).BeginInit();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonKembali
            // 
            this.buttonKembali.BackColor = System.Drawing.Color.Khaki;
            this.buttonKembali.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonKembali.Location = new System.Drawing.Point(41, 605);
            this.buttonKembali.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKembali.Name = "buttonKembali";
            this.buttonKembali.Size = new System.Drawing.Size(133, 43);
            this.buttonKembali.TabIndex = 36;
            this.buttonKembali.Text = "Back";
            this.buttonKembali.UseVisualStyleBackColor = false;
            this.buttonKembali.Click += new System.EventHandler(this.buttonKembali_Click);
            // 
            // dataGridViewTenan
            // 
            this.dataGridViewTenan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTenan.Location = new System.Drawing.Point(41, 199);
            this.dataGridViewTenan.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewTenan.Name = "dataGridViewTenan";
            this.dataGridViewTenan.RowHeadersWidth = 51;
            this.dataGridViewTenan.Size = new System.Drawing.Size(740, 389);
            this.dataGridViewTenan.TabIndex = 38;
            this.dataGridViewTenan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewTenan_CellContentClick);
            // 
            // buttonPesan
            // 
            this.buttonPesan.BackColor = System.Drawing.Color.Khaki;
            this.buttonPesan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold);
            this.buttonPesan.Location = new System.Drawing.Point(648, 605);
            this.buttonPesan.Margin = new System.Windows.Forms.Padding(4);
            this.buttonPesan.Name = "buttonPesan";
            this.buttonPesan.Size = new System.Drawing.Size(133, 43);
            this.buttonPesan.TabIndex = 35;
            this.buttonPesan.Text = "Order";
            this.buttonPesan.UseVisualStyleBackColor = false;
            // 
            // txtCari
            // 
            this.txtCari.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.txtCari.Location = new System.Drawing.Point(307, 17);
            this.txtCari.Margin = new System.Windows.Forms.Padding(4);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(372, 27);
            this.txtCari.TabIndex = 2;
            this.txtCari.TextChanged += new System.EventHandler(this.txtCari_TextChanged);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Beige;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.txtCari);
            this.panel4.Controls.Add(this.label28);
            this.panel4.Location = new System.Drawing.Point(41, 136);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(740, 65);
            this.panel4.TabIndex = 65;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(37, 20);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(228, 21);
            this.label28.TabIndex = 1;
            this.label28.Text = "Cari Berdasarkan nama   :";
            this.label28.Click += new System.EventHandler(this.label28_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(41, 36);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(740, 73);
            this.label3.TabIndex = 78;
            this.label3.Text = "DAFTAR PESANAN";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormGassKan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(820, 676);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.buttonPesan);
            this.Controls.Add(this.dataGridViewTenan);
            this.Controls.Add(this.buttonKembali);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FormGassKan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormGassKan";
            this.Load += new System.EventHandler(this.FormGassKan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTenan)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button buttonKembali;
        private System.Windows.Forms.DataGridView dataGridViewTenan;
        private System.Windows.Forms.Button buttonPesan;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label3;
    }
}