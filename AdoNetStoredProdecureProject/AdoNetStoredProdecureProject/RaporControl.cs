using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AdoNetStoredProdecureProject
{
    public partial class RaporControl : UserControl
    {
        public RaporControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            
            lblSeciliRapor.BackColor = System.Drawing.Color.Transparent;
            lblCardValue.BackColor = System.Drawing.Color.Transparent;
            lblCardDesc.BackColor = System.Drawing.Color.Transparent;
            UIHelper.SetSafeBackground(this);

            
            pnlCard.Visible = false;
            dgvRaporResult.Visible = false;
        }

        private void RaporControl_Load(object sender, EventArgs e)
        {
            lblSeciliRapor.Text = "Lütfen sol menüden görüntülemek istediğiniz raporu seçiniz.";
        }

        
        private void GosterTekDeger(string sql, string raporAdi, string aciklama)
        {
            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();
            object result = cmd.ExecuteScalar();
            conn.Close();
            
            string deger = result != null ? result.ToString() : "0";

            double sayi = Convert.ToDouble(deger);
            deger = sayi.ToString("N1"); 
            if (deger.EndsWith(",0") || deger.EndsWith(".0"))
            {
                deger = sayi.ToString("N0"); 
            }

            lblSeciliRapor.Text = raporAdi;
            lblCardValue.Text = deger;
            lblCardDesc.Text = aciklama;

            pnlCard.Visible = true;
            dgvRaporResult.Visible = false;
        }

        
        private void GosterTablo(string sql, string raporAdi)
        {
            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand(sql, conn);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            lblSeciliRapor.Text = raporAdi;
            dgvRaporResult.DataSource = dt;

            dgvRaporResult.AutoResizeColumns();

            pnlCard.Visible = false;
            dgvRaporResult.Visible = true;
        }

        // 1) Toplam Hastane Sayısı
        private void btnToplamHastane_Click(object sender, EventArgs e)
        {
            string sql = "SELECT COUNT(*) FROM Hastaneler";
            GosterTekDeger(sql, "Toplam Hastane Sayısı Raporu", "Sistemde Kayıtlı Toplam Hastane Sayısı");
        }

        // 2) Toplam Doktor Sayısı
        private void btnToplamDoktor_Click(object sender, EventArgs e)
        {
            string sql = "SELECT COUNT(*) FROM Doktorlar";
            GosterTekDeger(sql, "Toplam Doktor Sayısı Raporu", "Sistemde Kayıtlı Aktif Doktor Sayısı");
        }

        // 3) Toplam Poliklinik Sayısı
        private void btnToplamPoliklinik_Click(object sender, EventArgs e)
        {
            string sql = "SELECT COUNT(*) FROM Poliklinikler";
            GosterTekDeger(sql, "Toplam Poliklinik Sayısı Raporu", "Sistemde Kayıtlı Poliklinik Sayısı");
        }

        // 4) Kayıtlı Kullanıcı Sayısı
        private void btnKullaniciSayisi_Click(object sender, EventArgs e)
        {
            string sql = "SELECT COUNT(*) FROM Kullanicilar";
            GosterTekDeger(sql, "Sistem Kayıtlı Kullanıcı Raporu", "Uygulamaya Kayıtlı Toplam Kullanıcı Sayısı");
        }

        // 5) Hastaneleri DESC (Z-A) Sıralama
        private void btnHastaneSirala_Click(object sender, EventArgs e)
        {
            string sql = "SELECT HastaneID AS [ID], HastaneAdi AS [Hastane Adı], HastaneIlce AS [İlçe], HastaneNumarasi AS [Telefon], HastaneAdresi AS [Adres] FROM Hastaneler ORDER BY HastaneAdi DESC";
            GosterTablo(sql, "Hastaneler (Z-A Alfabetik Sıralı)");
        }

        // 6) Doktorları DESC (Z-A) Sıralama
        private void btnDoktorSirala_Click(object sender, EventArgs e)
        {
            string sql = "SELECT DoktorID AS [ID], DoktorAdi AS [Doktor Adı], DoktorYasi AS [Yaş], DoktorCinsiyeti AS [Cinsiyet], DoktorUzmanlikAlani AS [Uzmanlık Alanı] FROM Doktorlar ORDER BY DoktorAdi DESC";
            GosterTablo(sql, "Doktorlar (Z-A Alfabetik Sıralı)");
        }

        // 7) Poliklinikleri DESC (Z-A) Sıralama
        private void btnPoliklinikSirala_Click(object sender, EventArgs e)
        {
            string sql = "SELECT PoliklinikID AS [ID], PoliklinikAdi AS [Poliklinik Adı], PoliklinikIcerdigiBolumler AS [İçerdiği Bölümler] FROM Poliklinikler ORDER BY PoliklinikAdi DESC";
            GosterTablo(sql, "Poliklinikler (Z-A Alfabetik Sıralı)");
        }

        // 8) Hastane & Doktorlar Group By
        private void btnGroupBy_Click(object sender, EventArgs e)
        {
            // Hastane bazında kaç doktor çalıştığını gösteren GROUP BY sorgusu
            string sql = @"SELECT h.HastaneAdi AS [Hastane Adı], COUNT(d.DoktorID) AS [Toplam Doktor Sayısı]
                           FROM Hastaneler h
                           LEFT JOIN Poliklinikler p ON h.HastaneID = p.HastaneID
                           LEFT JOIN Doktorlar d ON p.PoliklinikID = d.PoliklinikID
                           GROUP BY h.HastaneAdi";
            GosterTablo(sql, "Hastanelere Göre Doktor Dağılımı (Group By Sorgusu)");
        }

        // 9) Doktor & Poliklinik BETWEEN
        private void btnBetween_Click(object sender, EventArgs e)
        {
            // Yaşı 30 ile 45 arasında olan doktorları ve polikliniklerini listeleyen BETWEEN sorgusu
            string sql = @"SELECT d.DoktorAdi AS [Doktor Adı], d.DoktorYasi AS [Yaş], d.DoktorUzmanlikAlani AS [Uzmanlık], p.PoliklinikAdi AS [Poliklinik Adı]
                           FROM Doktorlar d
                           INNER JOIN Poliklinikler p ON d.PoliklinikID = p.PoliklinikID
                           WHERE d.DoktorYasi BETWEEN 30 AND 45";
            GosterTablo(sql, "30-45 Yaş Arasındaki Doktorlar (Between Sorgusu)");
        }

        // 10) Ortalama Doktor Yaşı
        private void btnOrtalamaYas_Click(object sender, EventArgs e)
        {
            string sql = "SELECT AVG(CAST(DoktorYasi AS FLOAT)) FROM Doktorlar";
            GosterTekDeger(sql, "Ortalama Doktor Yaşı Raporu", "Sistemdeki Doktorların Yaş Ortalaması");
        }
    }
}
