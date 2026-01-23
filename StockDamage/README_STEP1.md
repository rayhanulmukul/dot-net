# Stock Damage Page - Step 1 Implementation Guide

## ? What Has Been Implemented

### 1. Database Table Creation
- **File**: `StockDamage\Database\CreateGodownTable.sql`
- **Table Name**: `Godown`
- **Fields**: 
  - `GodownNo` (INT, Primary Key, Auto-increment)
  - `GodownName` (NVARCHAR(100), NOT NULL)
  - `AutoSlNo` (INT, NOT NULL)
- **Sample Data**: Two warehouse entries added

### 2. Model Class
- **File**: `StockDamage\Models\Godown.cs`
- Represents the Godown table structure in C#

### 3. Data Access Layer
- **File**: `StockDamage\Data\GodownRepository.cs`
- Methods:
  - `GetAllGodowns()` - Retrieves all warehouses
  - `GetGodownByNo(int godownNo)` - Retrieves a specific warehouse by ID

### 4. Configuration
- **File**: `StockDamage\appsettings.json`
- Added connection string for SQL Server database

### 5. Dependency Injection
- **File**: `StockDamage\Program.cs`
- Registered `GodownRepository` as a scoped service

### 6. Controller Updates
- **File**: `StockDamage\Controllers\HomeController.cs`
- Injected `GodownRepository`
- Populated ViewBag with warehouse data for dropdown

### 7. View Updates
- **File**: `StockDamage\Views\Home\StockDamage.cshtml`
- Warehouse Name dropdown now populated from database

## ?? How to Run

### Step 1: Create the Database
1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance
3. Create a new database named `StockDamageDB`:
   ```sql
   CREATE DATABASE StockDamageDB;
   ```

### Step 2: Execute the SQL Script
1. Open the file: `StockDamage\Database\CreateGodownTable.sql`
2. Execute the script in SSMS against the `StockDamageDB` database
3. Verify the data:
   ```sql
   SELECT * FROM Godown;
   ```
   You should see:
   - Main Warehouse (GodownNo: 1)
   - Secondary Warehouse (GodownNo: 2)

### Step 3: Update Connection String (if needed)
If your SQL Server has different settings, update `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=StockDamageDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
}
```

Common connection strings:
- **Windows Authentication**: `Server=localhost;Database=StockDamageDB;Trusted_Connection=True;TrustServerCertificate=True;`
- **SQL Authentication**: `Server=localhost;Database=StockDamageDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;`

### Step 4: Run the Application
1. Press `F5` or run:
   ```bash
   dotnet run
   ```
2. Navigate to: `https://localhost:PORT/Home/StockDamage`
3. The **Warehouse Name** dropdown should now show:
   - Main Warehouse
   - Secondary Warehouse

## ?? NuGet Packages Installed
- `System.Data.SqlClient` (v4.9.0) - For SQL Server connectivity

## ?? Verification Checklist
- ? Godown table created in SQL Server
- ? Two sample records inserted
- ? Application builds successfully
- ? Warehouse dropdown populated with database values
- ? Connection string configured

## ?? Troubleshooting

### Issue: "Cannot open database" error
**Solution**: Make sure the database `StockDamageDB` is created and the connection string is correct.

### Issue: "Login failed for user"
**Solution**: 
- For Windows Authentication, ensure `Trusted_Connection=True`
- For SQL Authentication, provide valid `User Id` and `Password`

### Issue: Dropdown is empty
**Solution**: 
- Check if the SQL script was executed successfully
- Verify data exists: `SELECT * FROM Godown;`
- Check the connection string in `appsettings.json`

## ?? Next Steps
- Implement Item dropdown population
- Add Employee dropdown population
- Implement Add/Edit/Delete functionality for the grid
- Add form validation
- Implement Save functionality to persist data

## ?? Project Structure
```
StockDamage/
??? Controllers/
?   ??? HomeController.cs (Updated)
??? Data/
?   ??? GodownRepository.cs (New)
??? Database/
?   ??? CreateGodownTable.sql (New)
??? Models/
?   ??? Godown.cs (New)
?   ??? StockDamageViewModel.cs
??? Views/
?   ??? Home/
?       ??? StockDamage.cshtml (Updated)
??? appsettings.json (Updated)
??? Program.cs (Updated)
```
