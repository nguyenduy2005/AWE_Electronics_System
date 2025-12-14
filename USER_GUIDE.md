# AWE Electronics - User Guide

## ?? Hý?ng D?n S? D?ng / User Manual

---

## ??? DESKTOP APPLICATION (?ng d?ng Desktop cho Nhân viên)

### Kh?i ð?ng / Start
```bash
cd AWE.StaffDesktop
dotnet run
```

### Ðãng nh?p / Login
- **Username:** `admin`
- **Password:** `123`

---

### Tab 1: Product Management (Qu?n l? S?n ph?m)

#### Xem danh sách s?n ph?m
- T?t c? s?n ph?m hi?n th? trong b?ng
- Click vào d?ng ð? xem chi ti?t

#### Thêm s?n ph?m m?i (CREATE)
1. Click vào b?t k? s?n ph?m nào (ð? copy thông tin) ho?c nh?p tr?c ti?p
2. Nh?p/s?a: Product Name, Price, Quantity
3. Click **? CREATE**
4. S?n ph?m M?I ðý?c t?o (không ?nh hý?ng s?n ph?m g?c)

#### C?p nh?t s?n ph?m (UPDATE)
1. Click vào d?ng s?n ph?m mu?n s?a
2. Thay ð?i thông tin trong textbox
3. Click **?? UPDATE**
4. S?n ph?m ðý?c c?p nh?t

#### Xóa s?n ph?m (DELETE)
1. Click vào d?ng s?n ph?m mu?n xóa
2. Click **??? DELETE**
3. Xác nh?n xóa

#### Xóa form nh?p (CLEAR)
- Click **?? CLEAR** ð? xóa t?t c? textbox và b? ch?n d?ng

---

### Tab 2: Goods Received (Phi?u Nh?p Hàng)

#### T?o phi?u nh?p m?i
1. Click **? New Receipt**
2. Trong dialog:
   - Ch?n s?n ph?m t? danh sách bên trái
   - Nh?p Quantity (s? lý?ng nh?p)
   - Nh?p Unit Price (giá nh?p)
   - Click **Add Item**
3. Nh?p Receipt Number và Supplier Name
4. Click **Save Receipt**

#### K?t qu?
- Phi?u nh?p ðý?c lýu
- S? lý?ng s?n ph?m t? ð?ng TÃNG

---

### Tab 3: Delivery Notes (Phi?u Xu?t/Giao Hàng)

#### T?o phi?u giao hàng
1. Click **? New Delivery**
2. Trong dialog:
   - Ch?n s?n ph?m t? danh sách
   - Nh?p Quantity (không ðý?c vý?t quá t?n kho)
   - Click **Add Item**
3. Nh?p Order Number, Customer Name, Delivery Address
4. Click **Save Delivery Note**

#### K?t qu?
- Phi?u giao ðý?c lýu
- S? lý?ng s?n ph?m t? ð?ng GI?M

---

### Tab 4: Reports & Statistics (Báo cáo)

#### Các lo?i báo cáo
| Lo?i | Mô t? |
|------|-------|
| **By Date Range** | Doanh s? theo kho?ng th?i gian |
| **By Month** | Doanh s? theo tháng |
| **Inventory Stock** | T?nh tr?ng t?n kho |

---

## ?? WEB APPLICATION

### Kh?i ð?ng / Start
```bash
cd AWE.AgentWeb
dotnet run
```

---

## ADMIN PORTAL (C?ng Qu?n tr?)

### URL: http://localhost:5000/Admin/Login

### Ðãng nh?p
- **Username:** `admin`
- **Password:** `123`

---

### Dashboard (Trang t?ng quan)
- Xem t?ng s? s?n ph?m
- Xem s? ðõn hàng pending
- Xem doanh thu
- Xem c?nh báo h?t hàng

---

### Products (Qu?n l? s?n ph?m)

#### Thêm s?n ph?m
1. Click **Add New Product**
2. Nh?p Name, Price, Quantity
3. Upload h?nh ?nh (optional)
4. Click **Save Product**

#### S?a s?n ph?m
1. Click **Edit** trên d?ng s?n ph?m
2. Thay ð?i thông tin
3. Click **Save Product**

#### Upload h?nh ?nh
1. Edit s?n ph?m
2. Click **Choose File**
3. Ch?n file JPG/PNG (max 5MB)
4. Save

#### Xóa s?n ph?m
1. Click **Delete** trên d?ng s?n ph?m
2. Xác nh?n

---

### Orders (Qu?n l? ðõn hàng)

#### Xem ðõn hàng
- Danh sách t?t c? ðõn hàng
- Filter theo status: Pending, Confirmed, Shipped, Delivered, Cancelled

#### C?p nh?t tr?ng thái
1. Click vào ðõn hàng
2. Ch?n status m?i
3. Click Update

---

### Reports (Báo cáo)
- Top 5 s?n ph?m bán ch?y
- T?ng doanh thu
- C?nh báo hàng s?p h?t

---

## CUSTOMER SHOP (C?a hàng cho Khách hàng)

### URL: http://localhost:5000/Shop/Catalog

---

### Ðãng k? tài kho?n
1. Click **Register**
2. Nh?p thông tin: Name, Email, Password, Phone, Address
3. Click **Register**

### Ðãng nh?p
1. Click **Login**
2. Nh?p Email và Password
3. Click **Login**

---

### Duy?t s?n ph?m

#### T?m ki?m
- Nh?p t? khóa vào ô Search
- Click Search ho?c nh?n Enter

#### L?c theo giá
- Nh?p Min Price và Max Price
- Click Apply

#### Phân trang
- Click s? trang ? cu?i danh sách

---

### Xem chi ti?t s?n ph?m
1. Click vào s?n ph?m
2. Xem: Tên, Giá, Mô t?, T?nh tr?ng kho
3. Ch?n s? lý?ng
4. Click **Add to Cart**

---

### Gi? hàng (Cart)

#### Xem gi? hàng
- Click bi?u tý?ng Cart ho?c "Cart" link
- Xem danh sách s?n ph?m ð? thêm

#### Thay ð?i s? lý?ng
1. Thay ð?i s? trong ô Quantity
2. Click Update

#### Xóa s?n ph?m
- Click Remove bên c?nh s?n ph?m

#### Ti?n hành thanh toán
- Click **Proceed to Checkout**

---

### Thanh toán (Checkout)

#### Bý?c 1: Thông tin giao hàng
1. Nh?p/ki?m tra: Full Name, Phone, Address
2. Nh?p ghi chú (optional)
3. Click **Continue to Payment**

#### Bý?c 2: Ch?n phýõng th?c thanh toán

| Phýõng th?c | Mô t? |
|-------------|-------|
| **Cash on Delivery (COD)** | Thanh toán khi nh?n hàng |
| **Bank Transfer** | Chuy?n kho?n ngân hàng |
| **Momo** | Ví ði?n t? Momo |
| **PayPal** | Thanh toán qu?c t? |

#### COD
1. Ch?n "Cash on Delivery"
2. Click **Confirm Order**
3. Xong!

#### Bank Transfer
1. Ch?n "Bank Transfer"
2. Xem thông tin tài kho?n
3. Chuy?n kho?n v?i n?i dung ðý?c cung c?p
4. Click **I have transferred**

#### Momo
1. Ch?n "Momo"
2. Nh?p s? ði?n tho?i Momo
3. Nh?p OTP (test: `123456`)
4. Click **Confirm**

#### PayPal
1. Ch?n "PayPal"
2. Nh?p email PayPal
3. Click **Pay with PayPal**

---

### Ðõn hàng c?a tôi (My Orders)
1. Click **My Orders**
2. Xem danh sách ðõn hàng
3. Click vào ðõn hàng ð? xem chi ti?t

#### Tr?ng thái ðõn hàng
| Status | Mô t? |
|--------|-------|
| **Pending** | Ðang ch? x? l? |
| **Confirmed** | Ð? xác nh?n |
| **Shipped** | Ðang giao hàng |
| **Delivered** | Ð? giao |
| **Cancelled** | Ð? h?y |

---

### H? sõ cá nhân (Profile)
1. Click **Profile**
2. C?p nh?t: Tên, Ði?n tho?i, Ð?a ch?
3. Click **Save Changes**

---

## ?? Lýu ? quan tr?ng

### B?o m?t
- Không chia s? m?t kh?u
- Ðãng xu?t sau khi s? d?ng xong

### S?n ph?m
- S? lý?ng trong kho t? ð?ng c?p nh?t
- Không th? mua s?n ph?m h?t hàng

### Ðõn hàng
- Không th? h?y ðõn ð? giao
- Liên h? admin n?u c?n h? tr?

---

## ?? H? tr?

N?u g?p v?n ð?:
1. Ki?m tra database ð? ch?y chýa
2. Ki?m tra connection string trong `appsettings.json`
3. Ch?y l?i `tools/Setup/dotnet run` ð? reset database
