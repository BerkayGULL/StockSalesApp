namespace StockSalesApp.Forms
{
    partial class FrmReports
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartSales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cmbChartRange = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblKpiBest = new System.Windows.Forms.Label();
            this.lblKpiAvg = new System.Windows.Forms.Label();
            this.lblKpiCount = new System.Windows.Forms.Label();
            this.lblKpiTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartSales)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // chartSales
            // 
            chartArea1.Name = "ChartArea1";
            this.chartSales.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartSales.Legends.Add(legend1);
            this.chartSales.Location = new System.Drawing.Point(20, 97);
            this.chartSales.Name = "chartSales";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartSales.Series.Add(series1);
            this.chartSales.Size = new System.Drawing.Size(1056, 391);
            this.chartSales.TabIndex = 0;
            this.chartSales.Text = "chart1";
            // 
            // cmbChartRange
            // 
            this.cmbChartRange.FormattingEnabled = true;
            this.cmbChartRange.Items.AddRange(new object[] {
            "Günlük (Son 30 gün)",
            "Haftalık (Son 12 hafta)",
            "Aylık (Son 12 ay)"});
            this.cmbChartRange.Location = new System.Drawing.Point(900, 192);
            this.cmbChartRange.Name = "cmbChartRange";
            this.cmbChartRange.Size = new System.Drawing.Size(176, 31);
            this.cmbChartRange.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Satış Grafiği";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblKpiBest);
            this.panel1.Controls.Add(this.lblKpiAvg);
            this.panel1.Controls.Add(this.lblKpiCount);
            this.panel1.Controls.Add(this.lblKpiTotal);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(20, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1619, 71);
            this.panel1.TabIndex = 3;
            // 
            // lblKpiBest
            // 
            this.lblKpiBest.BackColor = System.Drawing.Color.White;
            this.lblKpiBest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblKpiBest.Font = new System.Drawing.Font("Segoe UI Symbol", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKpiBest.Location = new System.Drawing.Point(784, 0);
            this.lblKpiBest.Name = "lblKpiBest";
            this.lblKpiBest.Size = new System.Drawing.Size(220, 70);
            this.lblKpiBest.TabIndex = 3;
            this.lblKpiBest.Text = "EN İYİ GÜN";
            this.lblKpiBest.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKpiAvg
            // 
            this.lblKpiAvg.BackColor = System.Drawing.Color.White;
            this.lblKpiAvg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblKpiAvg.Font = new System.Drawing.Font("Segoe UI Symbol", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKpiAvg.Location = new System.Drawing.Point(542, 1);
            this.lblKpiAvg.Name = "lblKpiAvg";
            this.lblKpiAvg.Size = new System.Drawing.Size(220, 70);
            this.lblKpiAvg.TabIndex = 2;
            this.lblKpiAvg.Text = "ORTALAMA SATIŞ";
            this.lblKpiAvg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKpiCount
            // 
            this.lblKpiCount.BackColor = System.Drawing.Color.White;
            this.lblKpiCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblKpiCount.Font = new System.Drawing.Font("Segoe UI Symbol", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKpiCount.Location = new System.Drawing.Point(298, 0);
            this.lblKpiCount.Name = "lblKpiCount";
            this.lblKpiCount.Size = new System.Drawing.Size(220, 70);
            this.lblKpiCount.TabIndex = 1;
            this.lblKpiCount.Text = "İŞLEM SAYISI";
            this.lblKpiCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKpiTotal
            // 
            this.lblKpiTotal.BackColor = System.Drawing.Color.White;
            this.lblKpiTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblKpiTotal.Font = new System.Drawing.Font("Segoe UI Symbol", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKpiTotal.Location = new System.Drawing.Point(52, 0);
            this.lblKpiTotal.Name = "lblKpiTotal";
            this.lblKpiTotal.Size = new System.Drawing.Size(220, 70);
            this.lblKpiTotal.TabIndex = 0;
            this.lblKpiTotal.Text = "TOPLAM SATIŞ";
            this.lblKpiTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(227)))), ((int)(((byte)(227)))));
            this.ClientSize = new System.Drawing.Size(1659, 962);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbChartRange);
            this.Controls.Add(this.chartSales);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.ForeColor = System.Drawing.Color.Black;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FrmReports";
            this.Padding = new System.Windows.Forms.Padding(20);
            this.Text = "FrmReports";
            this.Load += new System.EventHandler(this.FrmReports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartSales)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartSales;
        private System.Windows.Forms.ComboBox cmbChartRange;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblKpiTotal;
        private System.Windows.Forms.Label lblKpiBest;
        private System.Windows.Forms.Label lblKpiAvg;
        private System.Windows.Forms.Label lblKpiCount;
    }
}