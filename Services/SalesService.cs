using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using StockSalesApp.Data;
using StockSalesApp.Models;

namespace StockSalesApp.Services
{
    public class SalesService
    {
        public int CreateSale(List<CartItem> cart)
        {
            if (cart == null || cart.Count == 0)
                throw new Exception("Sepet boş.");

            using (var con = Db.OpenConnection())
            using (var tx = con.BeginTransaction())
            {
                try
                {
                    // 1) Stok kontrol (UPDLOCK ile aynı anda satış çakışmasın)
                    foreach (var item in cart)
                    {
                        using (var check = new SqlCommand(
                            "SELECT StockQty FROM Products WITH (UPDLOCK, ROWLOCK) WHERE ProductId=@p AND IsActive=1",
                            con, tx))
                        {
                            check.Parameters.AddWithValue("@p", item.ProductId);

                            var stockObj = check.ExecuteScalar();
                            if (stockObj == null)
                                throw new Exception("Ürün bulunamadı veya pasif.");

                            var stock = Convert.ToDecimal(stockObj);
                            if (stock < item.Quantity)
                                throw new Exception($"Stok yetersiz: {item.ProductName} (Mevcut: {stock:0.###})");
                        }
                    }

                    // 2) Sales header ekle
                    decimal total = 0;
                    foreach (var item in cart) total += item.LineTotal;

                    int saleId;
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Sales(SaleDate, Total) VALUES(SYSDATETIME(), @t); SELECT SCOPE_IDENTITY();",
                        con, tx))
                    {
                        cmd.Parameters.AddWithValue("@t", total);
                        saleId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3) SaleItems + stok düş
                    foreach (var item in cart)
                    {
                        using (var line = new SqlCommand(
                            @"INSERT INTO SaleItems(SaleId, ProductId, Quantity, UnitPrice)
                              VALUES(@s, @p, @q, @u);", con, tx))
                        {
                            line.Parameters.AddWithValue("@s", saleId);
                            line.Parameters.AddWithValue("@p", item.ProductId);
                            line.Parameters.AddWithValue("@q", item.Quantity);
                            line.Parameters.AddWithValue("@u", item.UnitPrice);
                            line.ExecuteNonQuery();
                        }

                        // Pasif ürünün stoğu düşmesin diye IsActive kontrolü
                        using (var stockCmd = new SqlCommand(
                            "UPDATE Products SET StockQty = StockQty - @q WHERE ProductId=@p AND IsActive=1;",
                            con, tx))
                        {
                            stockCmd.Parameters.AddWithValue("@q", item.Quantity);
                            stockCmd.Parameters.AddWithValue("@p", item.ProductId);

                            int affected = stockCmd.ExecuteNonQuery();
                            if (affected == 0)
                                throw new Exception($"Stok düşülemedi: {item.ProductName} (Ürün pasif olabilir).");
                        }
                    }

                    tx.Commit();
                    return saleId;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}
