CREATE DATABASE QuanLyWebDT;
GO

USE QuanLyWebDT;
GO

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    UserName NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(300) NULL,
    Role NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_Role DEFAULT ('customer')
);
GO

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    Brand NVARCHAR(100) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    Compatible NVARCHAR(200) NULL,
    Price DECIMAL(18,0) NOT NULL,
    SalePrice DECIMAL(18,0) NULL,
    Stock INT NOT NULL,
    ImagePath NVARCHAR(255) NULL
);
GO

CREATE TABLE Cart (
    CartId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    CONSTRAINT FK__Cart__UserId__3F466844 FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

CREATE TABLE CartItem (
    CartItemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CartId INT NOT NULL,
    ProductId INT NULL,
    AccessoryId INT NULL,
    Quantity INT NOT NULL CONSTRAINT DF_CartItem_Quantity DEFAULT (1),
    CONSTRAINT FK__CartItem__CartId__4316F928 FOREIGN KEY (CartId) REFERENCES Cart(CartId),
    CONSTRAINT FK__CartItem__Produc__440B1D61 FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    CONSTRAINT FK__CartItem__AccessoryId FOREIGN KEY (AccessoryId) REFERENCES Accessory(AccessoryId)
);
GO

CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserId INT NOT NULL,
    TotalAmount DECIMAL(18,0) NOT NULL,
    Status NVARCHAR(30) NOT NULL CONSTRAINT DF_Orders_Status DEFAULT ('Pending'),
    PaymentMethod NVARCHAR(50) NOT NULL CONSTRAINT DF_Orders_PaymentMethod DEFAULT ('COD'),
    ShippingAddress NVARCHAR(300) NULL,
    CreatedAt DATETIME NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT FK__Orders__UserId__49C3F6B7 FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

CREATE TABLE OrderItem (
    OrderItemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NULL,
    Quantity INT NOT NULL CONSTRAINT DF_OrderItem_Quantity DEFAULT (1),
    UnitPrice DECIMAL(18,0) NOT NULL,
    CONSTRAINT FK__OrderItem__Order__4D94879B FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    CONSTRAINT FK__OrderItem__Produ__4E88ABD4 FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

CREATE TABLE ProductImage (
    ProductImageId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ProductId INT NOT NULL,
    ImagePath NVARCHAR(255) NOT NULL,
    IsMain BIT NOT NULL CONSTRAINT DF_ProductImage_IsMain DEFAULT (0),
    DisplayOrder INT NOT NULL CONSTRAINT DF_ProductImage_DisplayOrder DEFAULT (0),
    CONSTRAINT FK__ProductImage__ProductId FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE CASCADE
);
GO

CREATE INDEX IX_ProductImage_ProductId ON ProductImage(ProductId);
CREATE INDEX IX_ProductImage_IsMain ON ProductImage(IsMain);
GO

CREATE TABLE AccessoryType (
    AccessoryTypeId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL UNIQUE,
    Icon NVARCHAR(50) NULL,
    Description NVARCHAR(300) NULL
);
GO

CREATE TABLE Accessory (
    AccessoryId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    AccessoryTypeId INT NOT NULL,
    AccessoryName NVARCHAR(200) NOT NULL,
    Brand NVARCHAR(100) NOT NULL,
    CompatiblePhone NVARCHAR(200) NULL,
    Price DECIMAL(18,0) NOT NULL,
    SalePrice DECIMAL(18,0) NULL,
    Stock INT NOT NULL,
    ImagePath NVARCHAR(255) NULL,
    Description NVARCHAR(500) NULL,
    CreatedDate DATETIME NULL CONSTRAINT DF_Accessory_CreatedDate DEFAULT (GETDATE()),
    CONSTRAINT FK__Accessory__AccessoryTypeId FOREIGN KEY (AccessoryTypeId) REFERENCES AccessoryType(AccessoryTypeId)
);
GO

CREATE INDEX IX_Accessory_AccessoryTypeId ON Accessory(AccessoryTypeId);
CREATE INDEX IX_Accessory_CompatiblePhone ON Accessory(CompatiblePhone);
GO

CREATE TABLE ProductAccessory (
    ProductAccessoryId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ProductId INT NOT NULL,
    AccessoryId INT NOT NULL,
    CreatedDate DATETIME NULL CONSTRAINT DF_ProductAccessory_CreatedDate DEFAULT (GETDATE()),
    CONSTRAINT FK__ProductAccessory__ProductId FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE CASCADE,
    CONSTRAINT FK__ProductAccessory__AccessoryId FOREIGN KEY (AccessoryId) REFERENCES Accessory(AccessoryId) ON DELETE CASCADE,
    CONSTRAINT UQ__ProductAccessory UNIQUE (ProductId, AccessoryId)
);
GO

CREATE INDEX IX_ProductAccessory_ProductId ON ProductAccessory(ProductId);
CREATE INDEX IX_ProductAccessory_AccessoryId ON ProductAccessory(AccessoryId);
GO

INSERT INTO Users (Email, UserName, Password, FullName, Phone, Address, Role)
VALUES
('admin@example.com', 'admin', '123456', N'Admin User', '0901234567', N'Hanoi', 'admin'),
('user@example.com', 'user', '123456', N'Normal User', '0912345678', N'Ho Chi Minh', 'customer');
GO

INSERT INTO Products (ProductName, Brand, Category, Compatible, Price, SalePrice, Stock, ImagePath)
VALUES
(N'iPhone 15 Pro', 'Apple', N'Smartphone', N'iOS 17', 999, 899, 50, '/images/iphone15pro.jpg'),
(N'Samsung Galaxy S24', 'Samsung', N'Smartphone', N'Android 14', 899, 799, 40, '/images/s24.jpg'),
(N'Google Pixel 8', 'Google', N'Smartphone', N'Android 14', 799, 699, 30, '/images/pixel8.jpg'),
(N'MacBook Air M3', 'Apple', N'Laptop', N'macOS Sonoma', 1099, 1049, 25, '/images/macbook-air-m3.jpg'),
(N'Sony WH-1000XM5', 'Sony', N'Accessories', N'Bluetooth, Aux', 399, 349, 100, '/images/sony-xm5.jpg'),
(N'iPad Pro M2', 'Apple', N'Tablet', N'iPadOS 17', 799, 749, 15, '/images/ipad-pro.jpg'),
(N'Dell XPS 13', 'Dell', N'Laptop', N'Windows 11', 1200, 1100, 10, '/images/dell-xps13.jpg'),
(N'Apple Watch Series 9', 'Apple', N'Smartwatch', N'iOS 17', 399, 379, 60, '/images/aw-series9.jpg'),
(N'Logitech MX Master 3S', 'Logitech', N'Accessories', N'Windows, macOS', 99, 89, 200, '/images/mx-master-3s.jpg'),
(N'AirPods Pro Gen 2', 'Apple', N'Accessories', N'iOS, Android', 249, 199, 0, '/images/airpods-pro.jpg');
GO

INSERT INTO ProductImage (ProductId, ImagePath, IsMain, DisplayOrder)
SELECT ProductId, ImagePath, 1, 0
FROM Products
WHERE ImagePath IS NOT NULL;
GO

INSERT INTO AccessoryType (TypeName, Icon, Description)
VALUES
(N'Ốp điện thoại', 'fas fa-shield-alt', N'Ốp bảo vệ điện thoại'),
(N'Kính cường lực', 'fas fa-glass', N'Kính cường lực bảo vệ màn hình'),
(N'Pin dự phòng', 'fas fa-battery-full', N'Pin sạc dự phòng dung lượng cao'),
(N'Tai nghe', 'fas fa-headphones', N'Tai nghe không dây và có dây'),
(N'Cáp sạc', 'fas fa-plug', N'Cáp sạc và truyền dữ liệu'),
(N'Sạc nhanh', 'fas fa-bolt', N'Bộ sạc nhanh công suất cao'),
(N'Miếng dán màn hình', 'fas fa-film', N'Miếng dán bảo vệ màn hình'),
(N'Giá đỡ', 'fas fa-stand', N'Giá đỡ điện thoại và máy tính bảng'),
(N'Túi/Ba lô', 'fas fa-bag', N'Túi bảo vệ và ba lô đựng'),
(N'Đế sạc', 'fas fa-charging-station', N'Đế sạc không dây'),
(N'Camera', 'fas fa-camera', N'Ốp camera bảo vệ'),
(N'Phụ kiện khác', 'fas fa-plus', N'Các phụ kiện khác');
GO

INSERT INTO Accessory (AccessoryTypeId, AccessoryName, Brand, CompatiblePhone, Price, SalePrice, Stock, ImagePath, Description)
VALUES
(1, N'Ốp Silicon iPhone 15 Pro', 'Apple', N'iPhone 15 Pro', 50, 45, 100, '/images/accessories/iphone15-case.jpg', N'Ốp silicon mềm bảo vệ toàn diện'),
(1, N'Ốp Carbon iPhone 15', 'ESR', N'iPhone 15 Pro', 35, 30, 150, '/images/accessories/iphone-carbon-case.jpg', N'Ốp sợi carbon nhẹ'),
(2, N'Kính cường lực iPhone 15 Pro', 'Nillkin', N'iPhone 15 Pro', 25, 20, 200, '/images/accessories/iphone15-glass.jpg', N'Kính cường lực 9H'),
(2, N'Kính cường lực Samsung S24', 'Spigen', N'Samsung Galaxy S24', 20, 15, 180, '/images/accessories/s24-glass.jpg', N'Kính cường lực chống vân tay'),
(2, N'Kính cường lực Google Pixel 8', 'Baseus', N'Google Pixel 8', 22, 18, 120, '/images/accessories/pixel8-glass.jpg', N'Kính cường lực full màn'),
(3, N'Pin dự phòng 20000mAh', 'Anker', N'Universal', 60, 50, 50, '/images/accessories/powerbank-20k.jpg', N'Pin dự phòng công suất cao'),
(3, N'Pin dự phòng 10000mAh', 'Xiaomi', N'Universal', 40, 35, 80, '/images/accessories/powerbank-10k.jpg', N'Pin dự phòng nhỏ gọn'),
(3, N'Pin dự phòng 30000mAh', 'Baseus', N'Universal', 80, 70, 30, '/images/accessories/powerbank-30k.jpg', N'Pin dự phòng siêu dung lượng'),
(4, N'Tai nghe TWS Sony WF-C700N', 'Sony', N'Universal', 180, 150, 40, '/images/accessories/sony-tws.jpg', N'Tai nghe không dây chống ồn'),
(4, N'Tai nghe Apple AirPods 3', 'Apple', N'iPhone, iPad', 220, 180, 50, '/images/accessories/airpods3.jpg', N'Tai nghe không dây Apple'),
(4, N'Tai nghe Samsung Galaxy Buds2', 'Samsung', N'Android', 150, 120, 60, '/images/accessories/galaxy-buds2.jpg', N'Tai nghe không dây Samsung'),
(5, N'Cáp USB-C 2m', 'Baseus', N'Universal', 15, 12, 200, '/images/accessories/usb-c-cable.jpg', N'Cáp USB-C sạc nhanh'),
(5, N'Cáp Lightning Apple 1m', 'Apple', N'iPhone', 25, 20, 100, '/images/accessories/lightning-cable.jpg', N'Cáp Lightning chính hãng'),
(5, N'Cáp Micro USB', 'Anker', N'Android', 12, 10, 150, '/images/accessories/micro-usb.jpg', N'Cáp Micro USB bền bỉ'),
(6, N'Sạc nhanh 65W USB-C', 'Anker', N'Universal', 50, 45, 70, '/images/accessories/charger-65w.jpg', N'Bộ sạc nhanh 65W'),
(6, N'Sạc nhanh Apple 20W', 'Apple', N'iPhone', 30, 25, 80, '/images/accessories/apple-charger-20w.jpg', N'Bộ sạc Apple chính hãng'),
(6, N'Sạc nhanh 100W', 'Baseus', N'Universal', 70, 60, 50, '/images/accessories/charger-100w.jpg', N'Bộ sạc siêu nhanh 100W'),
(7, N'Miếng dán mờ iPhone 15', 'Baseus', N'iPhone 15 Pro', 20, 15, 150, '/images/accessories/screen-protector.jpg', N'Miếng dán chống nhìn trộm'),
(7, N'Miếng dán full màn Samsung', 'Spigen', N'Samsung Galaxy S24', 18, 14, 120, '/images/accessories/full-screen-protector.jpg', N'Miếng dán toàn màn hình'),
(8, N'Giá đỡ ô tô', 'Baseus', N'Universal', 35, 30, 100, '/images/accessories/car-mount.jpg', N'Giá đỡ gắn ô tô'),
(8, N'Giá đỡ bàn học', 'Nillkin', N'Universal', 25, 20, 120, '/images/accessories/desk-stand.jpg', N'Giá đỡ điều chỉnh góc'),
(9, N'Túi bảo vệ điện thoại', 'Spigen', N'Universal', 40, 35, 80, '/images/accessories/phone-pouch.jpg', N'Túi chống sốc cho điện thoại'),
(9, N'Ba lô laptop', 'Anker', N'Universal', 100, 85, 40, '/images/accessories/backpack.jpg', N'Ba lô chứa laptop 15.6 inch'),
(10, N'Đế sạc không dây 15W', 'Anker', N'Universal', 45, 40, 60, '/images/accessories/wireless-charger.jpg', N'Đế sạc không dây chuẩn Qi'),
(10, N'Đế sạc 3 thiết bị', 'Baseus', N'Universal', 80, 70, 30, '/images/accessories/multi-charger.jpg', N'Đế sạc không dây 3 thiết bị'),
(11, N'Ốp camera iPhone 15', 'Nillkin', N'iPhone 15 Pro', 30, 25, 100, '/images/accessories/camera-lens.jpg', N'Ốp bảo vệ camera'),
(12, N'Miếng lót đỡ máy tính bảng', 'Baseus', N'iPad, Tablet', 50, 45, 70, '/images/accessories/tablet-stand.jpg', N'Giá đỡ gập gọn'),
(12, N'Bút cảm ứng', 'Spigen', N'iPad, Tablet', 60, 50, 50, '/images/accessories/stylus.jpg', N'Bút cảm ứng độ chính xác cao');
GO

INSERT INTO ProductAccessory (ProductId, AccessoryId)
VALUES
(1, 1), (1, 4), (1, 11), (1, 8),
(2, 2), (2, 5), (2, 13),
(3, 6),
(1, 7), (1, 9), (1, 10), (1, 12), (1, 13), (1, 14), (1, 15), (1, 16), (1, 17), (1, 18), (1, 19), (1, 20),
(2, 7), (2, 9), (2, 10), (2, 12), (2, 13), (2, 14), (2, 15), (2, 16), (2, 17), (2, 18), (2, 19), (2, 20),
(3, 7), (3, 9), (3, 10), (3, 12), (3, 13), (3, 14), (3, 15), (3, 16), (3, 17), (3, 18), (3, 19), (3, 20);
GO