namespace AdoNetStoredProdecureProject
{
    partial class RaporControl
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblRaporlarHeader = new System.Windows.Forms.Label();
            this.btnToplamHastane = new System.Windows.Forms.Button();
            this.btnToplamDoktor = new System.Windows.Forms.Button();
            this.btnToplamPoliklinik = new System.Windows.Forms.Button();
            this.btnKullaniciSayisi = new System.Windows.Forms.Button();
            this.btnHastaneSirala = new System.Windows.Forms.Button();
            this.btnDoktorSirala = new System.Windows.Forms.Button();
            this.btnPoliklinikSirala = new System.Windows.Forms.Button();
            this.btnGroupBy = new System.Windows.Forms.Button();
            this.btnBetween = new System.Windows.Forms.Button();
            this.btnOrtalamaYas = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblSeciliRapor = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblCardValue = new System.Windows.Forms.Label();
            this.lblCardDesc = new System.Windows.Forms.Label();
            this.dgvRaporResult = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRaporResult)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.lblRaporlarHeader);
            this.pnlSidebar.Controls.Add(this.btnToplamHastane);
            this.pnlSidebar.Controls.Add(this.btnToplamDoktor);
            this.pnlSidebar.Controls.Add(this.btnToplamPoliklinik);
            this.pnlSidebar.Controls.Add(this.btnKullaniciSayisi);
            this.pnlSidebar.Controls.Add(this.btnHastaneSirala);
            this.pnlSidebar.Controls.Add(this.btnDoktorSirala);
            this.pnlSidebar.Controls.Add(this.btnPoliklinikSirala);
            this.pnlSidebar.Controls.Add(this.btnGroupBy);
            this.pnlSidebar.Controls.Add(this.btnBetween);
            this.pnlSidebar.Controls.Add(this.btnOrtalamaYas);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(265, 561);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblRaporlarHeader
            // 
            this.lblRaporlarHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRaporlarHeader.ForeColor = System.Drawing.Color.White;
            this.lblRaporlarHeader.Location = new System.Drawing.Point(10, 10);
            this.lblRaporlarHeader.Name = "lblRaporlarHeader";
            this.lblRaporlarHeader.Size = new System.Drawing.Size(245, 30);
            this.lblRaporlarHeader.Text = "RAPOR SEÇENEKLERİ";
            this.lblRaporlarHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnToplamHastane
            // 
            this.btnToplamHastane.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnToplamHastane.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToplamHastane.FlatAppearance.BorderSize = 0;
            this.btnToplamHastane.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToplamHastane.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnToplamHastane.ForeColor = System.Drawing.Color.White;
            this.btnToplamHastane.Location = new System.Drawing.Point(12, 50);
            this.btnToplamHastane.Name = "btnToplamHastane";
            this.btnToplamHastane.Size = new System.Drawing.Size(241, 35);
            this.btnToplamHastane.TabIndex = 1;
            this.btnToplamHastane.Text = "1. Toplam Hastane Sayısı";
            this.btnToplamHastane.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnToplamHastane.UseVisualStyleBackColor = false;
            this.btnToplamHastane.Click += new System.EventHandler(this.btnToplamHastane_Click);
            // 
            // btnToplamDoktor
            // 
            this.btnToplamDoktor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnToplamDoktor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToplamDoktor.FlatAppearance.BorderSize = 0;
            this.btnToplamDoktor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToplamDoktor.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnToplamDoktor.ForeColor = System.Drawing.Color.White;
            this.btnToplamDoktor.Location = new System.Drawing.Point(12, 95);
            this.btnToplamDoktor.Name = "btnToplamDoktor";
            this.btnToplamDoktor.Size = new System.Drawing.Size(241, 35);
            this.btnToplamDoktor.TabIndex = 2;
            this.btnToplamDoktor.Text = "2. Toplam Doktor Sayısı";
            this.btnToplamDoktor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnToplamDoktor.UseVisualStyleBackColor = false;
            this.btnToplamDoktor.Click += new System.EventHandler(this.btnToplamDoktor_Click);
            // 
            // btnToplamPoliklinik
            // 
            this.btnToplamPoliklinik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnToplamPoliklinik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToplamPoliklinik.FlatAppearance.BorderSize = 0;
            this.btnToplamPoliklinik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToplamPoliklinik.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnToplamPoliklinik.ForeColor = System.Drawing.Color.White;
            this.btnToplamPoliklinik.Location = new System.Drawing.Point(12, 140);
            this.btnToplamPoliklinik.Name = "btnToplamPoliklinik";
            this.btnToplamPoliklinik.Size = new System.Drawing.Size(241, 35);
            this.btnToplamPoliklinik.TabIndex = 3;
            this.btnToplamPoliklinik.Text = "3. Toplam Poliklinik Sayısı";
            this.btnToplamPoliklinik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnToplamPoliklinik.UseVisualStyleBackColor = false;
            this.btnToplamPoliklinik.Click += new System.EventHandler(this.btnToplamPoliklinik_Click);
            // 
            // btnKullaniciSayisi
            // 
            this.btnKullaniciSayisi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnKullaniciSayisi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKullaniciSayisi.FlatAppearance.BorderSize = 0;
            this.btnKullaniciSayisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullaniciSayisi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKullaniciSayisi.ForeColor = System.Drawing.Color.White;
            this.btnKullaniciSayisi.Location = new System.Drawing.Point(12, 185);
            this.btnKullaniciSayisi.Name = "btnKullaniciSayisi";
            this.btnKullaniciSayisi.Size = new System.Drawing.Size(241, 35);
            this.btnKullaniciSayisi.TabIndex = 4;
            this.btnKullaniciSayisi.Text = "4. Kayıtlı Kullanıcı Sayısı";
            this.btnKullaniciSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKullaniciSayisi.UseVisualStyleBackColor = false;
            this.btnKullaniciSayisi.Click += new System.EventHandler(this.btnKullaniciSayisi_Click);
            // 
            // btnHastaneSirala
            // 
            this.btnHastaneSirala.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnHastaneSirala.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHastaneSirala.FlatAppearance.BorderSize = 0;
            this.btnHastaneSirala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaneSirala.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHastaneSirala.ForeColor = System.Drawing.Color.White;
            this.btnHastaneSirala.Location = new System.Drawing.Point(12, 230);
            this.btnHastaneSirala.Name = "btnHastaneSirala";
            this.btnHastaneSirala.Size = new System.Drawing.Size(241, 35);
            this.btnHastaneSirala.TabIndex = 5;
            this.btnHastaneSirala.Text = "5. Hastaneleri Sırala (Z-A)";
            this.btnHastaneSirala.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHastaneSirala.UseVisualStyleBackColor = false;
            this.btnHastaneSirala.Click += new System.EventHandler(this.btnHastaneSirala_Click);
            // 
            // btnDoktorSirala
            // 
            this.btnDoktorSirala.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnDoktorSirala.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoktorSirala.FlatAppearance.BorderSize = 0;
            this.btnDoktorSirala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoktorSirala.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDoktorSirala.ForeColor = System.Drawing.Color.White;
            this.btnDoktorSirala.Location = new System.Drawing.Point(12, 275);
            this.btnDoktorSirala.Name = "btnDoktorSirala";
            this.btnDoktorSirala.Size = new System.Drawing.Size(241, 35);
            this.btnDoktorSirala.TabIndex = 6;
            this.btnDoktorSirala.Text = "6. Doktorları Sırala (Z-A)";
            this.btnDoktorSirala.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoktorSirala.UseVisualStyleBackColor = false;
            this.btnDoktorSirala.Click += new System.EventHandler(this.btnDoktorSirala_Click);
            // 
            // btnPoliklinikSirala
            // 
            this.btnPoliklinikSirala.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnPoliklinikSirala.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPoliklinikSirala.FlatAppearance.BorderSize = 0;
            this.btnPoliklinikSirala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoliklinikSirala.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPoliklinikSirala.ForeColor = System.Drawing.Color.White;
            this.btnPoliklinikSirala.Location = new System.Drawing.Point(12, 320);
            this.btnPoliklinikSirala.Name = "btnPoliklinikSirala";
            this.btnPoliklinikSirala.Size = new System.Drawing.Size(241, 35);
            this.btnPoliklinikSirala.TabIndex = 7;
            this.btnPoliklinikSirala.Text = "7. Poliklinikleri Sırala (Z-A)";
            this.btnPoliklinikSirala.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPoliklinikSirala.UseVisualStyleBackColor = false;
            this.btnPoliklinikSirala.Click += new System.EventHandler(this.btnPoliklinikSirala_Click);
            // 
            // btnGroupBy
            // 
            this.btnGroupBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnGroupBy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGroupBy.FlatAppearance.BorderSize = 0;
            this.btnGroupBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGroupBy.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGroupBy.ForeColor = System.Drawing.Color.White;
            this.btnGroupBy.Location = new System.Drawing.Point(12, 365);
            this.btnGroupBy.Name = "btnGroupBy";
            this.btnGroupBy.Size = new System.Drawing.Size(241, 35);
            this.btnGroupBy.TabIndex = 8;
            this.btnGroupBy.Text = "8. Hastane Doktor Dağılımı (Group)";
            this.btnGroupBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGroupBy.UseVisualStyleBackColor = false;
            this.btnGroupBy.Click += new System.EventHandler(this.btnGroupBy_Click);
            // 
            // btnBetween
            // 
            this.btnBetween.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnBetween.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBetween.FlatAppearance.BorderSize = 0;
            this.btnBetween.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBetween.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBetween.ForeColor = System.Drawing.Color.White;
            this.btnBetween.Location = new System.Drawing.Point(12, 410);
            this.btnBetween.Name = "btnBetween";
            this.btnBetween.Size = new System.Drawing.Size(241, 35);
            this.btnBetween.TabIndex = 9;
            this.btnBetween.Text = "9. 30-45 Yaş Doktorlar (Between)";
            this.btnBetween.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBetween.UseVisualStyleBackColor = false;
            this.btnBetween.Click += new System.EventHandler(this.btnBetween_Click);
            // 
            // btnOrtalamaYas
            // 
            this.btnOrtalamaYas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnOrtalamaYas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOrtalamaYas.FlatAppearance.BorderSize = 0;
            this.btnOrtalamaYas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrtalamaYas.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOrtalamaYas.ForeColor = System.Drawing.Color.White;
            this.btnOrtalamaYas.Location = new System.Drawing.Point(12, 455);
            this.btnOrtalamaYas.Name = "btnOrtalamaYas";
            this.btnOrtalamaYas.Size = new System.Drawing.Size(241, 35);
            this.btnOrtalamaYas.TabIndex = 10;
            this.btnOrtalamaYas.Text = "10. Ortalama Doktor Yaşı";
            this.btnOrtalamaYas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOrtalamaYas.UseVisualStyleBackColor = false;
            this.btnOrtalamaYas.Click += new System.EventHandler(this.btnOrtalamaYas_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(265, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(499, 50);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(0, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(499, 50);
            this.lblHeaderTitle.Text = "İstatistikler & Raporlar Ekranı";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSeciliRapor
            // 
            this.lblSeciliRapor.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeciliRapor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblSeciliRapor.Location = new System.Drawing.Point(280, 65);
            this.lblSeciliRapor.Name = "lblSeciliRapor";
            this.lblSeciliRapor.Size = new System.Drawing.Size(470, 40);
            this.lblSeciliRapor.Text = "Lütfen bir rapor seçiniz...";
            this.lblSeciliRapor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblCardValue);
            this.pnlCard.Controls.Add(this.lblCardDesc);
            this.pnlCard.Location = new System.Drawing.Point(355, 175);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(320, 200);
            this.pnlCard.TabIndex = 2;
            // 
            // lblCardValue
            // 
            this.lblCardValue.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCardValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblCardValue.Location = new System.Drawing.Point(10, 25);
            this.lblCardValue.Name = "lblCardValue";
            this.lblCardValue.Size = new System.Drawing.Size(298, 85);
            this.lblCardValue.Text = "0";
            this.lblCardValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardDesc
            // 
            this.lblCardDesc.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCardDesc.ForeColor = System.Drawing.Color.DimGray;
            this.lblCardDesc.Location = new System.Drawing.Point(10, 125);
            this.lblCardDesc.Name = "lblCardDesc";
            this.lblCardDesc.Size = new System.Drawing.Size(298, 50);
            this.lblCardDesc.Text = "Açıklama";
            this.lblCardDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvRaporResult
            // 
            this.dgvRaporResult.AllowUserToAddRows = false;
            this.dgvRaporResult.AllowUserToDeleteRows = false;
            this.dgvRaporResult.BackgroundColor = System.Drawing.Color.White;
            this.dgvRaporResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRaporResult.Location = new System.Drawing.Point(280, 115);
            this.dgvRaporResult.MultiSelect = false;
            this.dgvRaporResult.Name = "dgvRaporResult";
            this.dgvRaporResult.ReadOnly = true;
            this.dgvRaporResult.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRaporResult.Size = new System.Drawing.Size(470, 430);
            this.dgvRaporResult.TabIndex = 3;
            // 
            // RaporControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dgvRaporResult);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.lblSeciliRapor);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "RaporControl";
            this.Size = new System.Drawing.Size(764, 561);
            this.Load += new System.EventHandler(this.RaporControl_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRaporResult)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblRaporlarHeader;
        private System.Windows.Forms.Button btnToplamHastane;
        private System.Windows.Forms.Button btnToplamDoktor;
        private System.Windows.Forms.Button btnToplamPoliklinik;
        private System.Windows.Forms.Button btnKullaniciSayisi;
        private System.Windows.Forms.Button btnHastaneSirala;
        private System.Windows.Forms.Button btnDoktorSirala;
        private System.Windows.Forms.Button btnPoliklinikSirala;
        private System.Windows.Forms.Button btnGroupBy;
        private System.Windows.Forms.Button btnBetween;
        private System.Windows.Forms.Button btnOrtalamaYas;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblSeciliRapor;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblCardValue;
        private System.Windows.Forms.Label lblCardDesc;
        private System.Windows.Forms.DataGridView dgvRaporResult;
    }
}
