using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace StockSalesApp.Data
{
    public class SalesChartData
    {
        public DataTable DailyLastDays(int days)
        {
            string sql = @"
SELECT CAST(SaleDate AS date) AS Period, SUM(Total) AS Total
FROM Sales
WHERE SaleDate >= DATEADD(day, -@days, CAST(GETDATE() AS date))
GROUP BY CAST(SaleDate AS date)
ORDER BY Period;";

            return Db.GetDataTable(sql, new SqlParameter("@days", days));
        }

        public DataTable WeeklyLastWeeks(int weeks)
        {
            // WeekStart = haftanın başlangıcı (Pazartesi bazlı değil, SQL'in week başlangıcı)
            string sql = @"
SELECT DATEADD(week, DATEDIFF(week, 0, SaleDate), 0) AS Period, SUM(Total) AS Total
FROM Sales
WHERE SaleDate >= DATEADD(week, -@weeks, GETDATE())
GROUP BY DATEADD(week, DATEDIFF(week, 0, SaleDate), 0)
ORDER BY Period;";

            return Db.GetDataTable(sql, new SqlParameter("@weeks", weeks));
        }

        public DataTable MonthlyLastMonths(int months)
        {
            string sql = @"
SELECT DATEFROMPARTS(YEAR(SaleDate), MONTH(SaleDate), 1) AS Period, SUM(Total) AS Total
FROM Sales
WHERE SaleDate >= DATEADD(month, -@months, GETDATE())
GROUP BY DATEFROMPARTS(YEAR(SaleDate), MONTH(SaleDate), 1)
ORDER BY Period;";

            return Db.GetDataTable(sql, new SqlParameter("@months", months));
        }
        public DataTable KpiBetween(DateTime start, DateTime end)
        {
            string sql = @"
SELECT 
    ISNULL(SUM(Total),0) AS TotalSum,
    COUNT(*) AS SaleCount,
    ISNULL(AVG(Total),0) AS AvgSale
FROM Sales
WHERE SaleDate >= @s AND SaleDate < DATEADD(day, 1, @e);";

            return Db.GetDataTable(sql,
                new SqlParameter("@s", start.Date),
                new SqlParameter("@e", end.Date));
        }
        public DataTable BestDayLastDays(int days)
        {
            string sql = @"
SELECT TOP 1 CAST(SaleDate AS date) AS Period, SUM(Total) AS Total
FROM Sales
WHERE SaleDate >= DATEADD(day, -@days, CAST(GETDATE() AS date))
GROUP BY CAST(SaleDate AS date)
ORDER BY SUM(Total) DESC;";

            return Db.GetDataTable(sql, new SqlParameter("@days", days));
        }
    }
}
