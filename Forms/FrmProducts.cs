using StockSalesApp.Data;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using StockSalesApp.Utilities;


namespace StockSalesApp.Forms
{
    public partial class FrmProducts : Form
    {
        private readonly ProductsData _products = new ProductsData();
        private int _selectedId = 0;

        public FrmProducts()
        {
            InitializeComponent();
        }

        private void FrmProducts_Load(object sender, EventArgs e)
        {
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.AllowUserToAddRows = false;

            // Daha okunur
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            // Kritik stok renklendirme
            dgvProducts.DataBindingComplete += dgvProducts_DataBindingComplete;

            RefreshGrid();
            ClearForm();
        }

        private void RefreshGrid()
        {
            dgvProducts.DataSource = _products.GetActive(null);

            FormatProductGrid();
            dgvProducts.ClearSelection();
        }

        private void FormatProductGrid()
        {
            if (dgvProducts.Columns.Count == 0) return;

            if (dgvProducts.Columns.Contains("ProductId"))
                dgvProducts.Columns["ProductId"].Visible = false;

            if (dgvProducts.Columns.Contains("Barcode"))
                dgvProducts.Columns["Barcode"].HeaderText = "Barkod";

            if (dgvProducts.Columns.Contains("ProductName"))
                dgvProducts.Columns["ProductName"].HeaderText = "Ürün Adı";

            if (dgvProducts.Columns.Contains("Unit"))
                dgvProducts.Columns["Unit"].HeaderText = "Birim";

            if (dgvProducts.Columns.Contains("SalePrice"))
            {
                dgvProducts.Columns["SalePrice"].HeaderText = "Satış Fiyatı";
                dgvProducts.Columns["SalePrice"].DefaultCellStyle.Format = "0.00 ₺";
                dgvProducts.Columns["SalePrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvProducts.Columns.Contains("StockQty"))
            {
                dgvProducts.Columns["StockQty"].HeaderText = "Stok";
                dgvProducts.Columns["StockQty"].DefaultCellStyle.Format = "0.###";
                dgvProducts.Columns["StockQty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvProducts.Columns.Contains("MinStock"))
            {
                dgvProducts.Columns["MinStock"].HeaderText = "Min. Stok";
                dgvProducts.Columns["MinStock"].DefaultCellStyle.Format = "0.###";
                dgvProducts.Columns["MinStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        // Ürünler gridinde kritik stok renklendirme
        private void dgvProducts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (!dgvProducts.Columns.Contains("StockQty") || !dgvProducts.Columns.Contains("MinStock"))
                return;

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.IsNewRow) continue;

                decimal stock = SafeDec(row.Cells["StockQty"].Value);
                decimal min = SafeDec(row.Cells["MinStock"].Value);

                if (stock < min)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.Maroon;
                    row.DefaultCellStyle.SelectionBackColor = Color.IndianRed;
                    row.DefaultCellStyle.SelectionForeColor = Color.White;
                }
                else
                {
                    // Normal satırlar için varsayılan renklere dön
                    row.DefaultCellStyle.BackColor = dgvProducts.DefaultCellStyle.BackColor;
                    row.DefaultCellStyle.ForeColor = dgvProducts.DefaultCellStyle.ForeColor;
                }
            }
        }

        private decimal SafeDec(object val)
        {
            if (val == null || val == DBNull.Value) return 0m;
            return Convert.ToDecimal(val);
        }

        private int SelectedIdFromGrid()
        {
            if (dgvProducts.CurrentRow == null) return 0;
            object val = dgvProducts.CurrentRow.Cells["ProductId"].Value;
            if (val == null) return 0;
            return Convert.ToInt32(val);
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProducts.Rows[e.RowIndex];

            txtBarcode.Text = row.Cells["Barcode"].Value == DBNull.Value
                ? ""
                : row.Cells["Barcode"].Value.ToString();

            txtName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            txtUnit.Text = row.Cells["Unit"].Value?.ToString() ?? "Adet";

            nudPrice.Value = SafeSetNud(nudPrice, row.Cells["SalePrice"].Value);
            nudStock.Value = SafeSetNud(nudStock, row.Cells["StockQty"].Value);
            nudMinStock.Value = SafeSetNud(nudMinStock, row.Cells["MinStock"].Value);

            _selectedId = SelectedIdFromGrid();
        }

        private decimal SafeSetNud(NumericUpDown nud, object value)
        {
            decimal result = 0m;

            if (value != null && value != DBNull.Value)
                result = Convert.ToDecimal(value);

            if (result < nud.Minimum) result = nud.Minimum;
            if (result > nud.Maximum) result = nud.Maximum;

            return result;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Ürün adı boş olamaz.");
                    return;
                }

                _products.Insert(
                    string.IsNullOrWhiteSpace(txtBarcode.Text) ? null : txtBarcode.Text.Trim(),
                    txtName.Text.Trim(),
                    string.IsNullOrWhiteSpace(txtUnit.Text) ? "Adet" : txtUnit.Text.Trim(),
                    nudPrice.Value,
                    nudStock.Value,
                    nudMinStock.Value
                );

                MessageBox.Show("Ürün eklendi.");
                ClearForm();
                RefreshGrid();
            }
            catch (SqlException ex)
            {
                AppLogger.LogAndShow(ex,
                    "Veritabanı hatası oluştu. Detaylar log dosyasına kaydedildi.",
                    "FrmProducts - btnAdd_Click (SQL)");
            }
            catch (Exception ex)
            {
                AppLogger.LogAndShow(ex,
                    "Beklenmeyen bir hata oluştu. Detaylar log dosyasına kaydedildi.",
                    "FrmProducts - btnAdd_Click");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = SelectedIdFromGrid();
            if (id == 0)
            {
                MessageBox.Show("Güncellenecek ürün seç.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Ürün adı boş olamaz.");
                return;
            }

            try
            {
                _products.Update(
                    id,
                    string.IsNullOrWhiteSpace(txtBarcode.Text) ? null : txtBarcode.Text.Trim(),
                    txtName.Text.Trim(),
                    string.IsNullOrWhiteSpace(txtUnit.Text) ? "Adet" : txtUnit.Text.Trim(),
                    nudPrice.Value,
                    nudStock.Value,
                    nudMinStock.Value
                );

                MessageBox.Show("Ürün güncellendi.");
                ClearForm();
                RefreshGrid();
            }
            catch (SqlException ex)
            {
                AppLogger.LogAndShow(ex,
                    "Veritabanı hatası oluştu. Detaylar log dosyasına kaydedildi.",
                    "FrmProducts - btnUpdate_Click (SQL)");
            }
            catch (Exception ex)
            {
                AppLogger.LogAndShow(ex,
                    "Beklenmeyen bir hata oluştu. Detaylar log dosyasına kaydedildi.",
                    "FrmProducts - btnUpdate_Click");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = SelectedIdFromGrid();
            if (id == 0)
            {
                MessageBox.Show("Silinecek ürün seç.");
                return;
            }

            var confirm = MessageBox.Show(
                "Seçili ürünü kalıcı olarak silmek istiyor musun?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _products.Delete(id);
                MessageBox.Show("Ürün silindi.");

                ClearForm();
                RefreshGrid();
            }
            catch (SqlException ex)
            {
                AppLogger.LogAndShow(ex,
                    "Veritabanı hatası oluştu. Detaylar log dosyasına kaydedildi.",
                    "FrmProducts - btnDelete_Click (SQL)");
            }
            catch (Exception ex)
            {
                AppLogger.LogAndShow(ex,
                    "Beklenmeyen bir hata oluştu. Detaylar log dosyasına kaydedildi.",
                    "FrmProducts - btnDelete_Click");
            }
        }

        private void btnDeactivated_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Pasife alınacak ürün seç.");
                return;
            }

            _products.Deactivate(_selectedId);

            ClearForm();
            RefreshGrid();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            _selectedId = 0;

            txtBarcode.Clear();
            txtName.Clear();
            txtUnit.Clear();

            nudPrice.Value = 0;
            nudStock.Value = 0;
            nudMinStock.Value = 1;

            dgvProducts.ClearSelection();
        }

        private void nudPrice_ValueChanged(object sender, EventArgs e)
        {
            // Designer bağlı tutuyor olabilir; boş kalabilir.
        }
    }
}
