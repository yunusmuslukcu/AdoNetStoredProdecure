using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AdoNetStoredProdecureProject
{
    public partial class PoliklinikControl : UserControl
    {
        private int selectedPoliklinikID = 0;

        public PoliklinikControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            lblSeciliID.BackColor = System.Drawing.Color.Transparent;
            lblPoliklinikAdi.BackColor = System.Drawing.Color.Transparent;
            lblBolumler.BackColor = System.Drawing.Color.Transparent;
            lblHastane.BackColor = System.Drawing.Color.Transparent;
            UIHelper.SetSafeBackground(this);
        }

        private void PoliklinikControl_Load(object sender, EventArgs e)
        {
            HastaneleriYukle();
            Listele();
        }

        private void HastaneleriYukle()
        {
            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_HastaneListele", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbHastaneler.DataSource = dt;
            cmbHastaneler.DisplayMember = "HastaneAdi";
            cmbHastaneler.ValueMember = "HastaneID";
            cmbHastaneler.SelectedIndex = -1;
        }

        private void Listele()
        {
            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_PoliklinikListele", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvPoliklinikler.DataSource = dt;

            if (dgvPoliklinikler.Columns.Count > 0)
            {
                dgvPoliklinikler.Columns["PoliklinikID"].HeaderText = "ID";
                dgvPoliklinikler.Columns["PoliklinikAdi"].HeaderText = "Poliklinik Adı";
                dgvPoliklinikler.Columns["PoliklinikIcerdigiBolumler"].HeaderText = "Bölümler";
                dgvPoliklinikler.Columns["HastaneID"].Visible = false;
                dgvPoliklinikler.Columns["HastaneAdi"].HeaderText = "Bağlı Olduğu Hastane";
                dgvPoliklinikler.Columns["PoliklinikIcerdigiBolumler"].Width = 150;
                dgvPoliklinikler.Columns["HastaneAdi"].Width = 150;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string adi = txtPoliklinikAdi.Text.Trim();
            string bolumler = txtBolumler.Text.Trim();

            if (cmbHastaneler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bağlı olduğu hastaneyi seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hastaneID = Convert.ToInt32(cmbHastaneler.SelectedValue);

            if (adi == "" || bolumler == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_PoliklinikEkle", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PoliklinikAdi", adi);
            cmd.Parameters.AddWithValue("@PoliklinikIcerdigiBolumler", bolumler);
            cmd.Parameters.AddWithValue("@HastaneID", hastaneID);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Poliklinik başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (selectedPoliklinikID == 0)
            {
                MessageBox.Show("Lütfen güncellenecek bir poliklinik seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string adi = txtPoliklinikAdi.Text.Trim();
            string bolumler = txtBolumler.Text.Trim();

            if (cmbHastaneler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bağlı olduğu hastaneyi seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hastaneID = Convert.ToInt32(cmbHastaneler.SelectedValue);

            if (adi == "" || bolumler == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection conn = DatabaseHelper.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_PoliklinikGuncelle", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PoliklinikID", selectedPoliklinikID);
            cmd.Parameters.AddWithValue("@PoliklinikAdi", adi);
            cmd.Parameters.AddWithValue("@PoliklinikIcerdigiBolumler", bolumler);
            cmd.Parameters.AddWithValue("@HastaneID", hastaneID);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Poliklinik başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (selectedPoliklinikID == 0)
            {
                MessageBox.Show("Lütfen silinecek bir poliklinik seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bu poliklinigi silmek istediğinize emin misiniz? (Polikliniğe bağlı tüm doktorlar da silinecektir!)", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SqlConnection conn = DatabaseHelper.GetConnection();
                SqlCommand cmd = new SqlCommand("sp_PoliklinikSil", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PoliklinikID", selectedPoliklinikID);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Poliklinik başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            selectedPoliklinikID = 0;
            lblSeciliID.Text = "Seçili ID: Yok";
            txtPoliklinikAdi.Clear();
            txtBolumler.Clear();
            cmbHastaneler.SelectedIndex = -1;
        }

        private void dgvPoliklinikler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPoliklinikler.Rows[e.RowIndex];
                selectedPoliklinikID = Convert.ToInt32(row.Cells["PoliklinikID"].Value);
                lblSeciliID.Text = "Seçili ID: " + selectedPoliklinikID;
                txtPoliklinikAdi.Text = row.Cells["PoliklinikAdi"].Value.ToString();
                txtBolumler.Text = row.Cells["PoliklinikIcerdigiBolumler"].Value.ToString();
                
                if (row.Cells["HastaneID"].Value != DBNull.Value)
                {
                    cmbHastaneler.SelectedValue = Convert.ToInt32(row.Cells["HastaneID"].Value);
                }
                else
                {
                    cmbHastaneler.SelectedIndex = -1;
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
            SqlCommand cmd = new SqlCommand("sp_PoliklinikAra", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AramaTerimi", aramaTerimi);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvPoliklinikler.DataSource = dt;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            txtArama.Clear();
            Listele();
        }
    }
}
