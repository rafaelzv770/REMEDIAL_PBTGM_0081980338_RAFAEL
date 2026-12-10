namespace remedial_desktop_0081980338_rafael
{
    partial class Form1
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
            this.txtKodeOrder = new System.Windows.Forms.TextBox();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.txtTotalBiaya = new System.Windows.Forms.TextBox();
            this.txtBerat = new System.Windows.Forms.TextBox();
            this.txtJenisLayanan = new System.Windows.Forms.TextBox();
            this.txtNamaPelanggan = new System.Windows.Forms.TextBox();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnBersihkan = new System.Windows.Forms.Button();
            this.btnCari = new System.Windows.Forms.Button();
            this.dgvLaundry = new System.Windows.Forms.DataGridView();
            this.lblTotalOrder = new System.Windows.Forms.Label();
            this.lblTotalPendapatan = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaundry)).BeginInit();
            this.SuspendLayout();
            // 
            // txtKodeOrder
            // 
            this.txtKodeOrder.Location = new System.Drawing.Point(22, 118);
            this.txtKodeOrder.Name = "txtKodeOrder";
            this.txtKodeOrder.Size = new System.Drawing.Size(166, 20);
            this.txtKodeOrder.TabIndex = 0;
            this.txtKodeOrder.TextChanged += new System.EventHandler(this.txtKodeOrder_TextChanged);
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(385, 52);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(166, 20);
            this.txtCari.TabIndex = 1;
            // 
            // txtTotalBiaya
            // 
            this.txtTotalBiaya.Location = new System.Drawing.Point(22, 288);
            this.txtTotalBiaya.Name = "txtTotalBiaya";
            this.txtTotalBiaya.Size = new System.Drawing.Size(166, 20);
            this.txtTotalBiaya.TabIndex = 2;
            // 
            // txtBerat
            // 
            this.txtBerat.Location = new System.Drawing.Point(22, 244);
            this.txtBerat.Name = "txtBerat";
            this.txtBerat.Size = new System.Drawing.Size(166, 20);
            this.txtBerat.TabIndex = 3;
            // 
            // txtJenisLayanan
            // 
            this.txtJenisLayanan.Location = new System.Drawing.Point(22, 205);
            this.txtJenisLayanan.Name = "txtJenisLayanan";
            this.txtJenisLayanan.Size = new System.Drawing.Size(166, 20);
            this.txtJenisLayanan.TabIndex = 4;
            // 
            // txtNamaPelanggan
            // 
            this.txtNamaPelanggan.Location = new System.Drawing.Point(22, 164);
            this.txtNamaPelanggan.Name = "txtNamaPelanggan";
            this.txtNamaPelanggan.Size = new System.Drawing.Size(166, 20);
            this.txtNamaPelanggan.TabIndex = 5;
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(277, 285);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(113, 23);
            this.btnSimpan.TabIndex = 6;
            this.btnSimpan.Text = "simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(277, 314);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(113, 23);
            this.btnHapus.TabIndex = 7;
            this.btnHapus.Text = "btnHapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnBersihkan
            // 
            this.btnBersihkan.Location = new System.Drawing.Point(482, 314);
            this.btnBersihkan.Name = "btnBersihkan";
            this.btnBersihkan.Size = new System.Drawing.Size(113, 23);
            this.btnBersihkan.TabIndex = 8;
            this.btnBersihkan.Text = "btnBersihkan";
            this.btnBersihkan.UseVisualStyleBackColor = true;
            // 
            // btnCari
            // 
            this.btnCari.Location = new System.Drawing.Point(288, 50);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(75, 23);
            this.btnCari.TabIndex = 9;
            this.btnCari.Text = "btnCari";
            this.btnCari.UseVisualStyleBackColor = true;
            this.btnCari.Click += new System.EventHandler(this.btnCari_Click);
            // 
            // dgvLaundry
            // 
            this.dgvLaundry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLaundry.Location = new System.Drawing.Point(277, 98);
            this.dgvLaundry.Name = "dgvLaundry";
            this.dgvLaundry.Size = new System.Drawing.Size(318, 181);
            this.dgvLaundry.TabIndex = 10;
            this.dgvLaundry.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLaundry_CellContentClick);
            // 
            // lblTotalOrder
            // 
            this.lblTotalOrder.AutoSize = true;
            this.lblTotalOrder.Location = new System.Drawing.Point(22, 102);
            this.lblTotalOrder.Name = "lblTotalOrder";
            this.lblTotalOrder.Size = new System.Drawing.Size(67, 13);
            this.lblTotalOrder.TabIndex = 12;
            this.lblTotalOrder.Text = "lblTotalOrder";
            this.lblTotalOrder.Click += new System.EventHandler(this.lblTotalOrder_Click);
            // 
            // lblTotalPendapatan
            // 
            this.lblTotalPendapatan.AutoSize = true;
            this.lblTotalPendapatan.Location = new System.Drawing.Point(22, 272);
            this.lblTotalPendapatan.Name = "lblTotalPendapatan";
            this.lblTotalPendapatan.Size = new System.Drawing.Size(99, 13);
            this.lblTotalPendapatan.TabIndex = 13;
            this.lblTotalPendapatan.Text = "lblTotalPendapatan";
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(482, 285);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(113, 23);
            this.btnReset.TabIndex = 15;
            this.btnReset.Text = "btnReset";
            this.btnReset.UseVisualStyleBackColor = true;
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(25, 325);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(163, 21);
            this.cmbStatus.TabIndex = 16;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.lblTotalPendapatan);
            this.Controls.Add(this.lblTotalOrder);
            this.Controls.Add(this.dgvLaundry);
            this.Controls.Add(this.btnCari);
            this.Controls.Add(this.btnBersihkan);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.txtNamaPelanggan);
            this.Controls.Add(this.txtJenisLayanan);
            this.Controls.Add(this.txtBerat);
            this.Controls.Add(this.txtTotalBiaya);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.txtKodeOrder);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaundry)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKodeOrder;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.TextBox txtTotalBiaya;
        private System.Windows.Forms.TextBox txtBerat;
        private System.Windows.Forms.TextBox txtJenisLayanan;
        private System.Windows.Forms.TextBox txtNamaPelanggan;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnBersihkan;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.DataGridView dgvLaundry;
        private System.Windows.Forms.Label lblTotalOrder;
        private System.Windows.Forms.Label lblTotalPendapatan;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ComboBox cmbStatus;
    }
}

