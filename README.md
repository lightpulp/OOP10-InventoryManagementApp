# 🧮 Inventory Management App

A simple C# WinForms inventory management app with database integration.

---

1. Open **SQL Server Management Studio (SSMS)** or run **LocalDB**.
2. Create a new database (for example: `InventoryDB`).
3. Run the provided SQL script (if you have one) or manually create the table:

```sql
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100),
    Category NVARCHAR(100),
    Quantity INT,
    Price DECIMAL(10,2),
    Supplier NVARCHAR(100),
    ImagePath NVARCHAR(255)
);
```
4. In App.config -- change the connection string according to database name

```
<connectionStrings>
  <add name="MyConnectionString"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

