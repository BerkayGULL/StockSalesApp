using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using StockSalesApp.Data;

namespace StockSalesApp.Forms
{
    public partial class FrmReports : Form
    {
        private readonly SalesChartData _chartData = new SalesChartData();

        public FrmReports()
        {
            InitializeComponent();

            // Designer event bozulsa bile garanti çalışsın:
            this.Load += FrmReports_Load;
            this.Shown += FrmReports_Shown;

            // ComboBox event garanti:
            cmbChartRange.SelectedIndexChanged += cmbChartRange_SelectedIndexChanged;
        }

        private void FrmReports_Load(object sender, EventArgs e)
        {
            InitChart();

            cmbChartRange.Items.Clear();
            cmbChartRange.Items.Add("Günlük (Son 30 gün)");
            cmbChartRange.Items.Add("Haftalık (Son 12 hafta)");
            cmbChartRange.Items.Add("Aylık (Son 12 ay)");

            // SelectedIndexChanged tetiklenince LoadChartSafe çalışsın diye önce event bağlı,
            // sonra index veriyoruz:
            cmbChartRange.SelectedIndex = 0;

            LoadChartSafe();
        }

        private void FrmReports_Shown(object sender, EventArgs e)
        {
            // Bazı durumlarda Chart, Load'da tam çizilmeden önce Shown’da daha stabil olur
            LoadChartSafe();
        }

        private void cmbChartRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartSafe();
        }

        private void LoadChartSafe()
        {
            try
            {
                LoadChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Grafik yüklenemedi: " + ex.Message);
            }
        }
        private string GetPeriodName()
        {
            switch (cmbChartRange.SelectedIndex)
            {
                case 0: return "Gün";
                case 1: return "Hafta";
                case 2: return "Ay";
                default: return "Dönem";
            }
        }

        private string FormatPeriod(DateTime dt)
        {
            switch (cmbChartRange.SelectedIndex)
            {
                case 2: // Aylık
                    return dt.ToString("MM.yyyy");
                case 1: // Haftalık
                        // Haftalıkta Period neyi temsil ediyor bilmiyoruz; genelde hafta başlangıcı gelir.
                        // En azından tarih gösterelim:
                    return dt.ToString("dd.MM.yyyy");
                default: // Günlük
                    return dt.ToString("dd.MM.yyyy");
            }
        }

        private void SetSummaryLabels(decimal sum, decimal avg, decimal max, DateTime? maxPeriod, int count)
        {
            // Aralık metni (gün/hafta/ay)
            string periodName = GetPeriodName();

            // Tarih formatı seçilen aralığa göre değişsin
            string maxPeriodText = maxPeriod.HasValue ? FormatPeriod(maxPeriod.Value) : "-";

            // Para formatı
            string sumText = $"{sum:0.00} ₺";
            string avgText = $"{avg:0.00} ₺";
            string maxText = $"{max:0.00} ₺";

            // === BURADA SENİN LABEL İSİMLERİN OLMALI ===
            // Örnek:
            lblKpiTotal.Text = $"Toplam ({periodName}): {sumText}";
            lblKpiAvg.Text = $"Ortalama ({periodName}): {avgText}";
            lblKpiBest.Text = $"En Yüksek ({periodName}): {maxText} ({maxPeriodText})";
            lblKpiCount.Text = $"Kayıt: {count}";
        }


        private void InitChart()
        {
            chartSales.Series.Clear();
            chartSales.ChartAreas.Clear();
            chartSales.Titles.Clear();

            ChartArea area = new ChartArea("Main");
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;

            chartSales.ChartAreas.Add(area);

            Series series = new Series("Satış Toplamı");
            series.ChartType = SeriesChartType.Column;
            series.XValueType = ChartValueType.DateTime;
            series.IsValueShownAsLabel = true;

            chartSales.Series.Add(series);
            chartSales.Titles.Add("Geçmiş Satış Değerlendirmesi");
        }
        private void UpdateSummaryLabels(DataTable dt)
        {
            // dt boşsa KPI’ları sıfırla
            if (dt == null || dt.Rows.Count == 0)
            {
                SetSummaryLabels(0m, 0m, 0m, null, 0);
                return;
            }

            decimal sum = 0m;
            decimal max = decimal.MinValue;
            DateTime? maxPeriod = null;

            foreach (DataRow r in dt.Rows)
            {
                decimal total = Convert.ToDecimal(r["Total"]);
                DateTime period = Convert.ToDateTime(r["Period"]);

                sum += total;

                if (total > max)
                {
                    max = total;
                    maxPeriod = period;
                }
            }

            int count = dt.Rows.Count;
            decimal avg = count > 0 ? sum / count : 0m;

            SetSummaryLabels(sum, avg, max < 0 ? 0m : max, maxPeriod, count);
        }


        private void LoadChart()
        {
            DataTable dt;

            switch (cmbChartRange.SelectedIndex)
            {
                case 0: // Günlük
                    dt = _chartData.DailyLastDays(30);
                    break;

                case 1: // Haftalık
                    dt = _chartData.WeeklyLastWeeks(12);
                    break;

                case 2: // Aylık
                    dt = _chartData.MonthlyLastMonths(12);
                    break;

                default:
                    dt = _chartData.DailyLastDays(30);
                    break;
            }

            BindChart(dt);
            UpdateSummaryLabels(dt);   // <<< EKLENDİ
        }


        private void BindChart(DataTable dt)
        {
            if (chartSales.Series.Count == 0)
                throw new Exception("chartSales üzerinde Series bulunamadı. InitChart çalışıyor mu?");

            Series s = chartSales.Series[0];
            s.Points.Clear();

            // Veri yoksa kullanıcı görsün
            if (dt == null || dt.Rows.Count == 0)
            {
                lblKpiTotal.Text = "Toplam: Veri yok";
                lblKpiAvg.Text = "Ortalama: Veri yok";
                lblKpiBest.Text = "En Yüksek: Veri yok";
                lblKpiCount.Text = "Kayıt: 0";
                return;
            }


            foreach (DataRow r in dt.Rows)
            {
                DateTime period = Convert.ToDateTime(r["Period"]);
                decimal total = Convert.ToDecimal(r["Total"]);

                int idx = s.Points.AddXY(period, total);

                if (cmbChartRange.SelectedIndex == 2)
                    s.Points[idx].AxisLabel = period.ToString("MM.yyyy");
                else
                    s.Points[idx].AxisLabel = period.ToString("dd.MM");
            }
        }
    }
}
