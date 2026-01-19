using System;
using System.Data;
using System.Data.SqlClient;

namespace StockSalesApp.Data
{
    public class ProductsData
    {
        public DataTable GetActive(string searchText = null)
        {
            string sql = @"
SELECT ProductId, Barcode, ProductName, Unit, SalePrice, StockQty, MinStock
FROM Products
WHERE IsActive = 1
  AND (@s IS NULL OR ProductName LIKE '%' + @s + '%' OR Barcode LIKE '%' + @s + '%')
ORDER BY ProductName;";

            return Db.GetDataTable(sql,
                new SqlParameter("@s", (object)searchText ?? DBNull.Value));
        }

        public void Insert(string barcode, string name, string unit,
                           decimal price, decimal stock, decimal minStock)
        {
            string sql = @"
INSERT INTO Products(Barcode, ProductName, Unit, SalePrice, StockQty, MinStock)
VALUES(@b, @n, @u, @p, @s, @m);";

            Db.ExecuteNonQuery(sql,
                new SqlParameter("@b", (object)barcode ?? DBNull.Value),
                new SqlParameter("@n", name),
                new SqlParameter("@u", unit),
                new SqlParameter("@p", price),
                new SqlParameter("@s", stock),
                new SqlParameter("@m", minStock));
        }

        public void Update(int productId, string barcode, string name, string unit,
                           decimal price, decimal stock, decimal minStock)
        {
            string sql = @"
UPDATE Products
SET Barcode=@b, ProductName=@n, Unit=@u, SalePrice=@p, StockQty=@s, MinStock=@m
WHERE ProductId=@id;";

            Db.ExecuteNonQuery(sql,
                new SqlParameter("@id", productId),
                new SqlParameter("@b", (object)barcode ?? DBNull.Value),
                new SqlParameter("@n", name),
                new SqlParameter("@u", unit),
                new SqlParameter("@p", price),
                new SqlParameter("@s", stock),
                new SqlParameter("@m", minStock));
        }

        public void Deactivate(int productId)
        {
            string sql = "UPDATE Products SET IsActive=0 WHERE ProductId=@id;";
            Db.ExecuteNonQuery(sql, new SqlParameter("@id", productId));
        }

        public void AddStock(int productId, decimal qty)
        {
            string sql = "UPDATE Products SET StockQty = StockQty + @q WHERE ProductId=@id;";
            Db.ExecuteNonQuery(sql,
                new SqlParameter("@id", productId),
                new SqlParameter("@q", qty));
        }
        // ==========================
        // SATIŞ EKRANI İÇİN EK METOTLAR
        // ==========================

        // ComboBox için aktif ürünler
        public DataTable GetActiveForCombo()
        {
            string sql = @"SELECT ProductId, ProductName 
                   FROM Products 
                   WHERE IsActive = 1 
                   ORDER BY ProductName;";
            return Db.GetDataTable(sql);
        }

        // Ürün seçilince fiyat + stok çekmek için
        public DataRow GetById(int productId)
        {
            string sql = @"
SELECT ProductId, ProductName, SalePrice, StockQty
FROM Products
WHERE ProductId = @id AND IsActive = 1;";

            var dt = Db.GetDataTable(sql, new SqlParameter("@id", productId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
        public void Delete(int productId)
        {
            string sql = "DELETE FROM Products WHERE ProductId=@id;";
            Db.ExecuteNonQuery(sql, new SqlParameter("@id", productId));
        }

    }
}
