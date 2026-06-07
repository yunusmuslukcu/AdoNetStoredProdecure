using System;
using System.Windows.Forms;

namespace AdoNetStoredProdecureProject
{
    public partial class MainForm : Form
    {
        private HastaneControl _hastaneControl;
        private PoliklinikControl _poliklinikControl;
        private DoktorControl _doktorControl;
        private RaporControl _raporControl;

        public MainForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            UIHelper.SetSafeBackground(this);

            
            _hastaneControl = new HastaneControl();
            _poliklinikControl = new PoliklinikControl();
            _doktorControl = new DoktorControl();
            _raporControl = new RaporControl();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            
            ShowControl(_hastaneControl);
        }

        private void btnHastaneler_Click(object sender, EventArgs e)
        {
            ShowControl(_hastaneControl);
        }

        private void btnPoliklinikler_Click(object sender, EventArgs e)
        {
            ShowControl(_poliklinikControl);
        }

        private void btnDoktorlar_Click(object sender, EventArgs e)
        {
            ShowControl(_doktorControl);
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            ShowControl(_raporControl);
        }

        private void ShowControl(UserControl uc)
        {
            pnlMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(uc);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
