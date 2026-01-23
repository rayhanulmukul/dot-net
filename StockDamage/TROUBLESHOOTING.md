# ?? Troubleshooting Guide - Stock Damage Management System

## ? Build Status: SUCCESS

Your project compiles successfully with **0 errors**. Below are solutions for common runtime issues.

---

## ??? Database Issues

### **Error: "Cannot open database 'StockDamageDB'"**

**Solution 1: Verify Database Exists**
```sql
-- Run in SSMS
USE master;
GO

SELECT name FROM sys.databases WHERE name = 'StockDamageDB';

-- If not exists, create it
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'StockDamageDB')
BEGIN
    CREATE DATABASE StockDamageDB;
END
GO
```

**Solution 2: Update Connection String**

Edit `appsettings.json`:

**For Windows Authentication:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StockDamageDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**For SQL Server Authentication:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StockDamageDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}
```

**For Named Instance:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=StockDamageDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

---

### **Error: "Login failed for user"**

**Solutions:**

1. **Check SQL Server is Running:**
```powershell
# Windows Services
services.msc
# Find: SQL Server (MSSQLSERVER) - Should be "Running"
```

2. **Enable SQL Server Authentication:**
```sql
-- In SSMS, right-click server ? Properties ? Security
-- Select: "SQL Server and Windows Authentication mode"
-- Restart SQL Server service
```

3. **Create Login (if using SQL Auth):**
```sql
USE master;
GO

CREATE LOGIN sa_user WITH PASSWORD = 'YourStrongPassword';
GO

USE StockDamageDB;
GO

CREATE USER sa_user FOR LOGIN sa_user;
GO

ALTER ROLE db_owner ADD MEMBER sa_user;
GO
```

---

### **Error: "Invalid object name 'Godown'"**

**Solution: Execute All SQL Scripts**

Run these scripts **in order** in SSMS:

```sql
USE StockDamageDB;
GO

-- 1. Base Tables
\Database\CreateGodownTable.sql
\Database\CreateSubItemCodeTable.sql
\Database\CreateStockTable.sql
\Database\CreateCurrencyTable.sql
\Database\CreateEmployeeTable.sql

-- 2. Transaction Tables
\Database\CreateStockDamageTables.sql

-- 3. Stored Procedure
\Database\SP_StockDamage_Save.sql

-- 4. Verify
\Database\VerifyTables.sql
```

**Verify Tables Created:**
```sql
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Expected output (7 tables):
-- Currency
-- Employee
-- Godown
-- Stock
-- StockDamageDetail
-- StockDamageHeader
-- SubItemCode
```

---

### **Error: "Could not find stored procedure 'SP_StockDamage_Save'"**

**Solution:**
```sql
-- Check if exists
SELECT * FROM sys.procedures WHERE name = 'SP_StockDamage_Save';

-- If not exists, execute:
-- \Database\SP_StockDamage_Save.sql

-- Verify
EXEC sp_helptext 'SP_StockDamage_Save';
```

---

## ?? Frontend Issues

### **Issue: Dropdowns are Empty**

**Cause:** No data in database tables

**Solution:**
```sql
-- Check data counts
SELECT 'Godown' as [Table], COUNT(*) as [Count] FROM Godown
UNION ALL
SELECT 'SubItemCode', COUNT(*) FROM SubItemCode
UNION ALL
SELECT 'Stock', COUNT(*) FROM Stock
UNION ALL
SELECT 'Currency', COUNT(*) FROM Currency WHERE IsActive = 1
UNION ALL
SELECT 'Employee', COUNT(*) FROM Employee WHERE IsActive = 1;

-- Expected counts:
-- Godown: 2
-- SubItemCode: 5
-- Stock: 10
-- Currency: 8
-- Employee: 7
```

**If counts are 0, re-run insert statements from SQL scripts.**

---

### **Issue: Auto-Population Not Working**

**Check Browser Console (F12):**

1. Open Stock Damage page
2. Press `F12` ? Console tab
3. Look for JavaScript errors

**Common Errors:**

**Error:** `jQuery is not defined`
**Solution:** Check `_Layout.cshtml` has jQuery:
```html
<script src="~/lib/jquery/dist/jquery.min.js"></script>
```

**Error:** `404 - GetItemDetails not found`
**Solution:** Check route in HomeController exists:
```csharp
[HttpGet]
public JsonResult GetItemDetails(int itemId)
```

**Check Network Tab:**
1. F12 ? Network tab
2. Select an item from dropdown
3. Look for AJAX call to `/Home/GetItemDetails`
4. Check response status (should be 200)
5. Check response body (should return JSON)

---

### **Issue: Stock Not Displaying**

**Debug Steps:**

1. **Check Stock Table Has Data:**
```sql
SELECT s.*, si.SubItemName, g.GodownName
FROM Stock s
INNER JOIN SubItemCode si ON s.SubItemCode = si.SubItemCode
INNER JOIN Godown g ON s.GodownNo = g.GodownNo;
```

2. **Test API Endpoint:**
```
Open in browser:
https://localhost:5001/Home/GetStockQuantity?itemCode=ITM001&warehouseId=1

Expected response:
{"success":true,"stockQuantity":50.0}
```

3. **Check Foreign Keys Match:**
```sql
-- Verify SubItemCode matches between tables
SELECT DISTINCT s.SubItemCode 
FROM Stock s
WHERE s.SubItemCode NOT IN (SELECT SubItemCode FROM SubItemCode);

-- Should return 0 rows
```

---

### **Issue: Save Button Not Working**

**Check Browser Console:**

**Error:** `JSON parse error`
**Solution:** Check request format:
```javascript
// Correct format
{
  "voucherNo": "SD-20260123-201530",
  "damageDate": "2026-01-23",
  "godownNo": 1,
  "employeeId": 1,
  "drACHead": "Stock Damage",
  "comments": "Test",
  "totalAmount": 5000.00,
  "details": [
    {
      "subItemCode": "ITM001",
      "batchNo": "NA",
      "currencyId": 1,
      "quantity": 10,
      "rate": 500,
      "amountInBDT": 5000,
      "exchangeRate": 1.0000,
      "totalAmount": 5000
    }
  ]
}
```

**Error:** `Transaction failed`
**Solution:** Check stored procedure execution:
```sql
-- Test manually
DECLARE @DetailsJSON NVARCHAR(MAX) = '[
  {
    "SubItemCode": "ITM001",
    "BatchNo": "NA",
    "CurrencyId": 1,
    "Quantity": 10,
    "Rate": 500,
    "AmountInBDT": 5000,
    "ExchangeRate": 1.0000,
    "TotalAmount": 5000
  }
]';

EXEC SP_StockDamage_Save
  @VoucherNo = 'TEST001',
  @DamageDate = '2026-01-23',
  @GodownNo = 1,
  @EmployeeId = 1,
  @DrACHead = 'Stock Damage',
  @Comments = 'Test',
  @TotalAmount = 5000,
  @CreatedBy = 'System',
  @StockDamageDetailsJSON = @DetailsJSON;
```

---

## ?? Validation Errors

### **Error: "Quantity cannot exceed available stock"**

**Solution:**
```sql
-- Check actual stock
SELECT s.StockQuantity, si.SubItemName, g.GodownName
FROM Stock s
INNER JOIN SubItemCode si ON s.SubItemCode = si.SubItemCode
INNER JOIN Godown g ON s.GodownNo = g.GodownNo
WHERE s.SubItemCode = 'ITM001' AND s.GodownNo = 1;

-- If stock is 0, update it:
UPDATE Stock SET StockQuantity = 100 WHERE SubItemCode = 'ITM001' AND GodownNo = 1;
```

---

### **Error: "Please select a warehouse"**

**Cause:** Warehouse dropdown value not captured

**Solution:** Check form field ID matches jQuery selector:
```html
<!-- View -->
<select id="WarehouseName" name="WarehouseName">

<!-- jQuery -->
$('#WarehouseName').val()
```

---

## ?? CORS / API Issues

### **Error: "CORS policy blocked"**

**Solution:** Add CORS policy in `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

app.UseCors("AllowAll");
```

---

## ?? Performance Issues

### **Issue: Slow Dropdown Loading**

**Solution:** Verify indexes exist:
```sql
-- Check indexes
SELECT 
    i.name AS IndexName,
    t.name AS TableName
FROM sys.indexes i
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name IN ('Stock', 'SubItemCode', 'StockDamageDetail')
ORDER BY t.name, i.name;

-- Create missing indexes
CREATE INDEX IX_Stock_SubItemCode ON Stock(SubItemCode);
CREATE INDEX IX_Stock_GodownNo ON Stock(GodownNo);
CREATE INDEX IX_StockDamageDetail_StockDamageId ON StockDamageDetail(StockDamageId);
```

---

## ?? UI Issues

### **Issue: Bootstrap Styles Not Loading**

**Check `_Layout.cshtml`:**
```html
<link rel="stylesheet" href="~/lib/bootstrap/dist/css/bootstrap.min.css" />
<script src="~/lib/bootstrap/dist/js/bootstrap.bundle.min.js"></script>
```

**Verify files exist:**
```
\wwwroot\lib\bootstrap\dist\css\bootstrap.min.css
\wwwroot\lib\bootstrap\dist\js\bootstrap.bundle.min.js
```

**If missing, restore:**
```bash
dotnet restore
```

---

## ?? Common Runtime Errors

### **Error: "Object reference not set to an instance of an object"**

**Location:** When accessing ViewBag in view

**Solution:** Check controller sets ViewBag:
```csharp
// HomeController.cs - StockDamage action
ViewBag.Warehouses = new SelectList(godowns, "GodownNo", "GodownName");
ViewBag.SubItems = new SelectList(subItems, "AutoSlNo", "SubItemName");
ViewBag.Currencies = new SelectList(currencies, "CurrencyId", "CurrencyName");
ViewBag.Employees = new SelectList(employees, "EmployeeId", "EmployeeName");
```

---

### **Error: "Cannot implicitly convert type 'int' to 'string'"**

**Location:** Voucher number field

**Solution:** Check field type in view:
```html
<!-- Should be text input -->
<input type="text" id="VoucherNo" name="VoucherNo" />

<!-- NOT number -->
<input type="number" id="VoucherNo" name="VoucherNo" />
```

---

## ?? Getting Help

### **Debug Mode Steps:**

1. **Enable Detailed Errors:**

Edit `Program.cs`:
```csharp
app.UseDeveloperExceptionPage(); // Add before app.Run()
```

2. **Check Logs:**

View Output Window in Visual Studio:
- View ? Output ? Show output from: Debug

3. **SQL Profiler:**
- Tools ? SQL Server Profiler
- Monitor queries being executed

---

### **Test Endpoints Manually:**

**Test 1: GetItemDetails**
```
URL: https://localhost:5001/Home/GetItemDetails?itemId=1
Expected: {"success":true,"itemCode":"ITM001","unit":"PCS","weight":2.5}
```

**Test 2: GetStockQuantity**
```
URL: https://localhost:5001/Home/GetStockQuantity?itemCode=ITM001&warehouseId=1
Expected: {"success":true,"stockQuantity":50.0}
```

**Test 3: GetConversionRate**
```
URL: https://localhost:5001/Home/GetConversionRate?currencyId=2
Expected: {"success":true,"conversionRate":110.5000,"currencyName":"USD","currencySymbol":"$"}
```

---

## ? Health Check Checklist

Before reporting an issue, verify:

- [ ] SQL Server is running
- [ ] Database `StockDamageDB` exists
- [ ] All 7 tables created
- [ ] Stored procedure `SP_StockDamage_Save` exists
- [ ] Sample data inserted (Godown: 2, SubItemCode: 5, etc.)
- [ ] Connection string is correct
- [ ] Application builds successfully
- [ ] No errors in browser console (F12)
- [ ] All dropdowns populate
- [ ] Auto-calculations work

---

## ?? Fresh Start (Nuclear Option)

If all else fails, start fresh:

### **Step 1: Drop Database**
```sql
USE master;
GO

ALTER DATABASE StockDamageDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DROP DATABASE StockDamageDB;
GO
```

### **Step 2: Recreate Everything**
```sql
-- Create database
CREATE DATABASE StockDamageDB;
GO

USE StockDamageDB;
GO

-- Execute all SQL scripts in order
-- (See main README.md for order)
```

### **Step 3: Clean & Rebuild**
```bash
dotnet clean
dotnet restore
dotnet build
dotnet run
```

---

## ?? Contact Support

If you still have issues after following this guide:

1. Note the exact error message
2. Check browser console (F12)
3. Check SQL Server error log
4. Open an issue on GitHub with:
   - Error message
   - Steps to reproduce
   - Screenshots
   - Browser console log

---

**Last Updated:** 2026-01-23  
**Version:** 1.0.0
