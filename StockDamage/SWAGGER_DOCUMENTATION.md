# ?? Swagger/OpenAPI Documentation Guide

## Stock Damage Management System API Documentation

Your Stock Damage Management System now has **complete Swagger/OpenAPI documentation** for all API endpoints.

---

## ?? Accessing Swagger UI

### **Step 1: Run the Application**
```bash
dotnet run
```

### **Step 2: Open Swagger UI**
Navigate to one of these URLs in your browser:

**Primary URL:**
```
https://localhost:5001/api-docs
```

**Alternative URL:**
```
https://localhost:5001/swagger
```

---

## ?? Available API Endpoints

### **1. GET /Home/GetItemDetails**
**Description:** Retrieves item details including item code, unit, and weight

**Parameters:**
- `itemId` (query, integer, required) - The ID of the item from SubItemCode table

**Response:**
```json
{
  "success": true,
  "itemCode": "ITM001",
  "unit": "PCS",
  "weight": 2.5
}
```

**Try it in Swagger:**
1. Expand the `GET /Home/GetItemDetails` endpoint
2. Click "Try it out"
3. Enter `itemId`: `1`
4. Click "Execute"

---

### **2. GET /Home/GetStockQuantity**
**Description:** Retrieves available stock quantity for a specific item in a warehouse

**Parameters:**
- `itemCode` (query, string, required) - The item code from SubItemCode table
- `warehouseId` (query, integer, required) - The warehouse/godown ID

**Response:**
```json
{
  "success": true,
  "stockQuantity": 50.0
}
```

**Try it in Swagger:**
1. Expand the `GET /Home/GetStockQuantity` endpoint
2. Click "Try it out"
3. Enter `itemCode`: `ITM001`
4. Enter `warehouseId`: `1`
5. Click "Execute"

---

### **3. GET /Home/GetConversionRate**
**Description:** Retrieves currency conversion rate details

**Parameters:**
- `currencyId` (query, integer, required) - The ID of the currency

**Response:**
```json
{
  "success": true,
  "conversionRate": 110.5000,
  "currencyName": "USD",
  "currencySymbol": "$"
}
```

**Try it in Swagger:**
1. Expand the `GET /Home/GetConversionRate` endpoint
2. Click "Try it out"
3. Enter `currencyId`: `2`
4. Click "Execute"

---

### **4. GET /Home/GenerateVoucherNo**
**Description:** Generates a unique voucher number for stock damage entry

**Parameters:** None

**Response:**
```json
{
  "success": true,
  "voucherNo": "SD-20260123-201530"
}
```

**Try it in Swagger:**
1. Expand the `GET /Home/GenerateVoucherNo` endpoint
2. Click "Try it out"
3. Click "Execute"

---

### **5. POST /Home/SaveStockDamage**
**Description:** Saves stock damage entry with all line items to the database

**Content-Type:** `application/json`

**Request Body:**
```json
{
  "voucherNo": "SD-20260123-201530",
  "damageDate": "2026-01-23",
  "godownNo": 1,
  "employeeId": 1,
  "drACHead": "Stock Damage",
  "comments": "Damaged items from warehouse",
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

**Response (Success):**
```json
{
  "success": true,
  "message": "Stock damage saved successfully",
  "stockDamageId": 1
}
```

**Response (Error):**
```json
{
  "success": false,
  "message": "No items to save. Please add items first."
}
```

**Try it in Swagger:**
1. Expand the `POST /Home/SaveStockDamage` endpoint
2. Click "Try it out"
3. Modify the JSON request body
4. Click "Execute"

---

## ?? Swagger UI Features

### **Interactive Testing**
- **Try it out**: Test APIs directly from the browser
- **Execute**: Send real requests to your running application
- **Response preview**: See actual response data
- **Status codes**: View HTTP status codes (200, 400, etc.)

### **Schema Documentation**
- **Request schemas**: See expected request format
- **Response schemas**: See response format
- **Data types**: View parameter types (int, string, decimal, etc.)
- **Required fields**: Marked with *

### **Examples**
- **Sample requests**: Pre-filled example data
- **Sample responses**: Example response formats
- **Multiple scenarios**: Success and error cases

---

## ?? API Documentation Details

### **Base Information**
- **Title**: Stock Damage Management API
- **Version**: v1
- **Description**: ASP.NET Core Web API for managing stock damage entries in warehouses with multi-currency support
- **Contact**: Development Team
- **GitHub**: https://github.com/rayhanulmukul/dot-net

### **Schemes**
- HTTPS (recommended)
- HTTP

### **Content Types**
- **Produces**: `application/json`
- **Consumes**: `application/json`

---

## ?? Authentication (Future Enhancement)

Currently, the API does not require authentication. To add authentication:

```csharp
// Program.cs
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new()
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });

    options.AddSecurityRequirement(new()
    {
        {
            new()
            {
                Reference = new()
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[]{}
        }
    });
});
```

---

## ?? Testing with Swagger

### **Scenario 1: Get Item Details**
1. Navigate to `/api-docs`
2. Find `GET /Home/GetItemDetails`
3. Click "Try it out"
4. Enter `itemId`: `1`
5. Click "Execute"
6. **Expected Result**: Returns laptop details (ITM001, PCS, 2.5 kg)

### **Scenario 2: Check Stock**
1. Find `GET /Home/GetStockQuantity`
2. Click "Try it out"
3. Enter `itemCode`: `ITM001`, `warehouseId`: `1`
4. Click "Execute"
5. **Expected Result**: Returns stock quantity (50.00)

### **Scenario 3: Save Stock Damage**
1. First, get a voucher number from `GET /Home/GenerateVoucherNo`
2. Find `POST /Home/SaveStockDamage`
3. Click "Try it out"
4. Update the JSON with the voucher number
5. Click "Execute"
6. **Expected Result**: Success message with stock damage ID

---

## ?? Export OpenAPI Specification

### **JSON Format**
```
https://localhost:5001/swagger/v1/swagger.json
```

### **Use Cases:**
- Import into Postman
- Generate client SDKs
- Share with frontend developers
- API documentation generation

---

## ??? Customization

### **Change Swagger URL**
Edit `Program.cs`:
```csharp
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "docs"; // Access at /docs instead of /api-docs
});
```

### **Customize Theme**
```csharp
app.UseSwaggerUI(options =>
{
    options.InjectStylesheet("/swagger-ui/custom.css");
});
```

### **Add More Endpoints**
Add XML comments to your controller methods:
```csharp
/// <summary>
/// Your endpoint description
/// </summary>
/// <param name="id">Parameter description</param>
/// <returns>Return description</returns>
/// <response code="200">Success description</response>
[HttpGet]
public JsonResult YourMethod(int id)
{
    // Implementation
}
```

---

## ?? API Versioning (Future Enhancement)

To support multiple API versions:

```csharp
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Stock Damage API", Version = "v1" });
    options.SwaggerDoc("v2", new() { Title = "Stock Damage API", Version = "v2" });
});
```

---

## ?? Integration with Other Tools

### **Postman**
1. Open Postman
2. Import ? Link
3. Enter: `https://localhost:5001/swagger/v1/swagger.json`
4. Collection created automatically

### **Insomnia**
1. Open Insomnia
2. Import/Export ? Import Data ? From URL
3. Enter: `https://localhost:5001/swagger/v1/swagger.json`

### **VS Code REST Client**
Create a `.http` file:
```http
### Get Item Details
GET https://localhost:5001/Home/GetItemDetails?itemId=1

### Save Stock Damage
POST https://localhost:5001/Home/SaveStockDamage
Content-Type: application/json

{
  "voucherNo": "SD-20260123-201530",
  "damageDate": "2026-01-23",
  "godownNo": 1,
  "employeeId": 1,
  "drACHead": "Stock Damage",
  "totalAmount": 5000.00,
  "details": [...]
}
```

---

## ?? Troubleshooting

### **Issue: Swagger UI not loading**
**Solution:**
```csharp
// Ensure these are in Program.cs
app.UseSwagger();
app.UseSwaggerUI();
```

### **Issue: XML comments not showing**
**Solution:**
1. Check `StockDamage.csproj` has:
```xml
<GenerateDocumentationFile>true</GenerateDocumentationFile>
```
2. Rebuild the project
3. Check `bin/Debug/net10.0/StockDamage.xml` exists

### **Issue: 404 on Swagger endpoint**
**Solution:**
- Try `https://localhost:5001/swagger` instead of `/api-docs`
- Check application is running
- Verify Swagger middleware is added before `app.Run()`

---

## ?? Additional Resources

- [Swagger Official Documentation](https://swagger.io/docs/)
- [Swashbuckle GitHub](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- [ASP.NET Core OpenAPI](https://learn.microsoft.com/en-us/aspnet/core/web-api/openapi)

---

## ? Quick Reference

| Action | URL |
|--------|-----|
| Swagger UI | `https://localhost:5001/api-docs` |
| OpenAPI JSON | `https://localhost:5001/swagger/v1/swagger.json` |
| Main Application | `https://localhost:5001` |
| Stock Damage Page | `https://localhost:5001/Home/StockDamage` |

---

**Last Updated:** 2026-01-23  
**Version:** 1.0.0  
**Status:** ? Fully Implemented
