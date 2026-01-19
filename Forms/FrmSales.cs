using StockSalesApp.Data;
using StockSalesApp.Models;
using StockSalesApp.Services;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace StockSalesApp.Forms
{
    public partial class FrmSales : Form
    {
        private readonly ProductsData _products = new ProductsData();
        private readonly SalesService _sales = new SalesService();
        private BindingList<CartItem> _cart = new BindingList<CartItem>();

        public FrmSales()
        {
            InitializeComponent();

            // Küçük UX: Qty alanındayken Enter -> Sepete Ekle
            this.KeyPreview = true;
            this.KeyDown += FrmSales_KeyDown;
        }

        private void FrmSales_Load(object sender, EventArgs e)
        {
            // NumericUpDown limitleri (OutOfRange hatalarını engeller)
            nudUnitPrice.DecimalPlaces = 2;
            nudUnitPrice.Minimum = 0;
            nudUnitPrice.Maximum = 100000000; // 100 milyon

            nudQty.DecimalPlaces = 0;
            nudQty.Minimum = 0;
            nudQty.Maximum = 1000000; // varsayılan üst limit (ürün seçilince stokla güncellenecek)

            ReloadProductsCombo();

            dgvCart.AutoGenerateColumns = true;
            dgvCart.DataSource = _cart;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.RowHeadersVisible = false;

            SetupCartGridColumns();

            nudQty.Value = 0;
            UpdateTotal();

            // İlk açılışta seçili ürüne göre alanları doldur
            SafeUpdateSelectedProductUI();
        }

        private void ReloadProductsCombo()
        {
            cmbProducts.DisplayMember = "ProductName";
            cmbProducts.ValueMember = "ProductId";
            cmbProducts.DataSource = _products.GetActiveForCombo();
        }

        private void SetupCartGridColumns()
        {
            // BindingList ile AutoGenerateColumns true olduğu için kolonlar oluşur.
            // Bu metodu DataSource bağlandıktan sonra çağırıyoruz.
            if (dgvCart.Columns.Count == 0) return;

            if (dgvCart.Columns.Contains("ProductId"))
                dgvCart.Columns["ProductId"].Visible = false;

            if (dgvCart.Columns.Contains("ProductName"))
            {
                dgvCart.Columns["ProductName"].HeaderText = "Ürün";
                dgvCart.Columns["ProductName"].FillWeight = 45;
            }

            if (dgvCart.Columns.Contains("Quantity"))
            {
                dgvCart.Columns["Quantity"].HeaderText = "Miktar";
                dgvCart.Columns["Quantity"].DefaultCellStyle.Format = "0.###";
                dgvCart.Columns["Quantity"].FillWeight = 15;
            }

            if (dgvCart.Columns.Contains("UnitPrice"))
            {
                dgvCart.Columns["UnitPrice"].HeaderText = "Birim Fiyat";
                dgvCart.Columns["UnitPrice"].DefaultCellStyle.Format = "0.00 ₺";
                dgvCart.Columns["UnitPrice"].FillWeight = 20;
            }

            if (dgvCart.Columns.Contains("LineTotal"))
            {
                dgvCart.Columns["LineTotal"].HeaderText = "Tutar";
                dgvCart.Columns["LineTotal"].DefaultCellStyle.Format = "0.00 ₺";
                dgvCart.Columns["LineTotal"].FillWeight = 20;
            }
        }

        private void cmbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            SafeUpdateSelectedProductUI();
        }

        private void SafeUpdateSelectedProductUI()
        {
            try
            {
                if (cmbProducts.SelectedValue == null) return;

                if (!int.TryParse(cmbProducts.SelectedValue.ToString(), out int pid))
                    return;

                var row = _products.GetById(pid);
                if (row == null) return;

                // Fiyatı doldur
                var price = Convert.ToDecimal(row["SalePrice"]);
                if (price < nudUnitPrice.Minimum) price = nudUnitPrice.Minimum;
                if (price > nudUnitPrice.Maximum) price = nudUnitPrice.Maximum;
                nudUnitPrice.Value = price;

                // Stok kontrol
                var stock = Convert.ToDecimal(row["StockQty"]);
                if (stock < 0) stock = 0;

                nudQty.Maximum = stock;
                if (stock == 0)
                {
                    nudQty.Value = 0;
                    btnAddToCart.Enabled = false;
                    // Dolu his: kullanıcıya net bilgi
                    lblTotal.Text = lblTotal.Text; // dokunma; sadece UI stabil kalsın
                }
                else
                {
                    btnAddToCart.Enabled = true;
                    if (nudQty.Value <= 0) nudQty.Value = 1;
                    if (nudQty.Value > stock) nudQty.Value = stock;
                }
            }
            catch
            {
                // Combo ilk binding sırasında geçici hataları yutuyoruz
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedValue == null) return;
            if (nudQty.Value <= 0) { MessageBox.Show("Miktar 0 olamaz."); return; }
            if (nudUnitPrice.Value <= 0) { MessageBox.Show("Birim fiyat 0 olamaz."); return; }

            int pid = Convert.ToInt32(cmbProducts.SelectedValue);
            string pname = ((DataRowView)cmbProducts.SelectedItem)["ProductName"].ToString();

            // UI tarafında stok kontrol (ek güvenlik)
            var row = _products.GetById(pid);
            if (row == null) { MessageBox.Show("Ürün bulunamadı veya pasif."); return; }

            var stock = Convert.ToDecimal(row["StockQty"]);
            var qtyToAdd = nudQty.Value;

            // Sepette aynı ürün varsa toplam adedi stokla kıyasla
            var existing = _cart.FirstOrDefault(x => x.ProductId == pid);
            var currentInCart = existing?.Quantity ?? 0m;

            if (currentInCart + qtyToAdd > stock)
            {
                MessageBox.Show($"Stok yetersiz. Mevcut stok: {stock:0.###}");
                return;
            }

            if (existing != null)
            {
                existing.Quantity += qtyToAdd;
                dgvCart.Refresh();
            }
            else
            {
                _cart.Add(new CartItem
                {
                    ProductId = pid,
                    ProductName = pname,
                    Quantity = qtyToAdd,
                    UnitPrice = nudUnitPrice.Value
                });
            }

            SetupCartGridColumns(); // kolon formatları garanti

            // Default qty
            nudQty.Value = (nudQty.Maximum >= 1) ? 1 : 0;
            UpdateTotal();
        }

        private void btnRemoveLine_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;
            var item = dgvCart.CurrentRow.DataBoundItem as CartItem;
            if (item == null) return;

            _cart.Remove(item);
            UpdateTotal();
        }

        private void btnSaveSale_Click(object sender, EventArgs e)
        {
            if (_cart == null || _cart.Count == 0)
            {
                MessageBox.Show("Sepet boş. Önce ürün ekleyin.");
                return;
            }

            try
            {
                int saleId = _sales.CreateSale(_cart.ToList());
                MessageBox.Show($"Satış kaydedildi. SaleId={saleId}");

                _cart.Clear();
                UpdateTotal();

                // Satış sonrası: ürün listesini/stoğu yenile
                int? selectedPid = null;
                if (cmbProducts.SelectedValue != null && int.TryParse(cmbProducts.SelectedValue.ToString(), out int pid))
                    selectedPid = pid;

                ReloadProductsCombo();

                // Aynı ürünü yeniden seçip stok/fiyat güncelle
                if (selectedPid.HasValue)
                    cmbProducts.SelectedValue = selectedPid.Value;

                SafeUpdateSelectedProductUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateTotal()
        {
            decimal total = _cart.Sum(x => x.LineTotal);
            lblTotal.Text = $"Toplam: {total:0.00} ₺";
        }

        private void FrmSales_KeyDown(object sender, KeyEventArgs e)
        {
            // Qty alanındayken Enter -> Sepete ekle
            if (e.KeyCode == Keys.Enter)
            {
                if (ActiveControl == nudQty || ActiveControl == nudUnitPrice || ActiveControl == cmbProducts)
                {
                    btnAddToCart.PerformClick();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }

            // Delete -> satırı kaldır
            if (e.KeyCode == Keys.Delete)
            {
                if (dgvCart.Focused || ActiveControl == dgvCart)
                {
                    btnRemoveLine.PerformClick();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }
        }

        private void nudUnitPrice_ValueChanged(object sender, EventArgs e)
        {
            // İstersen burada seçili ürüne göre anlık "tutar" ön izlemesi vs ekleriz.
        }
    }
}
