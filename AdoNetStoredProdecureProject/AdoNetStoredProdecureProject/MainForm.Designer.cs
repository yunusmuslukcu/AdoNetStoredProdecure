namespace AdoNetStoredProdecureProject
{
    partial class MainForm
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnDoktorlar = new System.Windows.Forms.Button();
            this.btnPoliklinikler = new System.Windows.Forms.Button();
            this.btnHastaneler = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnRaporlar);
            this.pnlSidebar.Controls.Add(this.btnDoktorlar);
            this.pnlSidebar.Controls.Add(this.btnPoliklinikler);
            this.pnlSidebar.Controls.Add(this.btnHastaneler);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 561);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 511);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(220, 50);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Güvenli Çıkış";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnDoktorlar
            // 
            this.btnDoktorlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnDoktorlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoktorlar.FlatAppearance.BorderSize = 0;
            this.btnDoktorlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoktorlar.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDoktorlar.ForeColor = System.Drawing.Color.White;
            this.btnDoktorlar.Location = new System.Drawing.Point(0, 220);
            this.btnDoktorlar.Name = "btnDoktorlar";
            this.btnDoktorlar.Size = new System.Drawing.Size(220, 50);
            this.btnDoktorlar.TabIndex = 3;
            this.btnDoktorlar.Text = "  2. Doktorlar";
            this.btnDoktorlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoktorlar.UseVisualStyleBackColor = false;
            this.btnDoktorlar.Click += new System.EventHandler(this.btnDoktorlar_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnRaporlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRaporlar.ForeColor = System.Drawing.Color.White;
            this.btnRaporlar.Location = new System.Drawing.Point(0, 280);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(220, 50);
            this.btnRaporlar.TabIndex = 5;
            this.btnRaporlar.Text = "  4. Raporlar";
            this.btnRaporlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRaporlar.UseVisualStyleBackColor = false;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnPoliklinikler
            // 
            this.btnPoliklinikler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnPoliklinikler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPoliklinikler.FlatAppearance.BorderSize = 0;
            this.btnPoliklinikler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoliklinikler.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPoliklinikler.ForeColor = System.Drawing.Color.White;
            this.btnPoliklinikler.Location = new System.Drawing.Point(0, 160);
            this.btnPoliklinikler.Name = "btnPoliklinikler";
            this.btnPoliklinikler.Size = new System.Drawing.Size(220, 50);
            this.btnPoliklinikler.TabIndex = 2;
            this.btnPoliklinikler.Text = "  3. Poliklinikler";
            this.btnPoliklinikler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPoliklinikler.UseVisualStyleBackColor = false;
            this.btnPoliklinikler.Click += new System.EventHandler(this.btnPoliklinikler_Click);
            // 
            // btnHastaneler
            // 
            this.btnHastaneler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnHastaneler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHastaneler.FlatAppearance.BorderSize = 0;
            this.btnHastaneler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaneler.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHastaneler.ForeColor = System.Drawing.Color.White;
            this.btnHastaneler.Location = new System.Drawing.Point(0, 100);
            this.btnHastaneler.Name = "btnHastaneler";
            this.btnHastaneler.Size = new System.Drawing.Size(220, 50);
            this.btnHastaneler.TabIndex = 1;
            this.btnHastaneler.Text = "  1. Hastaneler";
            this.btnHastaneler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHastaneler.UseVisualStyleBackColor = false;
            this.btnHastaneler.Click += new System.EventHandler(this.btnHastaneler_Click);
            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(220, 80);
            this.lblLogo.Text = "HASTANE YÖNETİM SİSTEMİ";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(764, 561);
            this.pnlMain.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hastane Yönetim Paneli";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnHastaneler;
        private System.Windows.Forms.Button btnPoliklinikler;
        private System.Windows.Forms.Button btnDoktorlar;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlMain;
    }
}
