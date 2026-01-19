# StockSalesApp

## 🇹🇷 Türkçe

### Proje Hakkında
StockSalesApp, **C# WinForms** ve **SQL Server** kullanılarak geliştirilmiş
basit bir **Stok ve Satış Yönetim Sistemi**dir.

Bu uygulama, masaüstü ortamında:
- ürünlerin yönetilmesi,
- stok takibinin yapılması,
- satış işlemlerinin güvenli şekilde gerçekleştirilmesi  
amaçlarıyla geliştirilmiştir.

---

### Uygulama Nasıl Kullanılır?

#### 1) Ürün Yönetimi
- Uygulama açıldığında **Ürünler** ekranına girilir.
- Yeni ürün eklemek için:
  - Ürün adı, birim, satış fiyatı ve stok bilgileri girilir.
  - **Ekle** butonuna basılır.
- Mevcut bir ürünü güncellemek için:
  - Listeden ürün seçilir.
  - Bilgiler düzenlenir.
  - **Güncelle** butonuna basılır.
- Ürün silinmez, **pasife alınır**.

---

#### 2) Stok Girişi
- **Stok Giriş** ekranından ürün seçilir.
- Eklenecek miktar girilir.
- **Kaydet** butonuna basılarak ürün stoğu artırılır.

---

#### 3) Satış İşlemi
- **Satış** ekranında ürün seçilir.
- Satılacak adet girilir ve ürün sepete eklenir.
- Sepette birden fazla ürün olabilir.
- **Satışı Kaydet** butonuna basıldığında:
  - Stok kontrolü yapılır.
  - Stok yeterliyse satış kaydedilir.
  - Ürün stokları otomatik olarak düşürülür.
  - Hata olursa işlem iptal edilir (transaction).

---

#### 4) Raporlar
- **Kritik Stok Raporu**:
  - Stoğu minimum seviyenin altına düşen ürünler listelenir.
- **Satış Raporu**:
  - Seçilen tarih aralığındaki satışlar görüntülenir.
  - Toplam satış tutarı hesaplanır.

---

### Veritabanı
Kullanılan tablolar:
- Products
- Sales
- SaleItems

Satış işlemleri **transaction** ile yapılır, böylece veri tutarlılığı sağlanır.

---

### Kurulum
1. SQL Server üzerinde `StockSalesDB` adında bir veritabanı oluşturun.
2. Proje ile birlikte verilen SQL script dosyasını çalıştırın.
3. `App.config` dosyasında connection string’i kendi SQL Server adınıza göre düzenleyin.
4. Projeyi Visual Studio üzerinden çalıştırın.

---

### Kullanılan Teknolojiler
- C# (.NET Framework)
- Windows Forms
- SQL Server
- ADO.NET

---

## 🇬🇧 English

### About the Project
StockSalesApp is a simple **Stock and Sales Management System**
developed using **C# WinForms** and **SQL Server**.

The application is designed to manage products, track stock levels,
and perform secure sales operations in a desktop environment.

---

### How to Use the Application

#### 1) Product Management
- Open the **Products** screen.
- To add a new product:
  - Enter product name, unit, price, and stock information.
  - Click **Add**.
- To update a product:
  - Select a product from the list.
  - Edit the information.
  - Click **Update**.
- Products are not deleted; they are **deactivated**.

---

#### 2) Stock Entry
- Open the **Stock Entry** screen.
- Select a product and enter the quantity.
- Click **Save** to increase the stock.

---

#### 3) Sales Operation
- Open the **Sales** screen.
- Select a product and quantity.
- Add the product to the cart.
- Click **Save Sale**:
  - Stock availability is checked.
  - If stock is sufficient, the sale is saved.
  - Product stock is automatically reduced.
  - If an error occurs, the transaction is rolled back.

---

#### 4) Reports
- **Critical Stock Report**:
  - Displays products below minimum stock level.
- **Sales Report**:
  - Lists sales within a selected date range.
  - Calculates total sales amount.

---

### Database
Tables used:
- Products
- Sales
- SaleItems

Sales operations are handled using **transactions** to ensure data consistency.

---

### Setup
1. Create a database named `StockSalesDB` in SQL Server.
2. Run the provided SQL script to create tables.
3. Update the connection string in `App.config`.
4. Run the project in Visual Studio.

---

### Technologies Used
- C# (.NET Framework)
- Windows Forms
- SQL Server
- ADO.NET

---

**Developer:** Berkay GULL  
**Purpose:** Educational project
