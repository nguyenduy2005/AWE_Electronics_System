# Test Plan & Documentation
## AWE Electronics Online Store System

---

## 1. Test Plan Overview

### 1.1 Purpose
This test plan defines the testing approach for the AWE Electronics system, focusing on unit testing of Business Logic Layer (BLL) components using Equivalence Partitioning (EP) and Boundary Value Analysis (BVA) techniques.

### 1.2 Scope
- **In Scope**: BLL validation methods, calculation logic, business rules
- **Out of Scope**: UI testing (covered in Manual Test Guide)

### 1.3 Test Environment
- **Framework**: xUnit
- **Language**: C# 14.0
- **.NET Version**: .NET 10
- **IDE**: Visual Studio 2022

### 1.4 Test Results Summary
```
Total Tests: 111
Passed: 111
Failed: 0
Success Rate: 100%
```

---

## 2. Test Techniques Applied

### 2.1 Equivalence Partitioning (EP)

**Definition**: Dividing input data into equivalent classes where test cases can be derived.

### 2.2 Boundary Value Analysis (BVA)

**Definition**: Testing at the boundaries between partitions, as errors often occur at boundary values.

---

## 3. Test Cases by Module

### 3.1 ProductBLL Test Cases (25+ tests)

#### EP Applied:
| Partition | Description | Test Values | Expected |
|-----------|-------------|-------------|----------|
| EP1 | Valid inputs | ("Product", 100, 10) | Success |
| EP2 | Empty/null name | ("", 100, 10) | Error |
| EP3 | Price <= 0 | ("Product", 0, 10) | Error |
| EP4 | Quantity < 0 | ("Product", 100, -1) | Error |

#### BVA Applied:
| Boundary | Test Value | Expected | Rationale |
|----------|------------|----------|-----------|
| Price below min | -0.01 | False | Negative price |
| Price at min invalid | 0.00 | False | Zero not allowed |
| Price just above min | 0.01 | True | Minimum valid |
| Price at max | 999999.99 | True | Maximum valid |
| Price above max | 1000000.00 | False | Exceeds limit |
| Qty below min | -1 | False | Negative not allowed |
| Qty at min | 0 | True | Zero allowed |
| Qty at max | 100000 | True | Maximum capacity |
| Qty above max | 100001 | False | Exceeds warehouse |

#### Discount Calculation BVA:
| Qty | Price | Expected Total | Discount |
|-----|-------|----------------|----------|
| 49 | 100 | 4900 | 0% |
| 50 | 100 | 4750 | 5% |
| 99 | 100 | 9405 | 5% |
| 100 | 100 | 9000 | 10% |

### 3.2 OrderBLL Test Cases (15+ tests)

#### EP Applied:
| Partition | Status | Expected |
|-----------|--------|----------|
| Valid | "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" | true |
| Invalid | "Unknown", "", null | false |

#### Test Cases:
| Test | Input | Expected |
|------|-------|----------|
| ValidateStatus_Pending | "Pending" | true |
| ValidateStatus_Invalid | "Unknown" | false |
| CalculateTotal_EmptyList | [] | 0 |
| CalculateTotal_SingleItem | [{qty:1, price:100}] | 100 |
| ValidateStock_Sufficient | available:100, requested:50 | true |
| ValidateStock_Insufficient | available:100, requested:101 | false |

### 3.3 CartBLL Test Cases (10+ tests)

#### EP Applied:
| Partition | Cart State | Expected |
|-----------|------------|----------|
| EP1 | Empty cart | Total = 0 |
| EP2 | Single item | Total = price × qty |
| EP3 | Multiple items | Sum of subtotals |

#### Test Cases:
| Test | Items | Expected Total |
|------|-------|----------------|
| Empty | [] | 0 |
| Single | [{qty:2, price:50}] | 100 |
| Multiple | [{qty:1, price:100}, {qty:2, price:50}] | 200 |

### 3.4 PaymentBLL Test Cases (20+ tests)

#### EP Applied:
| Method | Partition | Expected |
|--------|-----------|----------|
| COD | Valid order | Success, no redirect |
| Bank | Valid order | Pending, bank info |
| Momo | Valid OTP (123456) | Success |
| Momo | Invalid OTP | Fail |
| PayPal | Valid email | Success with redirect |
| PayPal | Invalid payment | Fail |

#### BVA Applied:
| Amount | Expected |
|--------|----------|
| -100 | Fail (negative) |
| 0 | Fail (zero) |
| 0.01 | Success (min valid) |
| 999999 | Success (large) |

### 3.5 CustomerBLL Test Cases (10+ tests)

#### EP Applied:
| Field | Partition | Expected |
|-------|-----------|----------|
| Email | Valid format | true |
| Email | Invalid format | false |
| Email | Empty | false |
| Phone | Valid (10+ digits) | true |
| Phone | Too short | false |

### 3.6 DeliveryBLL Test Cases (12+ tests)

#### EP Applied:
| Partition | Data | Expected |
|-----------|------|----------|
| Valid | All fields filled | Success |
| Invalid | Missing order number | Fail |
| Invalid | Missing customer | Fail |
| Invalid | Empty items | Fail |

#### BVA Applied:
| Available | Requested | Expected |
|-----------|-----------|----------|
| 100 | 50 | true |
| 100 | 100 | true (exact) |
| 100 | 101 | false (exceed) |

### 3.7 UserBLL Test Cases (12+ tests)

#### EP Applied:
| Username | Password | Expected |
|----------|----------|----------|
| Valid | Valid | true |
| Empty | Valid | false |
| Valid | Empty | false |
| Valid | Wrong | false |

### 3.8 ReportsBLL Test Cases (8+ tests)

#### EP Applied:
| Date Range | Expected |
|------------|----------|
| Valid range | Data returned |
| Invalid (end < start) | Empty/Error |
| Future dates | Empty |

---

## 4. Traceability Matrix

| Use Case | Description | Test Cases | Status |
|----------|-------------|------------|--------|
| UC-01 | Staff Login | UserBLLTests | ? |
| UC-02 | Product CRUD | ProductBLLTests | ? |
| UC-03 | View Inventory | ProductBLLTests | ? |
| UC-04 | Create Receipt | ReceiptBLLTests | ? |
| UC-05 | Create Delivery | DeliveryBLLTests | ? |
| UC-06 | View Reports | ReportsBLLTests | ? |
| UC-07 | Agent Login | UserBLLTests | ? |
| UC-08 | Manage Products | ProductBLLTests | ? |
| UC-09 | Manage Orders | OrderBLLTests | ? |
| UC-10 | View Statistics | ReportsBLLTests | ? |
| UC-11 | Customer Registration | CustomerBLLTests | ? |
| UC-12 | Browse Catalog | ProductBLLTests | ? |
| UC-13 | Add to Cart | CartBLLTests | ? |
| UC-14 | Checkout | OrderBLLTests | ? |
| UC-15 | Payment | PaymentBLLTests | ? |
| UC-16 | Order Tracking | OrderBLLTests | ? |

---

## 5. Test Execution Results

### 5.1 Summary
```
Total Test Cases: 111
Passed: 111
Failed: 0
Skipped: 0
Success Rate: 100%
Duration: ~1 second
```

### 5.2 Coverage by Module
| Module | Tests | EP | BVA | Pass Rate |
|--------|-------|----|----|-----------|
| ProductBLL | 25+ | ? | ? | 100% |
| OrderBLL | 15+ | ? | ? | 100% |
| CartBLL | 10+ | ? | ? | 100% |
| PaymentBLL | 20+ | ? | ? | 100% |
| CustomerBLL | 10+ | ? | ? | 100% |
| DeliveryBLL | 12+ | ? | ? | 100% |
| UserBLL | 12+ | ? | ? | 100% |
| ReportsBLL | 8+ | ? | ? | 100% |
| **TOTAL** | **111** | | | **100%** |

---

## 6. How to Run Tests

```bash
# Navigate to test project
cd tests/AWE.BLL.Tests

# Run all tests
dotnet test

# Run with detailed output
dotnet test --verbosity normal

# Run specific test class
dotnet test --filter "FullyQualifiedName~ProductBLLTests"

# Run specific test method
dotnet test --filter "ProductBLLTests.ValidatePrice_Zero_ReturnsFalse"
```

---

## 7. Conclusion

### Objectives Achieved:
- ? 111 unit tests with 100% pass rate
- ? Equivalence Partitioning applied to all modules
- ? Boundary Value Analysis applied to numeric inputs
- ? Full traceability to use cases
- ? Comprehensive coverage of business logic

---

**Document Version**: 2.0  
**Last Updated**: December 2024  
**Total Tests**: 111 PASSED
