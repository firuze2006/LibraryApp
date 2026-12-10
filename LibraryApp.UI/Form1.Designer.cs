
namespace LibraryApp.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblKitab = new System.Windows.Forms.Label();
            this.lblUzv = new System.Windows.Forms.Label();
            this.lblAktiv = new System.Windows.Forms.Label();
            this.cmbKitab = new System.Windows.Forms.ComboBox();
            this.cmbUzv = new System.Windows.Forms.ComboBox();
            this.btnKitabVer = new System.Windows.Forms.Button();
            this.btnKitabQaytar = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnCixis = new System.Windows.Forms.Button();
            this.dgvKitablar = new System.Windows.Forms.DataGridView();
            this.dgvAktivKitablar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitablar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAktivKitablar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblKitab
            // 
            this.lblKitab.AutoSize = true;
            this.lblKitab.Location = new System.Drawing.Point(30, 52);
            this.lblKitab.Name = "lblKitab";
            this.lblKitab.Size = new System.Drawing.Size(40, 16);
            this.lblKitab.TabIndex = 0;
            this.lblKitab.Text = "Kitab:";
            // 
            // lblUzv
            // 
            this.lblUzv.AutoSize = true;
            this.lblUzv.Location = new System.Drawing.Point(30, 105);
            this.lblUzv.Name = "lblUzv";
            this.lblUzv.Size = new System.Drawing.Size(33, 16);
            this.lblUzv.TabIndex = 1;
            this.lblUzv.Text = "Üzv:";
            // 
            // lblAktiv
            // 
            this.lblAktiv.AutoSize = true;
            this.lblAktiv.Location = new System.Drawing.Point(30, 210);
            this.lblAktiv.Name = "lblAktiv";
            this.lblAktiv.Size = new System.Drawing.Size(132, 16);
            this.lblAktiv.TabIndex = 2;
            this.lblAktiv.Text = "Aktiv verilmiş kitablar";
            // 
            // cmbKitab
            // 
            this.cmbKitab.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKitab.FormattingEnabled = true;
            this.cmbKitab.Location = new System.Drawing.Point(142, 44);
            this.cmbKitab.Name = "cmbKitab";
            this.cmbKitab.Size = new System.Drawing.Size(162, 24);
            this.cmbKitab.TabIndex = 3;
            // 
            // cmbUzv
            // 
            this.cmbUzv.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUzv.FormattingEnabled = true;
            this.cmbUzv.Location = new System.Drawing.Point(142, 97);
            this.cmbUzv.Name = "cmbUzv";
            this.cmbUzv.Size = new System.Drawing.Size(162, 24);
            this.cmbUzv.TabIndex = 4;
            // 
            // btnKitabVer
            // 
            this.btnKitabVer.Location = new System.Drawing.Point(33, 152);
            this.btnKitabVer.Name = "btnKitabVer";
            this.btnKitabVer.Size = new System.Drawing.Size(110, 37);
            this.btnKitabVer.TabIndex = 5;
            this.btnKitabVer.Text = "Kitab ver";
            this.btnKitabVer.UseVisualStyleBackColor = true;
            // 
            // btnKitabQaytar
            // 
            this.btnKitabQaytar.Location = new System.Drawing.Point(192, 152);
            this.btnKitabQaytar.Name = "btnKitabQaytar";
            this.btnKitabQaytar.Size = new System.Drawing.Size(112, 37);
            this.btnKitabQaytar.TabIndex = 6;
            this.btnKitabQaytar.Text = "Kitabı qaytar";
            this.btnKitabQaytar.UseVisualStyleBackColor = true;
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new System.Drawing.Point(703, 369);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 34);
            this.btnYenile.TabIndex = 7;
            this.btnYenile.Text = "Yenilə";
            this.btnYenile.UseVisualStyleBackColor = true;
            // 
            // btnCixis
            // 
            this.btnCixis.Location = new System.Drawing.Point(875, 369);
            this.btnCixis.Name = "btnCixis";
            this.btnCixis.Size = new System.Drawing.Size(112, 34);
            this.btnCixis.TabIndex = 8;
            this.btnCixis.Text = "Çıxış";
            this.btnCixis.UseVisualStyleBackColor = true;
            // 
            // dgvKitablar
            // 
            this.dgvKitablar.AllowUserToAddRows = false;
            this.dgvKitablar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKitablar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKitablar.Location = new System.Drawing.Point(369, 12);
            this.dgvKitablar.Name = "dgvKitablar";
            this.dgvKitablar.ReadOnly = true;
            this.dgvKitablar.RowHeadersWidth = 51;
            this.dgvKitablar.Size = new System.Drawing.Size(618, 214);
            this.dgvKitablar.TabIndex = 9;
            // 
            // dgvAktivKitablar
            // 
            this.dgvAktivKitablar.AllowUserToAddRows = false;
            this.dgvAktivKitablar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAktivKitablar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAktivKitablar.Location = new System.Drawing.Point(33, 262);
            this.dgvAktivKitablar.Name = "dgvAktivKitablar";
            this.dgvAktivKitablar.ReadOnly = true;
            this.dgvAktivKitablar.RowHeadersWidth = 51;
            this.dgvAktivKitablar.Size = new System.Drawing.Size(597, 201);
            this.dgvAktivKitablar.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1063, 475);
            this.Controls.Add(this.dgvAktivKitablar);
            this.Controls.Add(this.dgvKitablar);
            this.Controls.Add(this.btnCixis);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnKitabQaytar);
            this.Controls.Add(this.btnKitabVer);
            this.Controls.Add(this.cmbUzv);
            this.Controls.Add(this.cmbKitab);
            this.Controls.Add(this.lblAktiv);
            this.Controls.Add(this.lblUzv);
            this.Controls.Add(this.lblKitab);
            this.Name = "Form1";
            this.Text = "Kitabxana idarəetmə sistemi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitablar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAktivKitablar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKitab;
        private System.Windows.Forms.Label lblUzv;
        private System.Windows.Forms.Label lblAktiv;
        private System.Windows.Forms.ComboBox cmbKitab;
        private System.Windows.Forms.ComboBox cmbUzv;
        private System.Windows.Forms.Button btnKitabVer;
        private System.Windows.Forms.Button btnKitabQaytar;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnCixis;
        private System.Windows.Forms.DataGridView dgvKitablar;
        private System.Windows.Forms.DataGridView dgvAktivKitablar;
    }
}
