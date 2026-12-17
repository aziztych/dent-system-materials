-- =============================================
-- База данных ИС «Складской учёт» (продуктовый склад)
-- Часть 1. Создание таблиц, ключей и ограничений
-- =============================================
-- повторный запуск пересоздаёт базу с исходными данными
USE master;
GO
IF DB_ID(N'WarehouseDB') IS NOT NULL
BEGIN
    ALTER DATABASE WarehouseDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE WarehouseDB;
END
GO
CREATE DATABASE WarehouseDB;
GO
USE WarehouseDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Роли пользователей (коды постоянные, используются в программе)
CREATE TABLE Roles (
    RoleId   INT          NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE
);

-- Пользователи программы (пароль хранится только в виде хеша PBKDF2 с солью)
CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Login        NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    PasswordHash NVARCHAR(64)  NOT NULL,
    PasswordSalt NVARCHAR(32)  NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    RoleId       INT NOT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles (RoleId),
    CONSTRAINT CK_Users_PasswordHash CHECK (LEN(PasswordHash) = 64),
    CONSTRAINT CK_Users_PasswordSalt CHECK (LEN(PasswordSalt) = 32),
    CONSTRAINT CK_Users_Login CHECK (LEN(LTRIM(RTRIM(Login))) >= 3),
    CONSTRAINT CK_Users_FullName CHECK (LEN(LTRIM(RTRIM(FullName))) > 0)
);

-- Единицы измерения (штуки, килограммы, коробки, бутылки и др.)
CREATE TABLE Units (
    UnitId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY,
    UnitName NVARCHAR(20) NOT NULL CONSTRAINT UQ_Units_UnitName UNIQUE,
    CONSTRAINT CK_Units_UnitName CHECK (LEN(LTRIM(RTRIM(UnitName))) > 0)
);

-- Товары: наименование, единица измерения, место хранения (полка), количество на складе
CREATE TABLE Products (
    ProductId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    ProductName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Products_ProductName UNIQUE,
    UnitId      INT NOT NULL,
    Shelf       NVARCHAR(10)  NOT NULL,
    Quantity    DECIMAL(12,3) NOT NULL CONSTRAINT DF_Products_Quantity DEFAULT (0),
    MinQuantity DECIMAL(12,3) NOT NULL CONSTRAINT DF_Products_MinQuantity DEFAULT (0),
    CONSTRAINT FK_Products_Units FOREIGN KEY (UnitId) REFERENCES Units (UnitId),
    CONSTRAINT CK_Products_ProductName CHECK (LEN(LTRIM(RTRIM(ProductName))) > 0),
    CONSTRAINT CK_Products_Shelf CHECK (LEN(LTRIM(RTRIM(Shelf))) > 0),
    -- остаток не может стать отрицательным ни при каком способе изменения данных
    CONSTRAINT CK_Products_Quantity CHECK (Quantity >= 0),
    CONSTRAINT CK_Products_MinQuantity CHECK (MinQuantity >= 0)
);
CREATE INDEX IX_Products_Shelf ON Products (Shelf);

-- Поставщики
CREATE TABLE Suppliers (
    SupplierId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
    CompanyName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Suppliers_CompanyName UNIQUE,
    Address     NVARCHAR(200) NOT NULL,
    Phone       NVARCHAR(20)  NOT NULL,
    CONSTRAINT CK_Suppliers_CompanyName CHECK (LEN(LTRIM(RTRIM(CompanyName))) > 0),
    CONSTRAINT CK_Suppliers_Phone CHECK (Phone NOT LIKE N'%[^0-9+() -]%' AND LEN(Phone) >= 5)
);

-- Покупатели (клиенты)
CREATE TABLE Customers (
    CustomerId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    CompanyName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Customers_CompanyName UNIQUE,
    Address     NVARCHAR(200) NOT NULL,
    Phone       NVARCHAR(20)  NOT NULL,
    CONSTRAINT CK_Customers_CompanyName CHECK (LEN(LTRIM(RTRIM(CompanyName))) > 0),
    CONSTRAINT CK_Customers_Phone CHECK (Phone NOT LIKE N'%[^0-9+() -]%' AND LEN(Phone) >= 5)
);

-- Приход товара от поставщика (шапка документа)
CREATE TABLE Receipts (
    ReceiptId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Receipts PRIMARY KEY,
    ReceiptDate DATE NOT NULL,
    SupplierId  INT  NOT NULL,
    UserId      INT  NOT NULL,
    CONSTRAINT FK_Receipts_Suppliers FOREIGN KEY (SupplierId) REFERENCES Suppliers (SupplierId),
    CONSTRAINT FK_Receipts_Users FOREIGN KEY (UserId) REFERENCES Users (UserId)
);
CREATE INDEX IX_Receipts_SupplierId ON Receipts (SupplierId);

-- Позиции прихода
CREATE TABLE ReceiptItems (
    ReceiptItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReceiptItems PRIMARY KEY,
    ReceiptId     INT NOT NULL,
    ProductId     INT NOT NULL,
    Quantity      DECIMAL(12,3) NOT NULL,
    CONSTRAINT FK_ReceiptItems_Receipts FOREIGN KEY (ReceiptId) REFERENCES Receipts (ReceiptId),
    CONSTRAINT FK_ReceiptItems_Products FOREIGN KEY (ProductId) REFERENCES Products (ProductId),
    CONSTRAINT CK_ReceiptItems_Quantity CHECK (Quantity > 0),
    -- один товар в одном приходе указывается одной строкой
    CONSTRAINT UQ_ReceiptItems_Product UNIQUE (ReceiptId, ProductId)
);
CREATE INDEX IX_ReceiptItems_ProductId ON ReceiptItems (ProductId);

-- Расходная накладная покупателю (шапка документа)
CREATE TABLE Shipments (
    ShipmentId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Shipments PRIMARY KEY,
    ShipmentDate DATE NOT NULL,
    CustomerId   INT  NOT NULL,
    UserId       INT  NOT NULL,
    CONSTRAINT FK_Shipments_Customers FOREIGN KEY (CustomerId) REFERENCES Customers (CustomerId),
    CONSTRAINT FK_Shipments_Users FOREIGN KEY (UserId) REFERENCES Users (UserId)
);
CREATE INDEX IX_Shipments_CustomerId ON Shipments (CustomerId);

-- Позиции расходной накладной
CREATE TABLE ShipmentItems (
    ShipmentItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ShipmentItems PRIMARY KEY,
    ShipmentId     INT NOT NULL,
    ProductId      INT NOT NULL,
    Quantity       DECIMAL(12,3) NOT NULL,
    CONSTRAINT FK_ShipmentItems_Shipments FOREIGN KEY (ShipmentId) REFERENCES Shipments (ShipmentId),
    CONSTRAINT FK_ShipmentItems_Products FOREIGN KEY (ProductId) REFERENCES Products (ProductId),
    CONSTRAINT CK_ShipmentItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT UQ_ShipmentItems_Product UNIQUE (ShipmentId, ProductId)
);
CREATE INDEX IX_ShipmentItems_ProductId ON ShipmentItems (ProductId);
GO

-- =============================================
-- Часть 2. Начальные данные (вымышленные)
-- =============================================
INSERT INTO Roles (RoleId, RoleName) VALUES
(1, N'Администратор'), (2, N'Кладовщик'), (3, N'Менеджер');

-- Пароли: admin / Admin123, sklad1 и sklad2 / Sklad123, manager1 / Manager123
-- (PBKDF2-HMAC-SHA256, 10000 итераций; соль 16 байт и хеш 32 байта записаны шестнадцатеричной строкой)
INSERT INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive) VALUES
(N'admin',    N'fd6b12ac19fb2ba0c336d91773cee0d2690f6290a3b2b41c3f21dd3c5b895d58', N'b91e73055296fc749c4df839516ae44b', N'Григорьев Олег Николаевич', 1, 1),
(N'sklad1',   N'2fcbfa67a0f16586066c9ac5bd68ca5225379c4fcbd9240e61352f75f8810710', N'44234adaf9b4599f0fbc27c605e8f38d', N'Лебедев Артём Игоревич', 2, 1),
(N'sklad2',   N'4c085651fb3520d931bc0abf82b678e39c6d353133066f9c8efff948fdb48bf8', N'5e13ef020f6168c8941d71e81a3e0b63', N'Зайцева Нина Петровна', 2, 0),
(N'manager1', N'e323715575bf530dd008e0cc112c12ab73c9b47cf04615343eaf0140e41d59cf', N'0bcc3d94b7f95d8c7c12f6a7e4b905f4', N'Комарова Ирина Сергеевна', 3, 1);

INSERT INTO Units (UnitName) VALUES (N'шт'), (N'кг'), (N'коробка'), (N'бутылка');

-- Количество товаров заполняется ниже по проведённым приходам и расходам
INSERT INTO Products (ProductName, UnitId, Shelf, MinQuantity) VALUES
(N'Мука пшеничная высший сорт', 2, N'А-01', 100),
(N'Сахар-песок',                2, N'А-02', 80),
(N'Рис круглозёрный',           2, N'А-03', 30),
(N'Гречка ядрица',              2, N'А-04', 50),
(N'Макароны «Перья»',           3, N'Б-01', 10),
(N'Масло подсолнечное 1 л',     4, N'Б-02', 20),
(N'Вода питьевая 1,5 л',        4, N'Б-03', 40),
(N'Сок яблочный 1 л',           4, N'Б-04', 12),
(N'Молоко 3,2 % 1 л',           3, N'В-01', 8),
(N'Сыр полутвёрдый',            2, N'В-02', 15),
(N'Яйцо куриное С1 (10 шт.)',   3, N'В-03', 3),
(N'Чай чёрный листовой 100 г',  1, N'Г-01', 30),
(N'Кофе молотый 250 г',         1, N'Г-02', 8),
(N'Печенье овсяное',            3, N'Г-03', 2),
(N'Соль поваренная 1 кг',       1, N'Г-04', 10);

INSERT INTO Suppliers (CompanyName, Address, Phone) VALUES
(N'ООО «Северная мельница»',  N'Санкт-Петербург, Складской пр., д. 12', N'+7 (812) 410-20-01'),
(N'ООО «Бакалея-Опт»',        N'Санкт-Петербург, ул. Портовая, д. 5', N'+7 (812) 410-20-02'),
(N'АО «Молочный двор»',       N'Ленинградская обл., г. Гатчина, ул. Заводская, д. 3', N'+7 (813) 714-30-03'),
(N'ООО «Невские напитки»',    N'Санкт-Петербург, ул. Обводная, д. 40', N'+7 (812) 410-20-04'),
(N'ООО «Чайная компания»',    N'Санкт-Петербург, наб. Грузовая, д. 8', N'+7 (812) 410-20-05');

INSERT INTO Customers (CompanyName, Address, Phone) VALUES
(N'ООО «Продукты у дома»',       N'Санкт-Петербург, ул. Садовая, д. 21', N'+7 (812) 520-11-01'),
(N'ООО «Кафе „Ладога“»',         N'Санкт-Петербург, пр. Невский, д. 90', N'+7 (812) 520-11-02'),
(N'ООО «Столовая „Обед“»',       N'Санкт-Петербург, ул. Заводская, д. 7', N'+7 (812) 520-11-03'),
(N'АО «Гастроном на Садовой»',   N'Санкт-Петербург, ул. Садовая, д. 44', N'+7 (812) 520-11-04'),
(N'ООО «Минимаркет „Сосед“»',    N'Санкт-Петербург, ул. Ленская, д. 2', N'+7 (812) 520-11-05');

-- Приходы (кладовщик sklad1, UserId = 2)
INSERT INTO Receipts (ReceiptDate, SupplierId, UserId) VALUES
('20261201', 1, 2), ('20261201', 2, 2), ('20261202', 3, 2),
('20261203', 4, 2), ('20261205', 2, 2), ('20261208', 3, 2), ('20261210', 5, 2);
INSERT INTO ReceiptItems (ReceiptId, ProductId, Quantity) VALUES
(1, 1, 500), (1, 2, 300),
(2, 3, 200), (2, 4, 200), (2, 5, 40), (2, 15, 60),
(3, 9, 30), (3, 10, 50), (3, 11, 20),
(4, 6, 120), (4, 7, 200), (4, 8, 96),
(5, 2, 100), (5, 4, 80), (5, 14, 20),
(6, 9, 25), (6, 10, 30.5),
(7, 12, 60), (7, 13, 40);

-- Расходные накладные
INSERT INTO Shipments (ShipmentDate, CustomerId, UserId) VALUES
('20261203', 1, 2), ('20261204', 2, 2), ('20261206', 3, 2),
('20261209', 4, 2), ('20261211', 5, 2), ('20261214', 1, 2);
INSERT INTO ShipmentItems (ShipmentId, ProductId, Quantity) VALUES
(1, 1, 120), (1, 2, 90), (1, 9, 12), (1, 15, 20),
(2, 10, 18.5), (2, 9, 15), (2, 11, 10), (2, 13, 12),
(3, 1, 250), (3, 3, 160), (3, 4, 70), (3, 5, 32),
(4, 6, 90), (4, 7, 150), (4, 8, 80), (4, 12, 20),
(5, 2, 260), (5, 11, 8), (5, 14, 17), (5, 15, 25),
(6, 9, 24), (6, 10, 40), (6, 13, 18);

-- Остаток каждого товара = приход − расход (O = P − R)
UPDATE p SET Quantity =
    ISNULL((SELECT SUM(ri.Quantity) FROM ReceiptItems ri WHERE ri.ProductId = p.ProductId), 0)
  - ISNULL((SELECT SUM(si.Quantity) FROM ShipmentItems si WHERE si.ProductId = p.ProductId), 0)
FROM Products p;
GO
