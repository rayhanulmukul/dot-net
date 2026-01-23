# ?? Stock Damage - Step 2 Quick Start Guide

## ? Task 2 Complete: SubItemCode Table & Auto-Population

### What's New in Step 2?

#### 1. **SubItemCode Database Table**
   - ? Created with 8 fields (AutoSlNo, SubItemCode, SubItemName, Unit, Weight, Description, IsActive, CreatedDate)
   - ? Populated with 5 sample items
   - ? Ready for production use

#### 2. **Item Name Dropdown**
   - ? Dynamically loads all items from database
   - ? Shows only active items
   - ? Sorted alphabetically

#### 3. **Auto-Population Feature** ?
   - ? Select an item ? Item Code fills automatically
   - ? Select an item ? Unit fills automatically
   - ? Uses AJAX for real-time updates
   - ? No page refresh needed

#### 4. **Auto-Calculation Feature** ??
   - ? Enter Quantity & Rate ? Amount In calculates
   - ? Enter Exchange Rate ? Total Amount calculates
   - ? Real-time calculation as you type

---

## ?? Setup Instructions (2 Minutes)

### Step 1: Create the SubItemCode Table
```sql
-- Run this in SQL Server Management Studio (SSMS)
-- File: StockDamage\Database\CreateSubItemCodeTable.sql

1. Open SSMS
2. Connect to SQL Server
3. Select database: StockDamageDB
4. Open file: CreateSubItemCodeTable.sql
5. Click Execute (F5)
6. Verify: SELECT * FROM SubItemCode;
```

### Step 2: Run the Application
```bash
# In Visual Studio, press F5
# OR in terminal:
dotnet run
```

### Step 3: Navigate to Stock Damage Page
```
Option 1: Click "Stock Damage" in the navigation menu
Option 2: Go to https://localhost:PORT/Home/StockDamage
```

---

## ?? Demo: How It Works

### Test the Auto-Population Feature:

1. **Open** the Stock Damage page
2. **Click** on "Item Name" dropdown
3. **Select** "Laptop Dell Inspiron 15"
   
   **Result:**
   - ? Item Code: `ITM001` (auto-filled)
   - ? Unit: `PCS` (auto-filled)

4. **Enter** Quantity: `10`
5. **Enter** Rate: `500`
   
   **Result:**
   - ? Amount In: `5000.00` (auto-calculated)

6. **Enter** Exchange Rate: `1.2`
   
   **Result:**
   - ? Total Amount: `6000.00` (auto-calculated)

---

## ?? Sample Data in SubItemCode Table

| AutoSlNo | SubItemCode | SubItemName | Unit | Weight |
|----------|-------------|-------------|------|--------|
| 1 | ITM001 | Laptop Dell Inspiron 15 | PCS | 2.50 |
| 2 | ITM002 | Mouse Logitech Wireless | PCS | 0.15 |
| 3 | ITM003 | Keyboard Mechanical RGB | PCS | 0.80 |
| 4 | ITM004 | Monitor Samsung 24 inch | PCS | 3.20 |
| 5 | ITM005 | USB Cable Type-C | PCS | 0.05 |

---

## ?? Verification Checklist

Before testing, ensure:
- ? `StockDamageDB` database exists
- ? `Godown` table has 2 records
- ? `SubItemCode` table has 5 records
- ? Application builds successfully
- ? No JavaScript errors in browser console (F12)

**Quick Verify Script:**
```sql
-- Run this to verify both tables
-- File: StockDamage\Database\VerifyTables.sql

SELECT * FROM Godown;
SELECT * FROM SubItemCode;
```

---

## ?? UI Changes

### Warehouse Name Dropdown (Step 1)
```
Before: Empty dropdown
After:  ? Main Warehouse
        ? Secondary Warehouse
```

### Item Name Dropdown (Step 2)
```
Before: Empty dropdown
After:  ? Keyboard Mechanical RGB
        ? Laptop Dell Inspiron 15
        ? Monitor Samsung 24 inch
        ? Mouse Logitech Wireless
        ? USB Cable Type-C
```

### Auto-Fill Fields (Step 2)
```
When Item Selected:
  Item Code: ? Auto-filled
  Unit:      ? Auto-filled
```

---

## ??? Technologies Used

| Technology | Purpose |
|------------|---------|
| ASP.NET Core MVC | Backend framework |
| C# | Server-side programming |
| SQL Server | Database |
| ADO.NET | Database connectivity |
| jQuery | AJAX & DOM manipulation |
| Bootstrap | UI styling |
| HTML5 | Structure |

---

## ?? API Endpoint Created

### GET: `/Home/GetItemDetails`
**Purpose:** Fetch item details when dropdown changes

**Request:**
```
GET /Home/GetItemDetails?itemId=1
```

**Response:**
```json
{
  "success": true,
  "itemCode": "ITM001",
  "unit": "PCS",
  "weight": 2.50
}
```

---

## ?? Troubleshooting

### Problem: Dropdown is empty
**Solution:**
```sql
-- Check if data exists
SELECT COUNT(*) FROM SubItemCode WHERE IsActive = 1;
-- Should return: 5

-- If 0, run the insert script again:
-- File: CreateSubItemCodeTable.sql
```

### Problem: Item Code doesn't auto-fill
**Solution:**
1. Open Browser DevTools (F12)
2. Check Console tab for errors
3. Check Network tab - look for `/Home/GetItemDetails` call
4. Verify it returns status 200 and JSON data

### Problem: Build errors
**Solution:**
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

---

## ?? Files Modified in Step 2

| File | Status | Purpose |
|------|--------|---------|
| `Database\CreateSubItemCodeTable.sql` | ? Created | Table creation script |
| `Models\SubItemCode.cs` | ? Created | C# model |
| `Data\SubItemCodeRepository.cs` | ? Created | Database operations |
| `Controllers\HomeController.cs` | ? Updated | Added API endpoint |
| `Views\Home\StockDamage.cshtml` | ? Updated | Added jQuery script |
| `Views\Shared\_Layout.cshtml` | ? Updated | Added nav link |
| `Program.cs` | ? Updated | Dependency injection |

---

## ?? What's Next? (Step 3)

- [ ] Create Employee table and dropdown
- [ ] Add Batch Number functionality
- [ ] Implement Stock validation
- [ ] "Add" button to add rows to grid
- [ ] Edit/Delete functionality for grid
- [ ] Save to database functionality

---

## ? Success Indicators

You've successfully completed Step 2 if:

1. ? SubItemCode table exists with 5 items
2. ? Item Name dropdown shows all items
3. ? Selecting an item auto-fills Item Code
4. ? Selecting an item auto-fills Unit
5. ? Calculations work automatically
6. ? No console errors in browser (F12)
7. ? Navigation menu shows "Stock Damage" link
8. ? Build succeeds without errors

---

## ?? Need Help?

**Check These:**
1. SQL Server is running
2. Connection string in `appsettings.json` is correct
3. Both tables have data
4. jQuery is loaded (check browser console)
5. No red squiggly lines in Visual Studio

**Still stuck?** Check the detailed guide: `README_STEP2.md`

---

**?? Congratulations!** You've successfully implemented auto-population with database integration!
