using StockSalesApp.Data;
using System;
using System.Drawing;
using System.Windows.Forms;
using StockSalesApp.Utilities;


namespace StockSalesApp.Forms
{
    public partial class FrmDashboard : Form
    {
        private readonly DashboardData _dash = new DashboardData();

        public FrmDashboard()
        {
            InitializeComponent();
            this.Load += FrmDashboard_Load;
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            SetupGrids();

            // Kritik stok grid renklendirme event'i garanti bağlı olsun
            dgvCritical.DataBindingComplete += dgvCritical_DataBindingComplete;

            LoadDashboard();
        }

        private void SetupGrids()
        {
            dgvCritical.ReadOnly = true;
            dgvCritical.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCritical.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCritical.RowHeadersVisible = false;
            dgvCritical.AllowUserToAddRows = false;

            dgvLastSales.ReadOnly = true;
            dgvLastSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLastSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLastSales.RowHeadersVisible = false;
            dgvLastSales.AllowUserToAddRows = false;
        }

        private void LoadDashboard()
        {
            try
            {
                lblProductCount.Text = _dash.ProductCount().ToString();
                lblCriticalCount.Text = _dash.CriticalCount().ToString();
                lblTodaySales.Text = _dash.TodaySalesTotal().ToString("0.00") + " ₺";
                lblLast7Sales.Text = _dash.Last7DaysSalesTotal().ToString("0.00") + " ₺";

                dgvCritical.DataSource = _dash.CriticalStockTop(10);
                dgvLastSales.DataSource = _dash.LastSalesTop(10);

                FormatCriticalGrid();
                FormatLastSalesGrid();
            }
            catch (Exception ex)
            {
                AppLogger.LogAndShow(ex,
                    "Dashboard yüklenirken bir hata oluştu. Detaylar log dosyasına kaydedildi.",
                    "FrmDashboard - LoadDashboard");
            }
            if (_dash.CriticalCount() > 0)
            {
                lblCriticalCount.ForeColor = Color.DarkRed;
                lblCriticalCount.Font = new Font(lblCriticalCount.Font, FontStyle.Bold);
            }
            else
            {
                lblCriticalCount.ForeColor = Color.DarkGreen;
                lblCriticalCount.Font = new Font(lblCriticalCount.Font, FontStyle.Regular);
            }

        }

        private void FormatCriticalGrid()
        {
            if (dgvCritical.Columns.Count == 0) return;

            if (dgvCritical.Columns.Contains("ProductId"))
                dgvCritical.Columns["ProductId"].Visible = false;

            dgvCritical.Columns["Barcode"].HeaderText = "Barkod";
            dgvCritical.Columns["ProductName"].HeaderText = "Ürün";
            dgvCritical.Columns["StockQty"].HeaderText = "Stok";
            dgvCritical.Columns["MinStock"].HeaderText = "Min. Stok";

            dgvCritical.Columns["StockQty"].DefaultCellStyle.Format = "0.###";
            dgvCritical.Columns["MinStock"].DefaultCellStyle.Format = "0.###";
        }

        private void FormatLastSalesGrid()
        {
            if (dgvLastSales.Columns.Count == 0) return;

            dgvLastSales.Columns["SaleId"].HeaderText = "Satış No";
            dgvLastSales.Columns["SaleDate"].HeaderText = "Tarih";
            dgvLastSales.Columns["Total"].HeaderText = "Toplam";

            dgvLastSales.Columns["SaleDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            dgvLastSales.Columns["Total"].DefaultCellStyle.Format = "0.00 ₺";
        }

        private void dgvCritical_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Kolonlar yoksa çık
            if (!dgvCritical.Columns.Contains("StockQty") || !dgvCritical.Columns.Contains("MinStock"))
                return;

            foreach (DataGridViewRow row in dgvCritical.Rows)
            {
                if (row.IsNewRow) continue;

                decimal stock = SafeDec(row.Cells["StockQty"].Value);
                decimal min = SafeDec(row.Cells["MinStock"].Value);

                // Kritik stok: stok < min
                if (stock < min)
                {
                    // stok 0 ise daha belirgin
                    if (stock <= 0)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        row.DefaultCellStyle.ForeColor = Color.Maroon;
                    }

                    row.DefaultCellStyle.SelectionBackColor = Color.IndianRed;
                    row.DefaultCellStyle.SelectionForeColor = Color.White;
                }
            }
        }

        private decimal SafeDec(object val)
        {
            if (val == null || val == DBNull.Value) return 0m;
            return Convert.ToDecimal(val);
        }
    }
}
