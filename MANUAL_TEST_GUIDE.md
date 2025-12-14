# AWE Electronics - Manual Test Guide

## ?? Test Checklist

### Prerequisites
- [ ] SQL Server running
- [ ] Database setup completed (`tools/Setup/dotnet run`)
- [ ] Admin user created (`admin` / `123`)

---

## ??? DESKTOP APP TESTS (AWE.StaffDesktop)

### Start Desktop App
```bash
cd AWE.StaffDesktop
dotnet run
```

### TC-D01: Login
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Enter username: `admin` | Username field populated |
| 2 | Enter password: `123` | Password field shows dots |
| 3 | Click "Login" | Main form opens, shows "Welcome, admin" |

### TC-D02: Login - Invalid Credentials
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Enter username: `wrong` | Username field populated |
| 2 | Enter password: `wrong` | Password field shows dots |
| 3 | Click "Login" | Error message: "Invalid username or password" |

---

### TC-D03: Product Management - CREATE
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Go to "Product Management" tab | Product list displayed |
| 2 | Click on any existing product row | Data loads into textboxes |
| 3 | Change Product Name to "Test Product 123" | Name field updated |
| 4 | Change Price to "999.99" | Price field updated |
| 5 | Change Quantity to "50" | Quantity field updated |
| 6 | Click "? CREATE" | Success message, NEW product added to list |
| 7 | Verify original product unchanged | Original product still exists |

### TC-D04: Product Management - UPDATE
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click on a product row | Data loads into textboxes |
| 2 | Change Product Name to "Updated Name" | Name field updated |
| 3 | Click "?? UPDATE" | Success message, product updated in list |
| 4 | Verify other products unchanged | Only selected product modified |

### TC-D05: Product Management - DELETE
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click on a product row | Row selected |
| 2 | Click "??? DELETE" | Confirmation dialog appears |
| 3 | Click "Yes" | Product removed from list |

### TC-D06: Product Management - CLEAR
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click on a product row | Data loads into textboxes |
| 2 | Click "?? CLEAR" | All textboxes cleared, row deselected |

### TC-D07: Product Management - Validation
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Clear Product Name, click CREATE | Error: "Product name is required" |
| 2 | Enter invalid price "abc", click CREATE | Error: "Please enter a valid price" |
| 3 | Enter negative quantity "-5", click CREATE | Error: "Please enter a valid quantity" |

---

### TC-D08: Goods Received - Create Receipt
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Go to "Goods Received" tab | Receipt list displayed |
| 2 | Click "? New Receipt" | Dialog opens |
| 3 | Select a product, enter Quantity: 10, Price: 100 | Item details entered |
| 4 | Click "Add Item" | Item added to list |
| 5 | Enter Receipt Number, Supplier Name | Fields populated |
| 6 | Click "Save Receipt" | Success, dialog closes |
| 7 | Verify product quantity increased | Stock updated |

### TC-D09: Delivery Notes - Create Delivery
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Go to "Delivery Notes" tab | Delivery list displayed |
| 2 | Click "? New Delivery" | Dialog opens |
| 3 | Select product, enter Quantity: 5 | Item details entered |
| 4 | Click "Add Item" | Item added to list |
| 5 | Enter Order Number, Customer, Address | Fields populated |
| 6 | Click "Save Delivery Note" | Success, dialog closes |
| 7 | Verify product quantity decreased | Stock updated |

### TC-D10: Reports
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Go to "Reports & Statistics" tab | Report dropdown shown |
| 2 | Select "By Date Range" | Date pickers appear |
| 3 | Select dates and confirm | Report data displayed |
| 4 | Select "Inventory Stock" | All products with stock shown |

---

## ?? WEB APP TESTS (AWE.AgentWeb)

### Start Web App
```bash
cd AWE.AgentWeb
dotnet run
```
- **Admin Portal:** http://localhost:5000/Admin/Login
- **Shop:** http://localhost:5000/Shop/Catalog

---

## ADMIN PORTAL TESTS

### TC-W01: Admin Login
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Go to http://localhost:5000/Admin/Login | Login page shown |
| 2 | Enter username: `admin`, password: `123` | Fields populated |
| 3 | Click "Login" | Dashboard page shown |

### TC-W02: Admin Dashboard
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | After login, view dashboard | Statistics cards shown |
| 2 | Verify Total Products count | Matches database |
| 3 | Verify Pending Orders count | Shows pending orders |
| 4 | Click quick action buttons | Navigate to respective pages |

### TC-W03: Admin - Product Management
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Products" in sidebar | Product list shown |
| 2 | Click "Add New" | Edit form opens |
| 3 | Fill Name, Price, Quantity | Fields populated |
| 4 | Upload an image | Image preview shown |
| 5 | Click "Save Product" | Product added, redirected to list |
| 6 | Click "Edit" on a product | Edit form with data |
| 7 | Modify and save | Product updated |
| 8 | Click "Delete" on a product | Confirmation, then deleted |

### TC-W04: Admin - Image Upload
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Edit a product | Edit form shown |
| 2 | Click "Choose File" | File picker opens |
| 3 | Select image (JPG/PNG, <5MB) | Preview shown |
| 4 | Click "Save Product" | Image saved, displayed in list |

### TC-W05: Admin - Order Management
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Orders" in sidebar | Order list shown |
| 2 | Filter by status | Filtered results |
| 3 | Click on an order | Order details shown |
| 4 | Change order status | Status updated |

### TC-W06: Admin - Reports
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Reports" in sidebar | Reports page shown |
| 2 | View Top 5 Products | Chart/table displayed |
| 3 | View Revenue statistics | Numbers shown |
| 4 | View Low Stock alerts | Products with low stock listed |

---

## CUSTOMER SHOP TESTS

### TC-S01: Browse Catalog
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Go to http://localhost:5000/Shop/Catalog | Product grid shown |
| 2 | Search for "iPhone" | Filtered results |
| 3 | Set price filter $500-$1000 | Products in range shown |
| 4 | Click pagination | Next page loaded |

### TC-S02: Product Detail
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click on a product | Detail page shown |
| 2 | View product name, price, description | All info displayed |
| 3 | View stock status | In Stock/Out of Stock shown |
| 4 | Select quantity | Dropdown works |
| 5 | Click "Add to Cart" | Added to cart (or login required) |

### TC-S03: Customer Registration
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Register" | Registration form shown |
| 2 | Fill all fields | Fields populated |
| 3 | Click "Register" | Account created, logged in |

### TC-S04: Customer Login
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Login" | Login form shown |
| 2 | Enter email and password | Fields populated |
| 3 | Click "Login" | Logged in, redirected |

### TC-S05: Shopping Cart
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Add products to cart | Cart updated |
| 2 | Go to Cart page | Products listed with totals |
| 3 | Change quantity | Subtotal updated |
| 4 | Remove item | Item removed |
| 5 | View total | Correct total shown |

### TC-S06: Checkout Process
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Checkout" from cart | Checkout form shown |
| 2 | Fill shipping info | Fields populated |
| 3 | Click "Continue to Payment" | Payment page shown |

### TC-S07: Payment - Cash on Delivery
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Select "Cash on Delivery" | COD page shown |
| 2 | Click "Confirm Order" | Order created, success page |
| 3 | View order number | Order number displayed |

### TC-S08: Payment - Bank Transfer
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Select "Bank Transfer" | Bank info shown |
| 2 | View bank account details | Account number, bank name shown |
| 3 | Click "I have transferred" | Order created as pending |

### TC-S09: Payment - Momo
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Select "Momo" | Momo page shown |
| 2 | Enter phone number | Field populated |
| 3 | Enter OTP (123456 for test) | OTP entered |
| 4 | Confirm | Order created |

### TC-S10: Payment - PayPal
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Select "PayPal" | PayPal simulation shown |
| 2 | Enter email | Field populated |
| 3 | Click "Pay with PayPal" | Order created |

### TC-S11: Order History
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "My Orders" | Order list shown |
| 2 | View order status | Status displayed |
| 3 | Click on an order | Order details shown |

### TC-S12: Customer Profile
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Profile" | Profile form shown |
| 2 | Update name, phone, address | Fields updated |
| 3 | Click "Save" | Changes saved |

---

## ?? SECURITY TESTS

### TC-SEC01: SQL Injection Prevention
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | In search box, enter: `'; DROP TABLE Products;--` | No error, safe search |
| 2 | In login, enter: `admin'--` | Login fails, no error |

### TC-SEC02: Password Security
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Check database Users table | Password is hashed, not plain text |

### TC-SEC03: Authorization
| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Without login, go to /Admin/Dashboard | Redirected to login |
| 2 | Without login, go to /Shop/Cart | Redirected to login |

---

## ? Test Summary

| Category | Total Tests | Pass | Fail |
|----------|-------------|------|------|
| Desktop - Login | 2 | | |
| Desktop - Products | 5 | | |
| Desktop - Receipts | 1 | | |
| Desktop - Delivery | 1 | | |
| Desktop - Reports | 1 | | |
| Admin - Login | 1 | | |
| Admin - Dashboard | 1 | | |
| Admin - Products | 2 | | |
| Admin - Orders | 1 | | |
| Admin - Reports | 1 | | |
| Shop - Catalog | 2 | | |
| Shop - Cart | 1 | | |
| Shop - Checkout | 1 | | |
| Shop - Payment | 4 | | |
| Shop - Orders | 1 | | |
| Shop - Profile | 1 | | |
| Security | 3 | | |
| **TOTAL** | **29** | | |

---

## ?? Notes

- Test OTP for Momo: `123456`
- Test PayPal email: any valid email format
- Admin credentials: `admin` / `123`
- All tests should be run in order for data consistency
