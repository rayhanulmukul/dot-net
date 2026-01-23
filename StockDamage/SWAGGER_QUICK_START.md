# ?? Swagger Quick Start Guide

## ? Swagger Implementation Complete!

Your Stock Damage Management System now has **full Swagger/OpenAPI documentation**.

---

## ?? What's Been Added

### **1. NuGet Packages**
- ? `Swashbuckle.AspNetCore` (v10.1.0)

### **2. Configuration**
- ? XML documentation enabled in `.csproj`
- ? Swagger services registered in `Program.cs`
- ? Swagger UI configured with custom settings
- ? XML comments added to all API endpoints

### **3. Documentation**
- ? `SWAGGER_DOCUMENTATION.md` - Complete guide
- ? Updated `README.md` with Swagger section
- ? API Docs link added to navigation menu

---

## ?? How to Access

### **Step 1: Run the Application**
```bash
dotnet run
```

### **Step 2: Open Swagger UI**
Click one of these links:

**Option 1: From Navigation Menu**
- Open `https://localhost:5001`
- Click **"API Docs ??"** in the top menu

**Option 2: Direct URL**
```
https://localhost:5001/api-docs
```

**Option 3: Alternative URL**
```
https://localhost:5001/swagger
```

---

## ?? Quick Demo

### **Test Your First API Call**

1. **Open Swagger UI**: `https://localhost:5001/api-docs`

2. **Find "GET /Home/GetItemDetails"**

3. **Click "Try it out"**

4. **Enter Parameters:**
   - `itemId`: `1`

5. **Click "Execute"**

6. **See Response:**
   ```json
   {
     "success": true,
     "itemCode": "ITM001",
     "unit": "PCS",
     "weight": 2.5
   }
   ```

---

## ?? Available Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/Home/GetItemDetails` | Get item code, unit, weight |
| GET | `/Home/GetStockQuantity` | Get available stock |
| GET | `/Home/GetConversionRate` | Get currency exchange rate |
| GET | `/Home/GenerateVoucherNo` | Generate unique voucher |
| POST | `/Home/SaveStockDamage` | Save damage entry |

---

## ?? Key Features

### **Interactive Testing**
- ? Test APIs directly from browser
- ? No Postman needed
- ? Real-time results
- ? Automatic request formatting

### **Complete Documentation**
- ? XML comments for all endpoints
- ? Parameter descriptions
- ? Response schemas
- ? Example requests

### **Export Capability**
- ? Download OpenAPI JSON
- ? Import to Postman
- ? Share with team
- ? Generate client SDKs

---

## ?? Usage Examples

### **Example 1: Get Item Details**
```http
GET /Home/GetItemDetails?itemId=1
```

### **Example 2: Check Stock**
```http
GET /Home/GetStockQuantity?itemCode=ITM001&warehouseId=1
```

### **Example 3: Get Currency Rate**
```http
GET /Home/GetConversionRate?currencyId=2
```

### **Example 4: Save Stock Damage**
```http
POST /Home/SaveStockDamage
Content-Type: application/json

{
  "voucherNo": "SD-20260123-201530",
  "damageDate": "2026-01-23",
  "godownNo": 1,
  "employeeId": 1,
  "drACHead": "Stock Damage",
  "comments": "Test",
  "totalAmount": 5000,
  "details": [
    {
      "subItemCode": "ITM001",
      "batchNo": "NA",
      "currencyId": 1,
      "quantity": 10,
      "rate": 500,
      "amountInBDT": 5000,
      "exchangeRate": 1.0,
      "totalAmount": 5000
    }
  ]
}
```

---

## ?? Export to Postman

### **Method 1: Import from URL**
1. Open Postman
2. Click **Import**
3. Select **Link**
4. Paste: `https://localhost:5001/swagger/v1/swagger.json`
5. Click **Continue**

### **Method 2: Download File**
1. Open: `https://localhost:5001/swagger/v1/swagger.json`
2. Save the JSON file
3. In Postman: Import ? Upload Files
4. Select the downloaded JSON file

---

## ?? Swagger UI Features

### **Navigation**
- **Expand/Collapse**: Click endpoint to view details
- **Models**: View all data models at bottom
- **Servers**: See base URLs

### **Testing**
- **Try it out**: Enable test mode
- **Parameters**: Fill in required fields
- **Execute**: Send request
- **Clear**: Reset form

### **Responses**
- **Status Code**: 200, 400, etc.
- **Response Body**: JSON data
- **Headers**: Response headers
- **Duration**: Request time

---

## ?? Detailed Documentation

For comprehensive documentation, see:
- **[SWAGGER_DOCUMENTATION.md](SWAGGER_DOCUMENTATION.md)** - Full guide
- **[README.md](README.md)** - Project overview

---

## ?? Troubleshooting

### **Issue: Can't access /api-docs**
**Solution:**
```bash
# Make sure app is running
dotnet run

# Check this URL works
https://localhost:5001

# Then try
https://localhost:5001/api-docs
```

### **Issue: No endpoints showing**
**Solution:**
1. Check `Program.cs` has `app.UseSwagger()`
2. Rebuild project: `dotnet build`
3. Restart application

### **Issue: XML comments not visible**
**Solution:**
1. Check `.csproj` has:
   ```xml
   <GenerateDocumentationFile>true</GenerateDocumentationFile>
   ```
2. Rebuild: `dotnet clean && dotnet build`
3. Check `bin/Debug/net10.0/StockDamage.xml` exists

---

## ? Verification Checklist

Before using Swagger, verify:

- [x] Application builds successfully
- [x] Database is running with data
- [x] Navigate to `https://localhost:5001/api-docs`
- [x] See "Stock Damage Management API" title
- [x] See 5 API endpoints listed
- [x] Can expand and view endpoint details
- [x] "Try it out" button works
- [x] Can execute test requests

---

## ?? Next Steps

1. **Test Each Endpoint**: Try all 5 APIs in Swagger
2. **Export to Postman**: Create a collection
3. **Share with Team**: Send `/swagger/v1/swagger.json` URL
4. **Integrate Frontend**: Use OpenAPI spec to generate clients
5. **Add Authentication**: Secure your APIs (future)

---

## ?? Need Help?

- **Swagger Documentation**: [SWAGGER_DOCUMENTATION.md](SWAGGER_DOCUMENTATION.md)
- **Project README**: [README.md](README.md)
- **Troubleshooting**: [TROUBLESHOOTING.md](TROUBLESHOOTING.md)
- **GitHub**: https://github.com/rayhanulmukul/dot-net

---

**?? Congratulations!** Your API is now fully documented with Swagger/OpenAPI!

**Status**: ? Complete  
**Build**: ? Success  
**Swagger**: ? Working  

**Access now**: `https://localhost:5001/api-docs`
