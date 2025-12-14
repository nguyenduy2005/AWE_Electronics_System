# AWE Electronics Online Store System

## ?? Project Overview
A comprehensive multi-tier inventory and order management system for AWE Electronics, featuring a Windows Forms desktop application for staff and an ASP.NET Razor Pages web application for agents and customers.

## ??? Architecture
- **3-Tier Architecture**
  - **Presentation Layer**: Windows Forms (Desktop), ASP.NET Razor Pages (Web)
  - **Business Logic Layer (BLL)**: Validation, business rules, calculations
  - **Data Access Layer (DAL)**: Database operations with parameterized queries

## ??? Technology Stack
- **.NET 10** (Latest framework)
- **C# 14.0**
- **Microsoft SQL Server** (Database)
- **Windows Forms** (Desktop UI)
- **ASP.NET Core Razor Pages** (Web UI)
- **xUnit** (Unit Testing)
- **Bootstrap 5** (Web styling)

## ?? Project Structure
```
AWE_Electronics_System/
??? AWE.DAL/                    # Data Access Layer
?   ??? DBConnection.cs         # Database connection management
?   ??? ProductDAL.cs           # Product data operations (with search/filter)
?   ??? OrderDAL.cs             # Order data operations
?   ??? CartDAL.cs              # Shopping cart operations
?   ??? DeliveryDAL.cs          # Delivery data operations
?   ??? ReceiptDAL.cs           # Receipt data operations
?   ??? UserDAL.cs              # User authentication (PBKDF2 hashing)
?   ??? ReportsDAL.cs           # Reports and statistics
?   ??? Scripts/                # SQL scripts
??? AWE.BLL/                    # Business Logic Layer
?   ??? ProductBLL.cs           # Product validation & search
?   ??? OrderBLL.cs             # Order management & validation
?   ??? CartBLL.cs              # Shopping cart logic
?   ??? CustomerBLL.cs          # Customer management
?   ??? PaymentBLL.cs           # Payment processing (COD, Bank, Momo, PayPal)
?   ??? DeliveryBLL.cs          # Delivery management
?   ??? ReceiptBLL.cs           # Receipt management
?   ??? UserBLL.cs              # User authentication wrapper
?   ??? ReportsBLL.cs           # Sales reports & statistics
??? AWE.StaffDesktop/           # Windows Forms Desktop App
?   ??? FormLogin.cs            # Login form
?   ??? Form1.cs                # Main dashboard (4 tabs with CRUD)
?   ??? FormCreateDelivery.cs   # Delivery creation form
?   ??? FormCreateReceipt.cs    # Receipt creation form
?   ??? UserSession.cs          # Session management
??? AWE.AgentWeb/               # ASP.NET Razor Pages Web App
?   ??? Pages/
?   ?   ??? Admin/              # Agent/Admin Portal
?   ?   ?   ??? Login.cshtml    # Admin login
?   ?   ?   ??? Dashboard.cshtml # Admin dashboard
?   ?   ?   ??? Products.cshtml # Product management (CRUD)
?   ?   ?   ??? Orders.cshtml   # Order management
?   ?   ?   ??? Reports.cshtml  # Statistics dashboard
?   ?   ?   ??? SeedImages.cshtml # Image management
?   ?   ??? Shop/               # Customer Shop
?   ?   ?   ??? Index.cshtml    # Shop homepage
?   ?   ?   ??? Catalog.cshtml  # Product catalog with filters
?   ?   ?   ??? ProductDetail.cshtml # Product details
?   ?   ?   ??? Cart.cshtml     # Shopping cart
?   ?   ?   ??? Checkout.cshtml # Checkout process
?   ?   ?   ??? Payment/        # Payment methods
?   ?   ?   ??? MyOrders.cshtml # Customer orders
?   ?   ?   ??? Profile.cshtml  # Customer profile
?   ?   ??? Index.cshtml        # Main landing page
?   ??? Services/               # Web services
?   ??? wwwroot/                # Static files
??? tools/
?   ??? Setup/                  # Database setup console app
??? tests/
    ??? AWE.BLL.Tests/          # Unit tests (xUnit) - 111 tests
```

## ?? Quick Start

### Prerequisites
1. **Visual Studio 2022** (or later) with .NET 10 SDK
2. **SQL Server 2019** (or later) / SQL Server Express

### Database Setup
```bash
cd tools/Setup
dotnet run
```
This will automatically create the database and admin user.

### Running the Applications

**Desktop App (Staff):**
```bash
cd AWE.StaffDesktop
dotnet run
```
- **Login:** `admin` / `123`

**Web App (Agent & Customer):**
```bash
cd AWE.AgentWeb
dotnet run
```
- **Admin Portal:** http://localhost:5000/Admin/Login (`admin` / `123`)
- **Customer Shop:** http://localhost:5000/Shop/Catalog

## ? Features

### ??? Staff Desktop Application

| Feature | Description |
|---------|-------------|
| **Product Management** | CRUD operations with CREATE, UPDATE, DELETE, CLEAR buttons |
| **Goods Received** | Create receipts from suppliers |
| **Delivery Notes** | Create delivery notes for customers |
| **Reports** | Sales by date range, monthly, inventory stock |

### ?? Agent Web Application

| Feature | Description |
|---------|-------------|
| **Admin Dashboard** | Overview statistics, quick actions |
| **Product Management** | CRUD with image upload |
| **Order Management** | View, filter, update status |
| **Reports & Statistics** | Top products, revenue, charts |

### ?? Customer Shop

| Feature | Description |
|---------|-------------|
| **Product Catalog** | Search, filter by price, pagination |
| **Shopping Cart** | Add, update quantity, remove |
| **Checkout** | Customer information, order review |
| **Payment Methods** | COD, Bank Transfer, Momo, PayPal |
| **Order Tracking** | View order history and status |
| **Customer Profile** | Update personal information |

### ?? Security Features
- ?? **PBKDF2 password hashing** with salt (100,000 iterations)
- ?? **Parameterized SQL queries** (prevents SQL injection)
- ?? **Cookie-based authentication**
- ?? **Role-based authorization** (Admin, Customer)
- ?? **Login attempt limiting**

## ?? Testing

### Run All Tests
```bash
cd tests/AWE.BLL.Tests
dotnet test
```

### Test Results
```
Total tests: 111
Passed: 111
Failed: 0
```

### Test Coverage

| BLL Class | Tests | EP | BVA |
|-----------|-------|----|----|
| `ProductBLL` | 25+ | ? | ? |
| `OrderBLL` | 15+ | ? | ? |
| `CartBLL` | 10+ | ? | ? |
| `PaymentBLL` | 20+ | ? | ? |
| `CustomerBLL` | 10+ | ? | ? |
| `DeliveryBLL` | 12+ | ? | ? |
| `UserBLL` | 12+ | ? | ? |
| `ReportsBLL` | 8+ | ? | ? |

## ?? Login Credentials

| Application | Username | Password | Role |
|-------------|----------|----------|------|
| Desktop App | admin | 123 | Staff |
| Web Admin | admin | 123 | Agent |
| Web Shop | (Register new) | - | Customer |

## ?? Project Status

| Component | Status |
|-----------|--------|
| Build | ? Successful |
| Unit Tests | ? 111/111 Passed |
| Desktop App | ? Complete |
| Web Admin | ? Complete |
| Customer Shop | ? Complete |
| Payment System | ? Complete |
| Database | ? Complete |

---

**Last Updated**: December 2024  
**Version**: 2.0.0  
**Test Status**: ? 111/111 Tests Passing
