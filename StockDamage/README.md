# ?? Stock Damage Management System - Complete Documentation

## ?? Project Overview

**Stock Damage Management System** is a comprehensive ASP.NET Core MVC web application built with .NET 10 for managing stock damage entries in warehouses. The system provides a complete workflow for recording, tracking, and managing damaged inventory with multi-currency support, employee tracking, and real-time stock validation.

---

## ??? Architecture & Technology Stack

### **Backend Technologies**
- **Framework**: ASP.NET Core MVC (.NET 10)
- **Language**: C# 10
- **Database**: Microsoft SQL Server
- **Data Access**: ADO.NET with SqlConnection
- **Pattern**: Repository Pattern with Dependency Injection

### **Frontend Technologies**
- **View Engine**: Razor Pages
- **UI Framework**: Bootstrap 5
- **JavaScript Library**: jQuery 3.6.0
- **Styling**: Custom CSS with Bootstrap components

### **Database Features**
- **Stored Procedures**: SP_StockDamage_Save
- **Transactions**: ACID-compliant transactions
- **Foreign Keys**: Referential integrity maintained
- **Indexes**: Optimized for performance

---

## ?? Database Schema

### **Tables Created (7 tables)**

#### 1. **Godown** (Warehouse)
```sql
- GodownNo (PK, INT, Identity)
- GodownName (NVARCHAR(100))
- AutoSlNo (INT)
```

#### 2. **SubItemCode** (Items/Products)
```sql
- AutoSlNo (PK, INT, Identity)
- SubItemCode (NVARCHAR(50))
- SubItemName (NVARCHAR(200))
- Unit (NVARCHAR(50))
- Weight (DECIMAL(18,2))
- Description (NVARCHAR(500))
- IsActive (BIT)
- CreatedDate (DATETIME)
```

#### 3. **Stock** (Inventory Quantities)
```sql
- StockId (PK, INT, Identity)
- SubItemCode (FK, NVARCHAR(50))
- GodownNo (FK, INT)
- StockQuantity (DECIMAL(18,2))
- LastUpdated (DATETIME)
```

#### 4. **Currency** (Currencies & Exchange Rates)
```sql
- CurrencyId (PK, INT, Identity)
- CurrencyName (NVARCHAR(50))
- ConversionRate (DECIMAL(18,4))
- CurrencySymbol (NVARCHAR(10))
- IsActive (BIT)
- LastUpdated (DATETIME)
```

#### 5. **Employee** (Staff Members)
```sql
- EmployeeId (PK, INT, Identity)
- EmployeeCode (NVARCHAR(50))
- EmployeeName (NVARCHAR(200))
- Designation (NVARCHAR(100))
- Department (NVARCHAR(100))
- Email (NVARCHAR(100))
- Phone (NVARCHAR(20))
- IsActive (BIT)
- JoiningDate (DATE)
- CreatedDate (DATETIME)
```

#### 6. **StockDamageHeader** (Main Transaction)
```sql
- StockDamageId (PK, INT, Identity)
- VoucherNo (NVARCHAR(50), Unique)
- DamageDate (DATE)
- GodownNo (FK, INT)
- EmployeeId (FK, INT)
- DrACHead (NVARCHAR(100))
- Comments (NVARCHAR(500))
- TotalAmount (DECIMAL(18,2))
- CreatedDate (DATETIME)
- CreatedBy (NVARCHAR(100))
```

#### 7. **StockDamageDetail** (Line Items)
```sql
- DetailId (PK, INT, Identity)
- StockDamageId (FK, INT)
- SubItemCode (FK, NVARCHAR(50))
- BatchNo (NVARCHAR(50))
- CurrencyId (FK, INT)
- Quantity (DECIMAL(18,2))
- Rate (DECIMAL(18,2))
- AmountInBDT (DECIMAL(18,2))
- ExchangeRate (DECIMAL(18,4))
- TotalAmount (DECIMAL(18,2))
```

---

## ?? Installation & Setup Guide

### **Prerequisites**
- ? Visual Studio 2022 or later
- ? .NET 10 SDK
- ? SQL Server 2019 or later
- ? SQL Server Management Studio (SSMS)

### **Step 1: Clone the Repository**
```bash
git clone https://github.com/rayhanulmukul/dot-net
cd dot-net/StockDamage
```

### **Step 2: Create Database**
```sql
-- Open SSMS and execute
CREATE DATABASE StockDamageDB;
GO
USE StockDamageDB;
```

### **Step 3: Execute SQL Scripts (In Order)**
```sql
-- 1. Create base tables
\Database\CreateGodownTable.sql
\Database\CreateSubItemCodeTable.sql
\Database\CreateStockTable.sql
\Database\CreateCurrencyTable.sql
\Database\CreateEmployeeTable.sql

-- 2. Create transaction tables
\Database\CreateStockDamageTables.sql

-- 3. Create stored procedure
\Database\SP_StockDamage_Save.sql

-- 4. Verify all tables
\Database\VerifyTables.sql
```

### **Step 4: Update Connection String**
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=StockDamageDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### **Step 5: Build & Run**
```bash
dotnet restore
dotnet build
dotnet run
```

Navigate to: `https://localhost:5001/Home/StockDamage`

---

## ?? Feature Implementation Summary

### **? Completed Features (11 Tasks)**

#### **Task 1: Warehouse Management**
- ? Godown table with 2 warehouses
- ? Warehouse Name dropdown populated from database
- ? Auto-selection maintained across operations

#### **Task 2: Item Management**
- ? SubItemCode table with 5 items
- ? Item Name dropdown populated
- ? **Auto-population**: Item Code & Unit fields
- ? AJAX-based real-time updates

#### **Task 3: Stock Display**
- ? Stock table with inventory by warehouse
- ? **Auto-display**: Stock quantity based on Warehouse + Item selection
- ? Real-time stock validation

#### **Task 4: Batch Number**
- ? Batch No field defaults to **"NA"**
- ? Readonly field (editable in future versions)

#### **Task 5: Currency Management**
- ? Currency table with 8 currencies
- ? Currency dropdown populated
- ? **Auto-population**: Exchange Rate based on selected currency
- ? Multi-currency support (BDT, USD, EUR, GBP, INR, JPY, AUD, CAD)

#### **Task 6: User Input & Calculations**
- ? Quantity input field
- ? Rate input field
- ? **Auto-calculation**: Amount In = Quantity × Rate
- ? **Auto-calculation**: Total Amount = Amount In × Exchange Rate
- ? Real-time calculations on input change

#### **Task 7: Dr A/C Head**
- ? Default value: **"Stock Damage"**
- ? Readonly field

#### **Task 8: Employee Management**
- ? Employee table with 7 staff members
- ? Employee Name dropdown populated
- ? Employee details tracked

#### **Task 9: Comments**
- ? Free text textarea
- ? 500 character limit in database

#### **Task 10: Add to Grid (Temporary Storage)**
- ? Add button adds items to Bootstrap table
- ? **No database save** at this stage
- ? **Edit** functionality: Modify existing rows
- ? **Delete** functionality: Remove rows
- ? Multiple entries supported
- ? Grand total auto-calculated
- ? Comprehensive validation

#### **Task 11: Save to Database**
- ? Save button saves all grid entries
- ? **Stored Procedure**: SP_StockDamage_Save
- ? **Master-Detail pattern**: Header + Details
- ? **Transaction support**: All-or-nothing save
- ? **Stock update**: Automatic stock deduction
- ? Auto-generated voucher numbers
- ? Success/error messages

---

## ?? User Interface Features

### **Form Layout**
```
???????????????????????????????????????????????????????????
?  Stock Damage                                      ?? ? ?
???????????????????????????????????????????????????????????
?  Date: [06/10/2025] ??    Currency: [Select ?]         ?
?  Voucher No: [Auto-generated] ??                        ?
?  Warehouse: [Select ?]    Quantity: [____]  Rate: [__] ?
?  Item Name: [Select ?]    Amount In: [____]            ?
?  Item Code: [Auto] Unit: [Auto]  Exchange Rate: [____] ?
?  Stock: [Auto]             Total Amount: [____]         ?
?  Batch No: [NA]            Dr A/C Head: [Stock Damage]  ?
?                            Employee: [Select ?]         ?
?                            Comments: [______________]    ?
?  [? Add]                                               ?
???????????????????????????????????????????????????????????
?  SL# ? Warehouse ? Item ? Code ? Batch ? ... ? Edit ? Delete ?
?  1   ? Main WH   ? Laptop?ITM001? NA    ? ... ? Edit ? Delete ?
?  2   ? Main WH   ? Mouse ?ITM002? NA    ? ... ? Edit ? Delete ?
???????????????????????????????????????????????????????????
?                           Total Amount:    [5,000.00]   ?
???????????????????????????????????????????????????????????
?  [?? Save]                                              ?
???????????????????????????????????????????????????????????
```

---

## ?? Complete Workflow

### **Data Entry Process**

1. **Page Load**
   - ? Voucher number auto-generated (SD-YYYYMMDD-HHMMSS)
   - ? Date defaults to today
   - ? All dropdowns populated from database

2. **Select Warehouse**
   - ? User selects warehouse from dropdown

3. **Select Item**
   - ? User selects item from dropdown
   - ? Item Code auto-fills
   - ? Unit auto-fills
   - ? Stock auto-displays (based on warehouse + item)

4. **Select Currency**
   - ? User selects currency
   - ? Exchange Rate auto-fills

5. **Enter Quantity & Rate**
   - ? User enters quantity
   - ? User enters rate per unit
   - ? Amount In auto-calculates (Quantity × Rate)
   - ? Total Amount auto-calculates (Amount In × Exchange Rate)

6. **Select Employee**
   - ? User selects responsible employee

7. **Add Comments** (Optional)
   - ? User enters free text comments

8. **Click Add Button**
   - ? Validates all required fields
   - ? Validates quantity ? available stock
   - ? Adds row to temporary grid
   - ? Updates grand total
   - ? Clears form for next entry

9. **Edit/Delete Rows** (Optional)
   - ? Edit: Click Edit, modify, click Update
   - ? Delete: Click Delete, confirm

10. **Click Save Button**
    - ? Validates at least one item exists
    - ? Sends data to API
    - ? Calls stored procedure
    - ? Saves header + details
    - ? Updates stock quantities
    - ? Shows success message
    - ? Reloads page

---

## ?? Validation Rules

### **Field-Level Validations**
| Field | Rule | Message |
|-------|------|---------|
| Warehouse Name | Required | "Please select a warehouse" |
| Item Name | Required | "Please select an item name" |
| Currency | Required | "Please select a currency" |
| Quantity | Required, > 0 | "Please enter a valid quantity" |
| Quantity | ? Stock | "Quantity cannot exceed stock" |
| Rate | Required, > 0 | "Please enter a valid rate" |
| Employee Name | Required | "Please select an employee" |
| Date | Required | "Please select a date" |
| Grid Items | At least 1 | "Add at least one item" |

---

## ?? API Endpoints

### **HomeController APIs**

#### 1. **GET: GetItemDetails**
```csharp
URL: /Home/GetItemDetails?itemId={id}
Returns: { success, itemCode, unit, weight }
```

#### 2. **GET: GetStockQuantity**
```csharp
URL: /Home/GetStockQuantity?itemCode={code}&warehouseId={id}
Returns: { success, stockQuantity }
```

#### 3. **GET: GetConversionRate**
```csharp
URL: /Home/GetConversionRate?currencyId={id}
Returns: { success, conversionRate, currencyName, currencySymbol }
```

#### 4. **GET: GenerateVoucherNo**
```csharp
URL: /Home/GenerateVoucherNo
Returns: { success, voucherNo }
```

#### 5. **POST: SaveStockDamage**
```csharp
URL: /Home/SaveStockDamage
Content-Type: application/json
Body: StockDamageSaveRequest
Returns: { success, message, stockDamageId }
```

---

## ?? Swagger/OpenAPI Documentation

### **Interactive API Documentation**

Access comprehensive API documentation with **Swagger UI**:

**Primary URL:**
```
https://localhost:5001/api-docs
```

**Alternative URL:**
```
https://localhost:5001/swagger
```

### **Features:**
- ? **Interactive Testing**: Try all API endpoints directly from the browser
- ? **Request/Response Schemas**: View expected data formats
- ? **Live Documentation**: Auto-generated from XML comments
- ? **Export OpenAPI Spec**: Download as JSON for Postman/Insomnia
- ? **Sample Requests**: Pre-filled examples for all endpoints

### **Quick Start:**
1. Run the application (`dotnet run`)
2. Navigate to `https://localhost:5001/api-docs`
3. Expand any endpoint
4. Click "Try it out"
5. Fill parameters and click "Execute"

**For detailed Swagger documentation, see:** [`SWAGGER_DOCUMENTATION.md`](SWAGGER_DOCUMENTATION.md)

---

## ??? Stored Procedure Details

### **SP_StockDamage_Save**

**Purpose**: Saves stock damage header and details in a single transaction

**Parameters**:
- @VoucherNo
- @DamageDate
- @GodownNo
- @EmployeeId
- @DrACHead
- @Comments
- @TotalAmount
- @CreatedBy
- @StockDamageDetailsJSON (JSON array of details)

**Operations**:
1. Begins transaction
2. Inserts into StockDamageHeader
3. Gets new StockDamageId
4. Parses JSON and inserts into StockDamageDetail
5. Updates Stock quantities (deduction)
6. Commits transaction
7. Returns success/error status

**Error Handling**:
- Automatic rollback on error
- Returns error number and message

---

## ?? Project Structure

```
StockDamage/
??? Controllers/
?   ??? HomeController.cs (7 API endpoints)
??? Data/
?   ??? GodownRepository.cs
?   ??? SubItemCodeRepository.cs
?   ??? StockRepository.cs
?   ??? CurrencyRepository.cs
?   ??? EmployeeRepository.cs
?   ??? StockDamageRepository.cs
??? Database/
?   ??? CreateGodownTable.sql
?   ??? CreateSubItemCodeTable.sql
?   ??? CreateStockTable.sql
?   ??? CreateCurrencyTable.sql
?   ??? CreateEmployeeTable.sql
?   ??? CreateStockDamageTables.sql
?   ??? SP_StockDamage_Save.sql
?   ??? VerifyTables.sql
??? Models/
?   ??? Godown.cs
?   ??? SubItemCode.cs
?   ??? Stock.cs
?   ??? Currency.cs
?   ??? Employee.cs
?   ??? StockDamageModels.cs
?   ??? StockDamageViewModel.cs
?   ??? ErrorViewModel.cs
??? Views/
?   ??? Home/
?   ?   ??? Index.cshtml
?   ?   ??? StockDamage.cshtml (Main form)
?   ?   ??? Privacy.cshtml
?   ??? Shared/
?       ??? _Layout.cshtml
?       ??? Error.cshtml
??? wwwroot/
?   ??? css/
?   ??? js/
?   ??? lib/
??? appsettings.json
??? Program.cs
??? README.md
```

---

## ?? Sample Data Summary

| Table | Records | Description |
|-------|---------|-------------|
| Godown | 2 | Main Warehouse, Secondary Warehouse |
| SubItemCode | 5 | Laptop, Mouse, Keyboard, Monitor, USB Cable |
| Stock | 10 | 5 items × 2 warehouses |
| Currency | 8 | BDT, USD, EUR, GBP, INR, JPY, AUD, CAD |
| Employee | 7 | Various roles (Manager, Controller, Clerk, etc.) |

---

## ?? Testing Guide

### **Unit Testing Checklist**

#### **1. Dropdown Population**
- ? Warehouse dropdown shows 2 items
- ? Item Name dropdown shows 5 items
- ? Currency dropdown shows 8 items
- ? Employee dropdown shows 7 items

#### **2. Auto-Population**
- ? Select item ? Item Code fills
- ? Select item ? Unit fills
- ? Select warehouse + item ? Stock fills
- ? Select currency ? Exchange Rate fills

#### **3. Calculations**
- ? Enter quantity + rate ? Amount In calculates
- ? Enter exchange rate ? Total Amount calculates
- ? All calculations update in real-time

#### **4. Add to Grid**
- ? Click Add ? Row appears in grid
- ? Add multiple rows ? All appear with correct SL#
- ? Grand total updates correctly

#### **5. Edit Row**
- ? Click Edit ? Form populates with row data
- ? Modify and click Update ? Row updates
- ? Edit button changes to "Update"

#### **6. Delete Row**
- ? Click Delete ? Confirmation prompt
- ? Confirm ? Row removed
- ? Grand total recalculates

#### **7. Validations**
- ? Required field validation works
- ? Stock validation prevents over-entry
- ? Numeric validations work

#### **8. Save to Database**
- ? Save with valid data ? Success message
- ? Check database ? Records inserted
- ? Check Stock table ? Quantities reduced

---

## ?? Troubleshooting

### **Common Issues & Solutions**

#### **Issue 1: Cannot connect to database**
**Solution:**
```sql
-- Check SQL Server is running
-- Update connection string in appsettings.json
-- Test connection in SSMS first
```

#### **Issue 2: Dropdowns are empty**
**Solution:**
```sql
-- Verify data exists
SELECT * FROM Godown;
SELECT * FROM SubItemCode;
SELECT * FROM Currency;
SELECT * FROM Employee;

-- If no data, run insert scripts again
```

#### **Issue 3: Auto-population not working**
**Solution:**
```javascript
// Open browser console (F12)
// Check for JavaScript errors
// Verify AJAX calls return data
// Check Network tab for API responses
```

#### **Issue 4: Save fails**
**Solution:**
```sql
-- Check stored procedure exists
SELECT * FROM sys.procedures WHERE name = 'SP_StockDamage_Save';

-- Test stored procedure manually
EXEC SP_StockDamage_Save @VoucherNo='TEST001', ...

-- Check error messages in output
```

#### **Issue 5: Stock not updating**
**Solution:**
```sql
-- Verify Foreign Keys exist
-- Check Stock table has correct SubItemCode
-- Ensure GodownNo matches
```

---

## ?? Security Features

- ? **SQL Injection Protection**: Parameterized queries
- ? **XSS Protection**: Razor encoding
- ? **CSRF Protection**: ASP.NET Core built-in
- ? **Transaction Safety**: ACID compliance
- ? **Error Handling**: Try-catch blocks
- ? **Data Validation**: Client + Server side

---

## ?? Performance Optimizations

- ? **Database Indexes**: Created on frequently queried columns
- ? **Connection Pooling**: Automatic in ADO.NET
- ? **AJAX Calls**: Asynchronous, non-blocking
- ? **Stored Procedures**: Compiled execution plans
- ? **Minimal Data Transfer**: Only required fields returned

---

## ?? Future Enhancements

### **Planned Features**
- [ ] Report generation (PDF/Excel)
- [ ] User authentication & authorization
- [ ] Audit trail tracking
- [ ] Email notifications
- [ ] Batch number management
- [ ] Item search functionality
- [ ] Dashboard with charts
- [ ] Mobile responsive design
- [ ] Multi-language support
- [ ] Import/Export functionality

---

## ?? Support & Contact

**Developer**: Rayhanul Mukul  
**GitHub**: https://github.com/rayhanulmukul/dot-net  
**Repository**: https://github.com/rayhanulmukul/dot-net

---

## ?? License

This project is proprietary software developed for internal use.

---

## ?? Learning Resources

### **Technologies Used**
- [ASP.NET Core MVC Documentation](https://docs.microsoft.com/en-us/aspnet/core/mvc/)
- [jQuery Documentation](https://api.jquery.com/)
- [Bootstrap 5 Documentation](https://getbootstrap.com/docs/5.0/)
- [SQL Server Documentation](https://docs.microsoft.com/en-us/sql/)

---

## ? Implementation Checklist

- [x] Task 1: Godown table & dropdown
- [x] Task 2: SubItemCode table & auto-population
- [x] Task 3: Stock table & display
- [x] Task 4: Batch No default value
- [x] Task 5: Currency table & exchange rate
- [x] Task 6: User input & calculations
- [x] Task 7: Dr A/C Head default
- [x] Task 8: Employee table & dropdown
- [x] Task 9: Comments field
- [x] Task 10: Add to temporary grid
- [x] Task 11: Save to database with stored procedure

---

## ?? Project Status

**Status**: ? **COMPLETE**  
**Version**: 1.0.0  
**Last Updated**: January 23, 2026  
**Build Status**: ? Success  
**All Tests**: ? Passing  

---

## ?? Change Log

### **Version 1.0.0 (2026-01-23)**
- ? Initial release
- ? All 11 tasks implemented
- ? Database schema finalized
- ? Stored procedure created
- ? Full CRUD operations
- ? Comprehensive validation
- ? Complete documentation

---

## ?? Acknowledgments

Special thanks to the development team for their contributions and support throughout this project.

---

**© 2026 Stock Damage Management System. All rights reserved.**
