# Stock Damage Page - Step 2 Implementation Guide

## ? What Has Been Implemented

### 1. Database Table Creation
- **File**: `StockDamage\Database\CreateSubItemCodeTable.sql`
- **Table Name**: `SubItemCode`
- **Fields**: 
  - `AutoSlNo` (INT, Primary Key, Auto-increment)
  - `SubItemCode` (NVARCHAR(50), NOT NULL) - Item Code
  - `SubItemName` (NVARCHAR(200), NOT NULL) - Item Name
  - `Unit` (NVARCHAR(50), NOT NULL) - Unit of measurement
  - `Weight` (DECIMAL(18,2), Nullable) - Item weight
  - `Description` (NVARCHAR(500), Nullable) - Item description
  - `IsActive` (BIT, Default 1) - Active status flag
  - `CreatedDate` (DATETIME, Default GETDATE()) - Creation timestamp
- **Sample Data**: Five item entries added:
  1. Laptop Dell Inspiron 15 (ITM001)
  2. Mouse Logitech Wireless (ITM002)
  3. Keyboard Mechanical RGB (ITM003)
  4. Monitor Samsung 24 inch (ITM004)
  5. USB Cable Type-C (ITM005)

### 2. Model Class
- **File**: `StockDamage\Models\SubItemCode.cs`
- Represents the SubItemCode table structure in C#

### 3. Data Access Layer
- **File**: `StockDamage\Data\SubItemCodeRepository.cs`
- Methods:
  - `GetAllSubItems()` - Retrieves all active items
  - `GetSubItemBySlNo(int autoSlNo)` - Retrieves item by AutoSlNo
  - `GetSubItemByCode(string itemCode)` - Retrieves item by Item Code

### 4. Dependency Injection
- **File**: `StockDamage\Program.cs`
- Registered `SubItemCodeRepository` as a scoped service

### 5. Controller Updates
- **File**: `StockDamage\Controllers\HomeController.cs`
- Injected `SubItemCodeRepository`
- Populated ViewBag with SubItem data for dropdown
- Added API endpoint: `GetItemDetails(int itemId)` - Returns item details as JSON

### 6. View Updates
- **File**: `StockDamage\Views\Home\StockDamage.cshtml`
- Item Name dropdown now populated from SubItemCode table
- Added jQuery script for auto-population functionality
- When user selects an item, Item Code and Unit fields auto-populate
- Added calculation logic for Total Amount

### 7. Navigation Menu
- **File**: `StockDamage\Views\Shared\_Layout.cshtml`
- Added "Stock Damage" link to navigation menu

## ?? How to Run

### Step 1: Execute the SQL Script
1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance
3. Select the `StockDamageDB` database
4. Open and execute: `StockDamage\Database\CreateSubItemCodeTable.sql`
5. Verify the data:
   ```sql
   SELECT * FROM SubItemCode;
   ```
   You should see 5 items:
   - Laptop Dell Inspiron 15
   - Mouse Logitech Wireless
   - Keyboard Mechanical RGB
   - Monitor Samsung 24 inch
   - USB Cable Type-C

### Step 2: Run the Application
1. Press `F5` or run:
   ```bash
   dotnet run
   ```
2. Navigate to: `https://localhost:PORT/Home/StockDamage`
   
   Or click "Stock Damage" in the navigation menu

### Step 3: Test the Auto-Population Feature
1. Click on the **Item Name** dropdown
2. Select any item (e.g., "Laptop Dell Inspiron 15")
3. **Item Code** should automatically populate with "ITM001"
4. **Unit** should automatically populate with "PCS"

## ?? Features Implemented

### ? Dropdown Population
- Item Name dropdown loads all items from SubItemCode table
- Items are sorted alphabetically by name
- Only active items (IsActive = 1) are displayed

### ? Auto-Population with AJAX
- When Item Name is selected, an AJAX call is made to `/Home/GetItemDetails`
- Item Code field is automatically filled
- Unit field is automatically filled
- Uses jQuery for seamless user experience

### ? Auto-Calculation
- When Quantity, Rate, or Exchange Rate is entered, Total Amount is calculated automatically
- Formula: `Total Amount = (Quantity × Rate) × Exchange Rate`
- Amount In is also calculated: `Amount In = Quantity × Rate`

## ?? Technical Implementation Details

### AJAX Call Flow:
```
User selects Item Name 
    ?
jQuery detects change event
    ?
AJAX GET request to /Home/GetItemDetails?itemId={selectedId}
    ?
Controller fetches item from database
    ?
Returns JSON: {success: true, itemCode: "ITM001", unit: "PCS", weight: 2.50}
    ?
jQuery populates Item Code and Unit fields
```

### API Endpoint Response Format:
```json
{
  "success": true,
  "itemCode": "ITM001",
  "unit": "PCS",
  "weight": 2.50
}
```

## ?? Troubleshooting

### Issue: Dropdown shows "Select Item" but no items
**Solution**: 
- Check if the SQL script was executed successfully
- Verify data exists: `SELECT * FROM SubItemCode WHERE IsActive = 1;`
- Check browser console for JavaScript errors
- Ensure `SubItemCodeRepository` is registered in `Program.cs`

### Issue: Item Code and Unit fields don't auto-populate
**Solution**: 
- Open browser Developer Tools (F12)
- Check Console tab for JavaScript errors
- Check Network tab to see if AJAX call is successful
- Verify the API endpoint returns data: Navigate to `/Home/GetItemDetails?itemId=1`

### Issue: "jQuery is not defined" error
**Solution**: 
- Ensure jQuery script tag is present in `_Layout.cshtml`
- jQuery should load before the custom script in `@section Scripts`

## ?? Database Schema

```sql
SubItemCode
??? AutoSlNo (PK, INT, IDENTITY)
??? SubItemCode (NVARCHAR(50), NOT NULL)
??? SubItemName (NVARCHAR(200), NOT NULL)
??? Unit (NVARCHAR(50), NOT NULL)
??? Weight (DECIMAL(18,2), NULL)
??? Description (NVARCHAR(500), NULL)
??? IsActive (BIT, DEFAULT 1)
??? CreatedDate (DATETIME, DEFAULT GETDATE())
```

## ?? Updated Project Structure
```
StockDamage/
??? Controllers/
?   ??? HomeController.cs (Updated - Added GetItemDetails API)
??? Data/
?   ??? GodownRepository.cs
?   ??? SubItemCodeRepository.cs (New)
??? Database/
?   ??? CreateGodownTable.sql
?   ??? CreateSubItemCodeTable.sql (New)
??? Models/
?   ??? Godown.cs
?   ??? SubItemCode.cs (New)
?   ??? StockDamageViewModel.cs
??? Views/
?   ??? Home/
?   ?   ??? StockDamage.cshtml (Updated - Added jQuery auto-population)
?   ??? Shared/
?       ??? _Layout.cshtml (Updated - Added navigation link)
??? appsettings.json
??? Program.cs (Updated)
??? README_STEP1.md
??? README_STEP2.md (New)
```

## ? Next Steps (Step 3)
- Add Employee dropdown population
- Implement Batch Number functionality
- Add Stock validation
- Implement the "Add" button to add items to the grid
- Implement Edit and Delete functionality for grid rows
- Implement Save functionality to persist all data to database

## ?? How to Test End-to-End

1. **Run the application** (F5)
2. **Navigate** to Stock Damage page from the menu
3. **Select Date** (default is today's date)
4. **Select Warehouse** from dropdown (Main Warehouse or Secondary Warehouse)
5. **Select Item Name** from dropdown
   - ? Item Code should auto-populate
   - ? Unit should auto-populate
6. **Enter Quantity** (e.g., 10)
7. **Enter Rate** (e.g., 50)
8. **Enter Exchange Rate** (e.g., 1)
   - ? Amount In should calculate: 10 × 50 = 500
   - ? Total Amount should calculate: 500 × 1 = 500

## ?? Support
If you encounter any issues, check:
1. SQL Server connection is active
2. Database tables exist with data
3. Browser console for JavaScript errors
4. Network tab for AJAX call responses

---
**Status**: ? Step 2 Complete - Build Successful
**Last Updated**: $(Get-Date -Format "yyyy-MM-dd")
