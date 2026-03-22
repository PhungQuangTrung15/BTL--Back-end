-- Create AccessoryType table
CREATE TABLE AccessoryType (
    AccessoryTypeId INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL UNIQUE,
    Icon NVARCHAR(50) NULL,
    Description NVARCHAR(300) NULL
);
GO

-- Create Accessory table
CREATE TABLE Accessory (
    AccessoryId INT IDENTITY(1,1) PRIMARY KEY,
    AccessoryTypeId INT NOT NULL,
    AccessoryName NVARCHAR(200) NOT NULL,
    Brand NVARCHAR(100) NOT NULL,
    CompatiblePhone NVARCHAR(200) NULL,
    Price DECIMAL(18, 0) NOT NULL,
    SalePrice DECIMAL(18, 0) NULL,
    Stock INT NOT NULL,
    ImagePath NVARCHAR(255) NULL,
    Description NVARCHAR(500) NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK__Accessory__AccessoryTypeId FOREIGN KEY (AccessoryTypeId) REFERENCES AccessoryType(AccessoryTypeId)
);
GO

-- Create index
CREATE INDEX IX_Accessory_AccessoryTypeId ON Accessory(AccessoryTypeId);
CREATE INDEX IX_Accessory_CompatiblePhone ON Accessory(CompatiblePhone);
GO

-- Insert Accessory Types
INSERT INTO AccessoryType (TypeName, Icon, Description)
VALUES 
('Ốp điện thoại', 'fas fa-shield-alt', 'Ốp bảo vệ điện thoại'),
('Kính cường lực', 'fas fa-glass', 'Kính cường lực bảo vệ màn hình'),
('Pin dự phòng', 'fas fa-battery-full', 'Pin sạc dự phòng dung lượng cao'),
('Tai nghe', 'fas fa-headphones', 'Tai nghe không dây và có dây'),
('Cáp sạc', 'fas fa-plug', 'Cáp sạc và truyền dữ liệu'),
('Sạc nhanh', 'fas fa-bolt', 'Bộ sạc nhanh công suất cao'),
('Miếng dán màn hình', 'fas fa-film', 'Miếng dán bảo vệ màn hình'),
('Giá đỡ', 'fas fa-stand', 'Giá đỡ điện thoại và máy tính bảng'),
('Túi/Ba lô', 'fas fa-bag', 'Túi bảo vệ và ba lô đựng'),
('Đế sạc', 'fas fa-charging-station', 'Đế sạc không dây'),
('Kamera', 'fas fa-camera', 'Ốp camera bảo vệ'),
('Phụ kiện khác', 'fas fa-plus', 'Các phụ kiện khác');
GO

-- Insert Sample Accessories
INSERT INTO Accessory (AccessoryTypeId, AccessoryName, Brand, CompatiblePhone, Price, SalePrice, Stock, ImagePath, Description)
VALUES 
-- Ốp điện thoại (TypeId = 1)
(1, 'Ốp Silicon iPhone 15 Pro', 'Apple', 'iPhone 15 Pro', 50, 45, 100, '/images/accessories/iphone15-case.jpg', 'Ốp silicon mềm bảo vệ toàn diện'),
(1, 'Ốp Nillkin Samsung S24', 'Nillkin', 'Samsung Galaxy S24', 30, 25, 80, '/images/accessories/s24-case.jpg', 'Ốp chống sốc cứng'),
(1, 'Ốp Carbon iPhone 15', 'ESR', 'iPhone 15 Pro', 35, 30, 150, '/images/accessories/iphone-carbon-case.jpg', 'Ốp sợi carbon nhẹ'),

-- Kính cường lực (TypeId = 2)
(2, 'Kính cường lực iPhone 15 Pro', 'Nillkin', 'iPhone 15 Pro', 25, 20, 200, '/images/accessories/iphone15-glass.jpg', 'Kính cường lực 9H'),
(2, 'Kính cường lực Samsung S24', 'Spigen', 'Samsung Galaxy S24', 20, 15, 180, '/images/accessories/s24-glass.jpg', 'Kính cường lực chống vân tay'),
(2, 'Kính cường lực Google Pixel 8', 'Baseus', 'Google Pixel 8', 22, 18, 120, '/images/accessories/pixel8-glass.jpg', 'Kính cường lực full màn'),

-- Pin dự phòng (TypeId = 3)
(3, 'Pin dự phòng 20000mAh', 'Anker', 'Universal', 60, 50, 50, '/images/accessories/powerbank-20k.jpg', 'Pin dự phòng công suất cao'),
(3, 'Pin dự phòng 10000mAh', 'Xiaomi', 'Universal', 40, 35, 80, '/images/accessories/powerbank-10k.jpg', 'Pin dự phòng nhỏ gọn'),
(3, 'Pin dự phòng 30000mAh', 'Baseus', 'Universal', 80, 70, 30, '/images/accessories/powerbank-30k.jpg', 'Pin dự phòng siêu dung lượng'),

-- Tai nghe (TypeId = 4)
(4, 'Tai nghe TWS Sony WF-C700N', 'Sony', 'Universal', 180, 150, 40, '/images/accessories/sony-tws.jpg', 'Tai nghe không dây chống ồn'),
(4, 'Tai nghe Apple AirPods 3', 'Apple', 'iPhone, iPad', 220, 180, 50, '/images/accessories/airpods3.jpg', 'Tai nghe không dây Apple'),
(4, 'Tai nghe Samsung Galaxy Buds2', 'Samsung', 'Android', 150, 120, 60, '/images/accessories/galaxy-buds2.jpg', 'Tai nghe không dây Samsung'),

-- Cáp sạc (TypeId = 5)
(5, 'Cáp USB-C 2m', 'Baseus', 'Universal', 15, 12, 200, '/images/accessories/usb-c-cable.jpg', 'Cáp USB-C sạc nhanh'),
(5, 'Cáp Lightning Apple 1m', 'Apple', 'iPhone', 25, 20, 100, '/images/accessories/lightning-cable.jpg', 'Cáp Lightning chính hãng'),
(5, 'Cáp Micro USB', 'Anker', 'Android', 12, 10, 150, '/images/accessories/micro-usb.jpg', 'Cáp Micro USB bền bỉ'),

-- Sạc nhanh (TypeId = 6)
(6, 'Sạc nhanh 65W USB-C', 'Anker', 'Universal', 50, 45, 70, '/images/accessories/charger-65w.jpg', 'Bộ sạc nhanh 65W'),
(6, 'Sạc nhanh Apple 20W', 'Apple', 'iPhone', 30, 25, 80, '/images/accessories/apple-charger-20w.jpg', 'Bộ sạc Apple chính hãng'),
(6, 'Sạc nhanh 100W', 'Baseus', 'Universal', 70, 60, 50, '/images/accessories/charger-100w.jpg', 'Bộ sạc siêu nhanh 100W'),

-- Miếng dán màn hình (TypeId = 7)
(7, 'Miếng dán mờ iPhone 15', 'Baseus', 'iPhone 15 Pro', 20, 15, 150, '/images/accessories/screen-protector.jpg', 'Miếng dán chống nhìn trộm'),
(7, 'Miếng dán full màn Samsung', 'Spigen', 'Samsung Galaxy S24', 18, 14, 120, '/images/accessories/full-screen-protector.jpg', 'Miếng dán toàn màn hình'),

-- Giá đỡ (TypeId = 8)
(8, 'Giá đỡ ô tô', 'Baseus', 'Universal', 35, 30, 100, '/images/accessories/car-mount.jpg', 'Giá đỡ gắn ô tô'),
(8, 'Giá đỡ bàn học', 'Nillkin', 'Universal', 25, 20, 120, '/images/accessories/desk-stand.jpg', 'Giá đỡ điều chỉnh góc'),

-- Túi/Ba lô (TypeId = 9)
(9, 'Túi bảo vệ điện thoại', 'Spigen', 'Universal', 40, 35, 80, '/images/accessories/phone-pouch.jpg', 'Túi chống sốc cho điện thoại'),
(9, 'Ba lô laptop', 'Anker', 'Universal', 100, 85, 40, '/images/accessories/backpack.jpg', 'Ba lô chứa laptop 15.6 inch'),

-- Đế sạc (TypeId = 10)
(10, 'Đế sạc không dây 15W', 'Anker', 'Universal', 45, 40, 60, '/images/accessories/wireless-charger.jpg', 'Đế sạc không dây chuẩn Qi'),
(10, 'Đế sạc 3 thiết bị', 'Baseus', 'Universal', 80, 70, 30, '/images/accessories/multi-charger.jpg', 'Đế sạc không dây 3 thiết bị'),

-- Kamera (TypeId = 11)
(11, 'Ốp camera iPhone 15', 'Nillkin', 'iPhone 15 Pro', 30, 25, 100, '/images/accessories/camera-lens.jpg', 'Ốp bảo vệ camera'),

-- Phụ kiện khác (TypeId = 12)
(12, 'Miếng lót đỡ máy tính bảng', 'Baseus', 'iPad, Tablet', 50, 45, 70, '/images/accessories/tablet-stand.jpg', 'Giá đỡ gập gọn'),
(12, 'Bút cảm ứng', 'Spigen', 'iPad, Tablet', 60, 50, 50, '/images/accessories/stylus.jpg', 'Bút cảm ứng độ chính xác cao');
GO

-- Add ProductAccessory table to link products with accessories
CREATE TABLE ProductAccessory (
    ProductAccessoryId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    AccessoryId INT NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK__ProductAccessory__ProductId FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE CASCADE,
    CONSTRAINT FK__ProductAccessory__AccessoryId FOREIGN KEY (AccessoryId) REFERENCES Accessory(AccessoryId) ON DELETE CASCADE,
    CONSTRAINT UQ__ProductAccessory UNIQUE(ProductId, AccessoryId)
);
GO

-- Create index
CREATE INDEX IX_ProductAccessory_ProductId ON ProductAccessory(ProductId);
CREATE INDEX IX_ProductAccessory_AccessoryId ON ProductAccessory(AccessoryId);
GO

-- Link products with compatible accessories
-- iPhone 15 Pro
INSERT INTO ProductAccessory (ProductId, AccessoryId) VALUES 
(1, 1), (1, 4), (1, 11), (1, 8);  -- Ốp, Kính, Camera, Giá đỡ

-- Samsung Galaxy S24
INSERT INTO ProductAccessory (ProductId, AccessoryId) VALUES 
(2, 2), (2, 5), (2, 13);  -- Ốp, Kính, Giá đỡ

-- Google Pixel 8
INSERT INTO ProductAccessory (ProductId, AccessoryId) VALUES 
(3, 6);  -- Kính

-- Thêm pin dự phòng, tai nghe, cáp, sạc cho tất cả (universal)
INSERT INTO ProductAccessory (ProductId, AccessoryId) VALUES 
(1, 7), (1, 9), (1, 10), (1, 12), (1, 13), (1, 14), (1, 15), (1, 16), (1, 17), (1, 18), (1, 19), (1, 20),
(2, 7), (2, 9), (2, 10), (2, 12), (2, 13), (2, 14), (2, 15), (2, 16), (2, 17), (2, 18), (2, 19), (2, 20),
(3, 7), (3, 9), (3, 10), (3, 12), (3, 13), (3, 14), (3, 15), (3, 16), (3, 17), (3, 18), (3, 19), (3, 20);
GO
