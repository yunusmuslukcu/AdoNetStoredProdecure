using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AdoNetStoredProdecureProject
{
    public partial class HastaneControl : UserControl
    {
        private int selectedHastaneID = 0;

        public HastaneControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            lblSeciliID.BackColor = System.Drawing.Color.Transparent;
            lblHastaneAdi.BackColor = System.Drawing.Color.Transparent;
            lblHastaneIlce.BackColor = System.Drawing.Color.Transparent;
            lblHastaneNumarasi.BackColor = System.Drawing.Color.Transparent;
            lblHastaneAdresi.BackColor = System.Drawing.Color.Transparent;
            UIHelper.SetSafeBackground(this);
        }

        private void HastaneControl_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_HastaneListele", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvHastaneler.DataSource = dt;

            if (dgvHastaneler.Columns.Count > 0)
            {
                dgvHastaneler.Columns["HastaneID"].HeaderText = "ID";
                dgvHastaneler.Columns["HastaneAdi"].HeaderText = "Hastane Adı";
                dgvHastaneler.Columns["HastaneIlce"].HeaderText = "İlçe";
                dgvHastaneler.Columns["HastaneNumarasi"].HeaderText = "Numara";
                dgvHastaneler.Columns["HastaneAdresi"].HeaderText = "Adres";
                dgvHastaneler.Columns["HastaneAdresi"].Width = 200;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string adi = txtHastaneAdi.Text.Trim();
            string ilce = txtHastaneIlce.Text.Trim();
            string numara = txtHastaneNumarasi.Text.Trim();
            string adres = txtHastaneAdresi.Text.Trim();

            if (adi == "" || ilce == "" || numara == "" || adres == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_HastaneEkle", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@HastaneAdi", adi);
            cmd.Parameters.AddWithValue("@HastaneIlce", ilce);
            cmd.Parameters.AddWithValue("@HastaneNumarasi", numara);
            cmd.Parameters.AddWithValue("@HastaneAdresi", adres);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Hastane başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (selectedHastaneID == 0)
            {
                MessageBox.Show("Lütfen güncellenecek bir hastane seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string adi = txtHastaneAdi.Text.Trim();
            string ilce = txtHastaneIlce.Text.Trim();
            string numara = txtHastaneNumarasi.Text.Trim();
            string adres = txtHastaneAdresi.Text.Trim();

            if (adi == "" || ilce == "" || numara == "" || adres == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_HastaneGuncelle", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@HastaneID", selectedHastaneID);
            cmd.Parameters.AddWithValue("@HastaneAdi", adi);
            cmd.Parameters.AddWithValue("@HastaneIlce", ilce);
            cmd.Parameters.AddWithValue("@HastaneNumarasi", numara);
            cmd.Parameters.AddWithValue("@HastaneAdresi", adres);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Hastane başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (selectedHastaneID == 0)
            {
                MessageBox.Show("Lütfen silinecek bir hastane seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bu hastaneyi silmek istediğinize emin misiniz? (Hastaneye bağlı tüm poliklinik ve doktorlar da silinecektir!)", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SqlConnection conn = DatabaseHelper.GetConnection();
                SqlCommand cmd = new SqlCommand("sp_HastaneSil", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HastaneID", selectedHastaneID);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Hastane başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            selectedHastaneID = 0;
            lblSeciliID.Text = "Seçili ID: Yok";
            txtHastaneAdi.Clear();
            txtHastaneIlce.Clear();
            txtHastaneNumarasi.Clear();
            txtHastaneAdresi.Clear();
        }

        private void dgvHastaneler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHastaneler.Rows[e.RowIndex];
                selectedHastaneID = Convert.ToInt32(row.Cells["HastaneID"].Value);
                lblSeciliID.Text = "Seçili ID: " + selectedHastaneID;
                txtHastaneAdi.Text = row.Cells["HastaneAdi"].Value.ToString();
                txtHastaneIlce.Text = row.Cells["HastaneIlce"].Value.ToString();
                txtHastaneNumarasi.Text = row.Cells["HastaneNumarasi"].Value.ToString();
                txtHastaneAdresi.Text = row.Cells["HastaneAdresi"].Value.ToString();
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
            SqlCommand cmd = new SqlCommand("sp_HastaneAra", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AramaTerimi", aramaTerimi);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvHastaneler.DataSource = dt;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            txtArama.Clear();
            Listele();
        }
    }
}
