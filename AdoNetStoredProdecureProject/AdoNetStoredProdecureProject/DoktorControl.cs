using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AdoNetStoredProdecureProject
{
    public partial class DoktorControl : UserControl
    {
        private int selectedDoktorID = 0;

        public DoktorControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            lblSeciliID.BackColor = System.Drawing.Color.Transparent;
            lblDoktorAdi.BackColor = System.Drawing.Color.Transparent;
            lblDoktorYasi.BackColor = System.Drawing.Color.Transparent;
            lblCinsiyet.BackColor = System.Drawing.Color.Transparent;
            lblUzmanlik.BackColor = System.Drawing.Color.Transparent;
            lblPoliklinik.BackColor = System.Drawing.Color.Transparent;
            UIHelper.SetSafeBackground(this);
        }

        private void DoktorControl_Load(object sender, EventArgs e)
        {
            CinsiyetYukle();
            PoliklinikleriYukle();
            Listele();
        }

        private void CinsiyetYukle()
        {
            cmbCinsiyet.Items.Clear();
            cmbCinsiyet.Items.Add("Erkek");
            cmbCinsiyet.Items.Add("Kadın");
            cmbCinsiyet.SelectedIndex = -1;
        }

        private void PoliklinikleriYukle()
        {
            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_PoliklinikListele", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbPoliklinikler.DataSource = dt;
            cmbPoliklinikler.DisplayMember = "PoliklinikAdi";
            cmbPoliklinikler.ValueMember = "PoliklinikID";
            cmbPoliklinikler.SelectedIndex = -1;
        }

        private void Listele()
        {
            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_DoktorListele", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvDoktorlar.DataSource = dt;

            if (dgvDoktorlar.Columns.Count > 0)
            {
                dgvDoktorlar.Columns["DoktorID"].HeaderText = "ID";
                dgvDoktorlar.Columns["DoktorAdi"].HeaderText = "Doktor Adı";
                dgvDoktorlar.Columns["DoktorYasi"].HeaderText = "Yaş";
                dgvDoktorlar.Columns["DoktorCinsiyeti"].HeaderText = "Cinsiyet";
                dgvDoktorlar.Columns["DoktorUzmanlikAlani"].HeaderText = "Uzmanlık";
                dgvDoktorlar.Columns["PoliklinikID"].Visible = false;
                dgvDoktorlar.Columns["PoliklinikAdi"].HeaderText = "Poliklinik";
                dgvDoktorlar.Columns["HastaneID"].Visible = false;
                dgvDoktorlar.Columns["HastaneAdi"].HeaderText = "Hastane";

                dgvDoktorlar.Columns["DoktorUzmanlikAlani"].Width = 120;
                dgvDoktorlar.Columns["PoliklinikAdi"].Width = 120;
                dgvDoktorlar.Columns["HastaneAdi"].Width = 120;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string adi = txtDoktorAdi.Text.Trim();
            string yasStr = txtDoktorYasi.Text.Trim();
            string uzmanlik = txtUzmanlik.Text.Trim();

            if (cmbCinsiyet.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen cinsiyet seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string cinsiyet = cmbCinsiyet.SelectedItem.ToString();

            if (cmbPoliklinikler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen poliklinik seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int poliklinikID = Convert.ToInt32(cmbPoliklinikler.SelectedValue);

            if (adi == "" || yasStr == "" || uzmanlik == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int yas = Convert.ToInt32(yasStr);

            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_DoktorEkle", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DoktorAdi", adi);
            cmd.Parameters.AddWithValue("@DoktorYasi", yas);
            cmd.Parameters.AddWithValue("@DoktorCinsiyeti", cinsiyet);
            cmd.Parameters.AddWithValue("@DoktorUzmanlikAlani", uzmanlik);
            cmd.Parameters.AddWithValue("@PoliklinikID", poliklinikID);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Doktor başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (selectedDoktorID == 0)
            {
                MessageBox.Show("Lütfen güncellenecek bir doktor seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string adi = txtDoktorAdi.Text.Trim();
            string yasStr = txtDoktorYasi.Text.Trim();
            string uzmanlik = txtUzmanlik.Text.Trim();

            if (cmbCinsiyet.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen cinsiyet seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string cinsiyet = cmbCinsiyet.SelectedItem.ToString();

            if (cmbPoliklinikler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen poliklinik seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int poliklinikID = Convert.ToInt32(cmbPoliklinikler.SelectedValue);

            if (adi == "" || yasStr == "" || uzmanlik == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int yas = Convert.ToInt32(yasStr);

            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_DoktorGuncelle", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DoktorID", selectedDoktorID);
            cmd.Parameters.AddWithValue("@DoktorAdi", adi);
            cmd.Parameters.AddWithValue("@DoktorYasi", yas);
            cmd.Parameters.AddWithValue("@DoktorCinsiyeti", cinsiyet);
            cmd.Parameters.AddWithValue("@DoktorUzmanlikAlani", uzmanlik);
            cmd.Parameters.AddWithValue("@PoliklinikID", poliklinikID);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Doktor başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (selectedDoktorID == 0)
            {
                MessageBox.Show("Lütfen silinecek bir doktor seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bu doktoru silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SqlConnection conn = DatabaseHelper.GetConnection();
                SqlCommand cmd = new SqlCommand("sp_DoktorSil", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DoktorID", selectedDoktorID);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Doktor başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            selectedDoktorID = 0;
            lblSeciliID.Text = "Seçili ID: Yok";
            txtDoktorAdi.Clear();
            txtDoktorYasi.Clear();
            cmbCinsiyet.SelectedIndex = -1;
            txtUzmanlik.Clear();
            cmbPoliklinikler.SelectedIndex = -1;
        }

        private void dgvDoktorlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDoktorlar.Rows[e.RowIndex];
                selectedDoktorID = Convert.ToInt32(row.Cells["DoktorID"].Value);
                lblSeciliID.Text = "Seçili ID: " + selectedDoktorID;
                txtDoktorAdi.Text = row.Cells["DoktorAdi"].Value.ToString();
                txtDoktorYasi.Text = row.Cells["DoktorYasi"].Value.ToString();
                
                string cinsiyet = row.Cells["DoktorCinsiyeti"].Value.ToString();
                if (cinsiyet == "Erkek") cmbCinsiyet.SelectedIndex = 0;
                else if (cinsiyet == "Kadın") cmbCinsiyet.SelectedIndex = 1;
                else cmbCinsiyet.SelectedIndex = -1;

                txtUzmanlik.Text = row.Cells["DoktorUzmanlikAlani"].Value.ToString();

                if (row.Cells["PoliklinikID"].Value != DBNull.Value)
                {
                    cmbPoliklinikler.SelectedValue = Convert.ToInt32(row.Cells["PoliklinikID"].Value);
                }
                else
                {
                    cmbPoliklinikler.SelectedIndex = -1;
                }
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            string aramaTerimi = txtArama.Text.Trim();
            if (aramaTerimi == "")
            {
                Listele();
                return;
            }

            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_DoktorAra", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AramaTerimi", aramaTerimi);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvDoktorlar.DataSource = dt;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            txtArama.Clear();
            Listele();
        }
    }
}
