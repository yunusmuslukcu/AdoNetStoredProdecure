namespace AdoNetStoredProdecureProject
{
    partial class HastaneControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblSeciliID = new System.Windows.Forms.Label();
            this.lblHastaneAdi = new System.Windows.Forms.Label();
            this.txtHastaneAdi = new System.Windows.Forms.TextBox();
            this.lblHastaneIlce = new System.Windows.Forms.Label();
            this.txtHastaneIlce = new System.Windows.Forms.TextBox();
            this.lblHastaneNumarasi = new System.Windows.Forms.Label();
            this.txtHastaneNumarasi = new System.Windows.Forms.TextBox();
            this.lblHastaneAdresi = new System.Windows.Forms.Label();
            this.txtHastaneAdresi = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvHastaneler = new System.Windows.Forms.DataGridView();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastaneler)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(764, 50);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(764, 50);
            this.lblTitle.Text = "Hastane Bilgileri Yönetim Paneli";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSeciliID
            // 
            this.lblSeciliID.AutoSize = true;
            this.lblSeciliID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeciliID.ForeColor = System.Drawing.Color.DimGray;
            this.lblSeciliID.Location = new System.Drawing.Point(20, 65);
            this.lblSeciliID.Name = "lblSeciliID";
            this.lblSeciliID.Size = new System.Drawing.Size(77, 15);
            this.lblSeciliID.Text = "Seçili ID: Yok";
            // 
            // lblHastaneAdi
            // 
            this.lblHastaneAdi.AutoSize = true;
            this.lblHastaneAdi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHastaneAdi.Location = new System.Drawing.Point(20, 95);
            this.lblHastaneAdi.Name = "lblHastaneAdi";
            this.lblHastaneAdi.Size = new System.Drawing.Size(78, 17);
            this.lblHastaneAdi.Text = "Hastane Adı";
            // 
            // txtHastaneAdi
            // 
            this.txtHastaneAdi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtHastaneAdi.Location = new System.Drawing.Point(23, 115);
            this.txtHastaneAdi.Name = "txtHastaneAdi";
            this.txtHastaneAdi.Size = new System.Drawing.Size(220, 25);
            this.txtHastaneAdi.TabIndex = 1;
            // 
            // lblHastaneIlce
            // 
            this.lblHastaneIlce.AutoSize = true;
            this.lblHastaneIlce.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHastaneIlce.Location = new System.Drawing.Point(20, 155);
            this.lblHastaneIlce.Name = "lblHastaneIlce";
            this.lblHastaneIlce.Size = new System.Drawing.Size(27, 17);
            this.lblHastaneIlce.Text = "İlçe";
            // 
            // txtHastaneIlce
            // 
            this.txtHastaneIlce.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtHastaneIlce.Location = new System.Drawing.Point(23, 175);
            this.txtHastaneIlce.Name = "txtHastaneIlce";
            this.txtHastaneIlce.Size = new System.Drawing.Size(220, 25);
            this.txtHastaneIlce.TabIndex = 2;
            // 
            // lblHastaneNumarasi
            // 
            this.lblHastaneNumarasi.AutoSize = true;
            this.lblHastaneNumarasi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHastaneNumarasi.Location = new System.Drawing.Point(20, 215);
            this.lblHastaneNumarasi.Name = "lblHastaneNumarasi";
            this.lblHastaneNumarasi.Size = new System.Drawing.Size(115, 17);
            this.lblHastaneNumarasi.Text = "Hastane Numarası";
            // 
            // txtHastaneNumarasi
            // 
            this.txtHastaneNumarasi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtHastaneNumarasi.Location = new System.Drawing.Point(23, 235);
            this.txtHastaneNumarasi.Name = "txtHastaneNumarasi";
            this.txtHastaneNumarasi.Size = new System.Drawing.Size(220, 25);
            this.txtHastaneNumarasi.TabIndex = 3;
            // 
            // lblHastaneAdresi
            // 
            this.lblHastaneAdresi.AutoSize = true;
            this.lblHastaneAdresi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHastaneAdresi.Location = new System.Drawing.Point(20, 275);
            this.lblHastaneAdresi.Name = "lblHastaneAdresi";
            this.lblHastaneAdresi.Size = new System.Drawing.Size(45, 17);
            this.lblHastaneAdresi.Text = "Adresi";
            // 
            // txtHastaneAdresi
            // 
            this.txtHastaneAdresi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtHastaneAdresi.Location = new System.Drawing.Point(23, 295);
            this.txtHastaneAdresi.Multiline = true;
            this.txtHastaneAdresi.Name = "txtHastaneAdresi";
            this.txtHastaneAdresi.Size = new System.Drawing.Size(220, 80);
            this.txtHastaneAdresi.TabIndex = 4;
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(23, 395);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 35);
            this.btnEkle.TabIndex = 5;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(143, 395);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(100, 35);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(23, 445);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 35);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(143, 445);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(100, 35);
            this.btnTemizle.TabIndex = 8;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // dgvHastaneler
            // 
            this.dgvHastaneler.AllowUserToAddRows = false;
            this.dgvHastaneler.AllowUserToDeleteRows = false;
            this.dgvHastaneler.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvHastaneler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHastaneler.Location = new System.Drawing.Point(265, 105);
            this.dgvHastaneler.MultiSelect = false;
            this.dgvHastaneler.Name = "dgvHastaneler";
            this.dgvHastaneler.ReadOnly = true;
            this.dgvHastaneler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHastaneler.Size = new System.Drawing.Size(480, 435);
            this.dgvHastaneler.TabIndex = 9;
            this.dgvHastaneler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHastaneler_CellClick);
            // 
            // txtArama
            // 
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtArama.Location = new System.Drawing.Point(265, 68);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(240, 25);
            this.txtArama.TabIndex = 10;
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAra.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(515, 65);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(100, 30);
            this.btnAra.TabIndex = 11;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnListele
            // 
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(625, 65);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(120, 30);
            this.btnListele.TabIndex = 12;
            this.btnListele.Text = "Yenile / Listele";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // HastaneControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.dgvHastaneler);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtHastaneAdresi);
            this.Controls.Add(this.lblHastaneAdresi);
            this.Controls.Add(this.txtHastaneNumarasi);
            this.Controls.Add(this.lblHastaneNumarasi);
            this.Controls.Add(this.txtHastaneIlce);
            this.Controls.Add(this.lblHastaneIlce);
            this.Controls.Add(this.txtHastaneAdi);
            this.Controls.Add(this.lblHastaneAdi);
            this.Controls.Add(this.lblSeciliID);
            this.Controls.Add(this.pnlTop);
            this.Name = "HastaneControl";
            this.Size = new System.Drawing.Size(764, 561);
            this.Load += new System.EventHandler(this.HastaneControl_Load);
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastaneler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSeciliID;
        private System.Windows.Forms.Label lblHastaneAdi;
        private System.Windows.Forms.TextBox txtHastaneAdi;
        private System.Windows.Forms.Label lblHastaneIlce;
        private System.Windows.Forms.TextBox txtHastaneIlce;
        private System.Windows.Forms.Label lblHastaneNumarasi;
        private System.Windows.Forms.TextBox txtHastaneNumarasi;
        private System.Windows.Forms.Label lblHastaneAdresi;
        private System.Windows.Forms.TextBox txtHastaneAdresi;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvHastaneler;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnListele;
    }
}
