using System;
using System.Data;
using System.Data.SqlClient;

namespace StockSalesApp.Data
{
    public class DashboardData
    {
        // ---------------- KPI: Ürün / Stok ----------------

        public int ProductCount()
        {
            return Convert.ToInt32(Db.ExecuteScalar(
                "SELECT COUNT(*) FROM Products WHERE IsActive = 1;"));
        }

        public int CriticalCount()
        {
            return Convert.ToInt32(Db.ExecuteScalar(@"
SELECT COUNT(*)
FROM Products
WHERE IsActive = 1 AND StockQty < MinStock;"));
        }

        // ---------------- KPI: Satış ----------------

        // Bugün (00:00'dan şimdiye)
        public decimal TodaySalesTotal()
        {
            return Convert.ToDecimal(Db.ExecuteScalar(@"
SELECT ISNULL(SUM(Total), 0)
FROM Sales
WHERE SaleDate >= @start AND SaleDate < @end;",
                new SqlParameter("@start", DateTime.Today),
                new SqlParameter("@end", DateTime.Today.AddDays(1))));
        }

        // Son 7 gün (bugün dahil): 7 gün önce 00:00'dan şimdiye kadar
        public decimal Last7DaysSalesTotal()
        {
            DateTime start = DateTime.Today.AddDays(-6);   // bugün dahil 7 gün
            DateTime end = DateTime.Today.AddDays(1);

            return Convert.ToDecimal(Db.ExecuteScalar(@"
SELECT ISNULL(SUM(Total), 0)
FROM Sales
WHERE SaleDate >= @start AND SaleDate < @end;",
                new SqlParameter("@start", start),
                new SqlParameter("@end", end)));
        }

        // Son 30 gün (bugün dahil) - dashboard için sık kullanılır
        public decimal Last30DaysSalesTotal()
        {
            DateTime start = DateTime.Today.AddDays(-29);
            DateTime end = DateTime.Today.AddDays(1);

            return Convert.ToDecimal(Db.ExecuteScalar(@"
SELECT ISNULL(SUM(Total), 0)
FROM Sales
WHERE SaleDate >= @start AND SaleDate < @end;",
                new SqlParameter("@start", start),
                new SqlParameter("@end", end)));
        }

        // Bugün kaç satış yapılmış (adet olarak)
        public int SalesCountToday()
        {
            return Convert.ToInt32(Db.ExecuteScalar(@"
SELECT COUNT(*)
FROM Sales
WHERE SaleDate >= @start AND SaleDate < @end;",
                new SqlParameter("@start", DateTime.Today),
                new SqlParameter("@end", DateTime.Today.AddDays(1))));
        }

        // ---------------- Grid: Listeler ----------------

        public DataTable CriticalStockTop(int top = 10)
        {
            if (top <= 0) top = 10;

            string sql = $@"
SELECT TOP ({top}) ProductId, Barcode, ProductName, StockQty, MinStock
FROM Products
WHERE IsActive = 1 AND StockQty < MinStock
ORDER BY StockQty ASC;";

            return Db.GetDataTable(sql);
        }

        public DataTable LastSalesTop(int top = 10)
        {
            string sql = $@"
SELECT TOP ({top}) SaleId, SaleDate, Total
FROM Sales
ORDER BY SaleDate DESC;";

            return Db.GetDataTable(sql);
        }
    }
}
