using System;
using System.Windows.Forms;

namespace StockSalesApp
{
    public partial class FrmMain : Form
    {
        private Form _activeForm;   // panel içindeki aktif sayfa

        public FrmMain()
        {
            InitializeComponent();

            // Designer event bozulsa bile garanti:
            this.Load += FrmMain_Load;
        }

        // ---------------- ORTAK GÖMME METODU ----------------
        private void OpenChildForm(Form child)
        {
            // Önceki açık sayfayı kapat
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
                _activeForm = null;
            }

            pnlContent.Controls.Clear();

            // Form'u panele göm
            _activeForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(child);
            child.Show();
            child.BringToFront();
        }

        // ---------------- AÇILIŞTA DASHBOARD ----------------
        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Açılışta panel boş kalmasın
            OpenChildForm(new Forms.FrmDashboard());
        }

        // ---------------- MENU CLICK EVENTLERİ ----------------
        private void anaSayfaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.FrmDashboard());
        }

        private void ürünlerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.FrmProducts());
        }

        private void satışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.FrmSales());
        }

        private void raporlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.FrmReports());
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ---------------- FORM KAPANIRKEN TEMİZLEME (OPSİYONEL) ----------------
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
                _activeForm = null;
            }

            base.OnFormClosed(e);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
