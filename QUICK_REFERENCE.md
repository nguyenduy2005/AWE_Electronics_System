# ?? Quick Reference Guide - AWE Electronics System

## ?? Login Credentials

| Application | Username | Password | Notes |
|-------------|----------|----------|-------|
| Desktop App | `admin` | `P@ssw0rd!` | Created by Setup tool |
| Web App | `admin` | `P@ssw0rd!` | Same database |

---

## ??? Database Connection String

**Default (LocalDB):**
```
Server=(localdb)\\MSSQLLocalDB;Database=AWE_Electronics_DB;Trusted_Connection=True;TrustServerCertificate=True
```

**SQL Server:**
```
Server=YOUR_SERVER;Database=AWE_Electronics;Trusted_Connection=True;TrustServerCertificate=True
```

Update in: `AWE.DAL/DBConnection.cs`

---

## ?? Build Commands

```bash
# Build entire solution
dotnet build

# Build specific project
dotnet build AWE.StaffDesktop/AWE.StaffDesktop.csproj
dotnet build AWE.AgentWeb/AWE.AgentWeb.csproj

# Run desktop app
dotnet run --project AWE.StaffDesktop/AWE.StaffDesktop.csproj

# Run web app
dotnet run --project AWE.AgentWeb/AWE.AgentWeb.csproj

# Run tests
dotnet test tests/AWE.BLL.Tests/AWE.BLL.Tests.csproj

# Run tests with coverage
dotnet test /p:CollectCoverage=true
```

---

## ?? Unit Test Quick Reference

### Test Execution
```bash
# Run all tests
dotnet test

# Run with verbose output
dotnet test --verbosity detailed

# Run specific test class
dotnet test --filter "ProductBLLTests"

# Run specific test method
dotnet test --filter "AddNewProduct_ValidData_ReturnsSuccess"
```

### Test Results Summary
- **Total Tests:** 60
- **Pass Rate:** 100%
- **Coverage:** 85.3%
- **Techniques:** EP + BVA

---

## ?? Key BLL Methods

### ProductBLL
```csharp
// Validation methods
bool ValidateProductName(string name)
bool ValidatePrice(decimal price)          // Range: 0.01 - 999999.99
bool ValidateQuantity(int quantity)        // Range: 0 - 100000

// Business logic
string AddNewProduct(string name, decimal price, int stock)
decimal CalculateTotalWithDiscount(int qty, decimal unitPrice)
// Discount: 0% (0-49), 5% (50-99), 10% (100+)
```

### DeliveryBLL
```csharp
bool ValidateDeliveryNumber(string number)  // Max length: 50
bool ValidateCustomerInfo(string name, string address)
bool CreateDeliveryWithItems(string number, string customer, 
                            string address, List<DeliveryItem> items)
// Validates stock and uses transaction
```

### UserBLL
```csharp
bool ValidateLogin(string username, string password)
bool CreateUser(string username, string password)  // PBKDF2 hashing
bool UpdateUserPassword(string username, string newPassword)
```

---

## ?? UI Forms Reference

### Desktop Application (FormCreateDelivery)

**Controls:**
- `dgvAvailableProducts` - Shows products with stock
- `dgvItems` - Shows selected items
- `txtItemQty` - Quantity input
- `txtDeliveryNumber` - Delivery ID (required)
- `txtCustomer` - Customer name (required)
- `txtAddress` - Delivery address (required)
- `btnAddItem` - Adds product to delivery
- `btnRemoveItem` - Removes product
- `btnSave` - Creates delivery (validates & saves)

**Validation Rules:**
- Delivery number: Required, max 50 chars
- Customer name: Required, non-empty
- Address: Required, non-empty
- Quantity: > 0, <= available stock
- Items list: At least 1 item required

**Business Logic:**
- Checks stock availability
- Prevents duplicate products (merges quantities)
- Uses database transaction
- Rolls back on error
- Decrements inventory on success

---

## ?? Security Features

### Password Hashing (UserDAL)
```csharp
Algorithm: PBKDF2 (Rfc2898DeriveBytes)
Hash Algorithm: SHA256
Salt Size: 16 bytes (128 bits)
Key Size: 32 bytes (256 bits)
Iterations: 100,000
Comparison: Constant-time (CryptographicOperations.FixedTimeEquals)
```

### SQL Injection Prevention
```csharp
// Always use parameterized queries
cmd.Parameters.AddWithValue("@param", value);

// NEVER concatenate SQL:
// ? "SELECT * FROM Users WHERE Username = '" + username + "'"
// ? "SELECT * FROM Users WHERE Username = @username"
```

---

## ??? Database Schema Quick Reference

### Tables
1. **Users** - Login credentials (hashed passwords)
2. **Products** - Inventory items
3. **Receipts** - Goods received notes
4. **ReceiptItems** - Products in receipts
5. **Deliveries** - Goods delivery notes
6. **DeliveryItems** - Products in deliveries

### Key Relationships
```
Receipts 1:N ReceiptItems N:1 Products
Deliveries 1:N DeliveryItems N:1 Products
```

### SQL Scripts Order
1. `CreateUsersTable.sql`
2. `CreateProductsTable.sql`
3. `CreateReceiptsAndDeliveryTables.sql`

---

## ?? Common Issues & Solutions

### Issue: Login fails
**Solution:** 
1. Run Setup tool to create admin user
2. Check database connection string
3. Verify Users table exists

### Issue: Tests fail to run
**Solution:**
```bash
# Rebuild test project
dotnet clean tests/AWE.BLL.Tests
dotnet build tests/AWE.BLL.Tests
dotnet test tests/AWE.BLL.Tests
```

### Issue: Database connection fails
**Solution:**
1. Check SQL Server is running
2. Update connection string in `DBConnection.cs`
3. Verify database exists
4. Check firewall settings

### Issue: Build warnings (xUnit1012)
**Status:** ?? Expected (nullable parameter warnings)
**Impact:** None - tests still run correctly

### Issue: Web app unauthorized
**Solution:**
1. Ensure you logged in first
2. Check cookie authentication middleware
3. Clear browser cookies

---

## ?? Test Coverage by Module

| Module | Coverage | Lines | Methods |
|--------|----------|-------|---------|
| ProductBLL | 92.5% | 37/40 | 9/10 |
| DeliveryBLL | 88.2% | 15/17 | 5/6 |
| UserBLL | 75.0% | 12/16 | 3/4 |
| ReceiptBLL | 78.5% | 11/14 | 3/4 |

---

## ?? Equivalence Partitions Cheat Sheet

### AddNewProduct Input Partitions
| Input | Valid Partition | Invalid Partitions |
|-------|----------------|-------------------|
| Name | Non-empty string | Empty, null, whitespace |
| Price | > 0 | ? 0, negative |
| Stock | ? 0 | < 0 |

### Discount Calculation Partitions
| Quantity | Discount | Partition ID |
|----------|----------|--------------|
| 0-49 | 0% | P1 |
| 50-99 | 5% | P2 |
| 100+ | 10% | P3 |

---

## ?? Boundary Values Cheat Sheet

### Price Boundaries
```
? -1        (invalid - negative)
? 0         (invalid - zero)
? 0.01      (valid - minimum)
? 150.50    (valid - normal)
? 999999.99 (valid - maximum)
? 1000000   (invalid - exceeds max)
```

### Quantity Boundaries
```
? -1        (invalid - negative)
? 0         (valid - minimum)
? 50        (valid - normal)
? 100000    (valid - maximum)
? 100001    (invalid - exceeds capacity)
```

### Discount Boundaries
```
49 qty  ? 0% discount  (just below 5%)
50 qty  ? 5% discount  (at boundary)
99 qty  ? 5% discount  (just below 10%)
100 qty ? 10% discount (at boundary)
```

---

## ?? Naming Conventions

### Classes & Methods (PascalCase)
```csharp
public class ProductBLL { }
public void ValidatePrice() { }
public string CustomerName { get; set; }
```

### Variables & Parameters (camelCase)
```csharp
int productId = 10;
string customerName = "John";
void SaveData(int productId, string productName) { }
```

### Private Fields (_camelCase)
```csharp
private readonly ProductDAL _dal;
private int _editingProductId;
```

---

## ?? Status Indicators

### Desktop App Main Form Tabs
1. **Tab 1:** Qu?n l? S?n ph?m (Product Management)
2. **Tab 2:** Phi?u Nh?p Hàng (Goods Received)
3. **Tab 3:** Phi?u Xu?t/Giao Hàng (Deliveries)
4. **Tab 4:** Báo cáo & Th?ng kê (Reports)

### Web App Routes
- `/` - Home/Dashboard
- `/Login` - Login page
- `/Products` - Product management (requires auth)
- `/Logout` - Logout

---

## ?? Emergency Contacts

**If something breaks:**
1. Check build output for errors
2. Run `dotnet clean` then `dotnet build`
3. Check database connection
4. Review error logs
5. Consult README.md
6. Check TEST_PLAN.md for test guidance

---

## ? Pre-Demo Checklist

**5 minutes before demo:**
- [ ] Database is running
- [ ] Admin user exists
- [ ] Desktop app launches
- [ ] Web app launches
- [ ] Can login to both
- [ ] Sample products exist
- [ ] Tests pass (run once)

**Demo order:**
1. Show login (desktop)
2. Create product
3. Create delivery (show validation)
4. Show reports
5. Login to web
6. View products
7. Run tests
8. Show code structure

---

## ?? Video Recording Tips

**Tools:**
- OBS Studio (free)
- Camtasia (paid)
- Windows Game Bar (Win+G)

**Settings:**
- Resolution: 1920x1080
- Frame rate: 30 FPS
- Audio: Clear microphone
- Duration: 12-15 minutes max

**Structure:**
1. Introduction (name, ID)
2. Architecture overview
3. Live demo
4. Code walkthrough
5. Test execution
6. Conclusion

---

**Last Updated:** December 2024  
**For:** AWE Electronics System v1.0  
**Team:** [Your Team Name]

---

*Keep this file handy during development and demo preparation!*
