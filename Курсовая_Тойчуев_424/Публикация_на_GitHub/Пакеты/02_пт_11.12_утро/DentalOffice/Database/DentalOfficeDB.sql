-- =============================================
-- База данных ИС «Офис стоматолога»
-- Часть 1. Создание таблиц, ключей и ограничений
-- =============================================
IF DB_ID(N'DentalOfficeDB') IS NULL
    CREATE DATABASE DentalOfficeDB;
GO
USE DentalOfficeDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Роли пользователей (коды постоянные, используются в программе)
CREATE TABLE Roles (
    RoleId   INT          NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE
);

-- Состояния записи на приём (коды постоянные)
CREATE TABLE AppointmentStatuses (
    StatusId   INT          NOT NULL CONSTRAINT PK_AppointmentStatuses PRIMARY KEY,
    StatusName NVARCHAR(30) NOT NULL CONSTRAINT UQ_AppointmentStatuses_StatusName UNIQUE
);

-- Специальности врачей
CREATE TABLE Specialties (
    SpecialtyId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Specialties PRIMARY KEY,
    SpecialtyName NVARCHAR(100)     NOT NULL CONSTRAINT UQ_Specialties_SpecialtyName UNIQUE
);

-- Врачи
CREATE TABLE Doctors (
    DoctorId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Doctors PRIMARY KEY,
    LastName   NVARCHAR(50) NOT NULL,
    FirstName  NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50) NULL,
    Phone      NVARCHAR(20) NOT NULL,
    Cabinet    NVARCHAR(10) NOT NULL,
    IsActive   BIT NOT NULL CONSTRAINT DF_Doctors_IsActive DEFAULT (1),
    CONSTRAINT CK_Doctors_LastName CHECK (LEN(LTRIM(RTRIM(LastName))) > 0)
);

-- Специальности врачей (связь «многие ко многим»)
CREATE TABLE DoctorSpecialties (
    DoctorId    INT NOT NULL,
    SpecialtyId INT NOT NULL,
    CONSTRAINT PK_DoctorSpecialties PRIMARY KEY (DoctorId, SpecialtyId),
    CONSTRAINT FK_DoctorSpecialties_Doctors FOREIGN KEY (DoctorId)
        REFERENCES Doctors (DoctorId) ON DELETE CASCADE,
    CONSTRAINT FK_DoctorSpecialties_Specialties FOREIGN KEY (SpecialtyId)
        REFERENCES Specialties (SpecialtyId)
);

-- Пациенты
CREATE TABLE Patients (
    PatientId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Patients PRIMARY KEY,
    LastName         NVARCHAR(50)  NOT NULL,
    FirstName        NVARCHAR(50)  NOT NULL,
    MiddleName       NVARCHAR(50)  NULL,
    BirthDate        DATE          NOT NULL,
    Phone            NVARCHAR(20)  NOT NULL,
    Address          NVARCHAR(200) NULL,
    Allergies        NVARCHAR(500) NULL,
    RegistrationDate DATE NOT NULL CONSTRAINT DF_Patients_RegistrationDate DEFAULT (CAST(GETDATE() AS DATE)),
    CONSTRAINT CK_Patients_LastName CHECK (LEN(LTRIM(RTRIM(LastName))) > 0),
    CONSTRAINT CK_Patients_BirthDate CHECK (BirthDate >= '19000101' AND BirthDate <= RegistrationDate)
);
CREATE INDEX IX_Patients_LastName ON Patients (LastName);
CREATE INDEX IX_Patients_Phone ON Patients (Phone);

-- Услуги (прайс-лист)
CREATE TABLE Services (
    ServiceId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Services PRIMARY KEY,
    ServiceName     NVARCHAR(150) NOT NULL CONSTRAINT UQ_Services_ServiceName UNIQUE,
    Price           DECIMAL(10,2) NOT NULL,
    DurationMinutes INT NOT NULL,
    IsActive        BIT NOT NULL CONSTRAINT DF_Services_IsActive DEFAULT (1),
    CONSTRAINT CK_Services_Price CHECK (Price > 0),
    CONSTRAINT CK_Services_Duration CHECK (DurationMinutes BETWEEN 5 AND 480)
);

-- Пользователи (сотрудники)
CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Login        NVARCHAR(50) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    PasswordHash NVARCHAR(64) NOT NULL,
    LastName     NVARCHAR(50) NOT NULL,
    FirstName    NVARCHAR(50) NOT NULL,
    MiddleName   NVARCHAR(50) NULL,
    RoleId       INT NOT NULL,
    DoctorId     INT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles (RoleId),
    CONSTRAINT FK_Users_Doctors FOREIGN KEY (DoctorId) REFERENCES Doctors (DoctorId),
    CONSTRAINT CK_Users_PasswordHash CHECK (LEN(PasswordHash) = 64),
    -- карточка врача указывается только для роли «Врач»
    CONSTRAINT CK_Users_Doctor CHECK ((RoleId = 3 AND DoctorId IS NOT NULL) OR (RoleId <> 3 AND DoctorId IS NULL))
);
-- у одного врача не больше одной учётной записи
CREATE UNIQUE INDEX UX_Users_DoctorId ON Users (DoctorId) WHERE DoctorId IS NOT NULL;

-- Записи на приём
CREATE TABLE Appointments (
    AppointmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Appointments PRIMARY KEY,
    PatientId     INT NOT NULL,
    DoctorId      INT NOT NULL,
    UserId        INT NOT NULL,
    StatusId      INT NOT NULL CONSTRAINT DF_Appointments_StatusId DEFAULT (1),
    StartTime     DATETIME2(0) NOT NULL,
    EndTime       DATETIME2(0) NOT NULL,
    Complaint     NVARCHAR(500) NULL,
    Diagnosis     NVARCHAR(500) NULL,
    IsPaid        BIT NOT NULL CONSTRAINT DF_Appointments_IsPaid DEFAULT (0),
    CreatedAt     DATETIME2(0) NOT NULL CONSTRAINT DF_Appointments_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Appointments_Patients FOREIGN KEY (PatientId) REFERENCES Patients (PatientId),
    CONSTRAINT FK_Appointments_Doctors FOREIGN KEY (DoctorId) REFERENCES Doctors (DoctorId),
    CONSTRAINT FK_Appointments_Users FOREIGN KEY (UserId) REFERENCES Users (UserId),
    CONSTRAINT FK_Appointments_AppointmentStatuses FOREIGN KEY (StatusId) REFERENCES AppointmentStatuses (StatusId),
    CONSTRAINT CK_Appointments_Time CHECK (EndTime > StartTime),
    -- оплатить можно только завершённый приём
    CONSTRAINT CK_Appointments_IsPaid CHECK (IsPaid = 0 OR StatusId = 2)
);
CREATE INDEX IX_Appointments_Doctor_Start ON Appointments (DoctorId, StartTime);
CREATE INDEX IX_Appointments_PatientId ON Appointments (PatientId);

-- Услуги, оказанные на приёме
CREATE TABLE AppointmentServices (
    AppointmentServiceId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppointmentServices PRIMARY KEY,
    AppointmentId        INT NOT NULL,
    ServiceId            INT NOT NULL,
    ToothNumber          TINYINT NULL,
    Quantity             INT NOT NULL CONSTRAINT DF_AppointmentServices_Quantity DEFAULT (1),
    Price                DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_AppointmentServices_Appointments FOREIGN KEY (AppointmentId)
        REFERENCES Appointments (AppointmentId) ON DELETE CASCADE,
    CONSTRAINT FK_AppointmentServices_Services FOREIGN KEY (ServiceId) REFERENCES Services (ServiceId),
    -- номер зуба: первая цифра 1–4 (четверть), вторая 1–8
    CONSTRAINT CK_AppointmentServices_Tooth CHECK (ToothNumber IS NULL OR
        (ToothNumber / 10 BETWEEN 1 AND 4 AND ToothNumber % 10 BETWEEN 1 AND 8)),
    CONSTRAINT CK_AppointmentServices_Quantity CHECK (Quantity >= 1),
    CONSTRAINT CK_AppointmentServices_Price CHECK (Price >= 0)
);
GO

-- =============================================
-- Часть 2. Наполнение таблиц данными
-- Все персональные данные вымышленные
-- =============================================
INSERT INTO Roles (RoleId, RoleName) VALUES
(1, N'Администратор'), (2, N'Регистратор'), (3, N'Врач');

INSERT INTO AppointmentStatuses (StatusId, StatusName) VALUES
(1, N'Запланирован'), (2, N'Завершён'), (3, N'Отменён'), (4, N'Неявка');

INSERT INTO Specialties (SpecialtyName) VALUES
(N'Терапевт'), (N'Хирург'), (N'Ортопед'), (N'Ортодонт'), (N'Гигиенист');

INSERT INTO Doctors (LastName, FirstName, MiddleName, Phone, Cabinet, IsActive) VALUES
(N'Иванова', N'Мария', N'Сергеевна', N'+7 (900) 111-22-01', N'101', 1),
(N'Петров', N'Алексей', N'Игоревич', N'+7 (900) 111-22-02', N'102', 1),
(N'Смирнова', N'Ольга', N'Викторовна', N'+7 (900) 111-22-03', N'103', 1),
(N'Кузьмин', N'Денис', NULL, N'+7 (900) 111-22-04', N'104', 1);

INSERT INTO DoctorSpecialties (DoctorId, SpecialtyId) VALUES
(1, 1), (1, 5), (2, 2), (3, 3), (3, 1), (4, 4);

INSERT INTO Patients (LastName, FirstName, MiddleName, BirthDate, Phone, Address, Allergies, RegistrationDate) VALUES
(N'Алексеев', N'Павел', N'Андреевич', '19850314', N'+7 (911) 200-10-01', N'ул. Учебная, д. 1, кв. 5', NULL, '20261102'),
(N'Борисова', N'Анна', N'Петровна', '19920721', N'+7 (911) 200-10-02', N'ул. Учебная, д. 3, кв. 12', N'Лидокаин', '20261102'),
(N'Васильев', N'Игорь', NULL, '19780105', N'+7 (911) 200-10-03', NULL, NULL, '20261105'),
(N'Григорьева', N'Елена', N'Олеговна', '20010930', N'+7 (911) 200-10-04', N'пр. Примерный, д. 10', N'Пенициллин', '20261110'),
(N'Дмитриев', N'Сергей', N'Николаевич', '19650218', N'+7 (911) 200-10-05', NULL, NULL, '20261112'),
(N'Егорова', N'Татьяна', NULL, '19990611', N'+7 (911) 200-10-06', N'ул. Тестовая, д. 7', NULL, '20261115'),
(N'Жуков', N'Максим', N'Ильич', '20100402', N'+7 (911) 200-10-07', N'ул. Тестовая, д. 9', NULL, '20261118'),
(N'Зайцева', N'Ирина', N'Андреевна', '19870827', N'+7 (911) 200-10-08', NULL, N'Латекс', '20261120'),
(N'Ильин', N'Роман', NULL, '19951212', N'+7 (911) 200-10-09', NULL, NULL, '20261125'),
(N'Карпова', N'Светлана', N'Юрьевна', '19730316', N'+7 (911) 200-10-10', N'пр. Примерный, д. 2', NULL, '20261201');

INSERT INTO Services (ServiceName, Price, DurationMinutes, IsActive) VALUES
(N'Консультация стоматолога', 800.00, 20, 1),
(N'Осмотр и составление плана лечения', 1200.00, 30, 1),
(N'Прицельный рентгеновский снимок', 500.00, 10, 1),
(N'Местная анестезия', 600.00, 10, 1),
(N'Лечение кариеса (пломба светового отверждения)', 4500.00, 60, 1),
(N'Лечение пульпита (один канал)', 3500.00, 60, 1),
(N'Удаление зуба простое', 2500.00, 30, 1),
(N'Удаление зуба сложное', 5000.00, 60, 1),
(N'Профессиональная гигиена полости рта', 4000.00, 60, 1),
(N'Фторирование зубов', 1000.00, 20, 1),
(N'Коронка металлокерамическая', 15000.00, 60, 1),
(N'Снятие слепка', 1500.00, 20, 1),
(N'Консультация ортодонта', 1000.00, 30, 1),
(N'Отбеливание (устаревшая методика)', 9000.00, 90, 0);

-- Пароли: admin — Admin123, reg — Reg123, врачи — Doc123 (хранится хеш SHA-256)
INSERT INTO Users (Login, PasswordHash, LastName, FirstName, MiddleName, RoleId, DoctorId, IsActive) VALUES
(N'admin', N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2', N'Орлов', N'Виктор', N'Павлович', 1, NULL, 1),
(N'reg', N'5c518d4a6e87e0e15d068c136860f4147c376d994e1f391057d71757175a40f8', N'Соколова', N'Дарья', N'Андреевна', 2, NULL, 1),
(N'ivanova', N'bd5d07fe25eb30e2bcd15461cedb164a03ab6f69821cdaeddc3e5d3430110813', N'Иванова', N'Мария', N'Сергеевна', 3, 1, 1),
(N'petrov', N'bd5d07fe25eb30e2bcd15461cedb164a03ab6f69821cdaeddc3e5d3430110813', N'Петров', N'Алексей', N'Игоревич', 3, 2, 1),
(N'smirnova', N'bd5d07fe25eb30e2bcd15461cedb164a03ab6f69821cdaeddc3e5d3430110813', N'Смирнова', N'Ольга', N'Викторовна', 3, 3, 1),
(N'reg2', N'5c518d4a6e87e0e15d068c136860f4147c376d994e1f391057d71757175a40f8', N'Лебедев', N'Олег', NULL, 2, NULL, 0);

-- Записи: проведённые приёмы (прошлые даты) и запланированные
INSERT INTO Appointments (PatientId, DoctorId, UserId, StatusId, StartTime, EndTime, Complaint, Diagnosis, IsPaid, CreatedAt) VALUES
(1, 1, 2, 2, '20261201 10:00', '20261201 11:00', N'Боль от холодного в зубе 36', N'Кариес дентина 36', 1, '20261125 12:00'),
(2, 1, 2, 2, '20261202 12:00', '20261202 13:00', N'Плановая чистка', N'Зубной налёт', 1, '20261126 09:30'),
(3, 2, 2, 2, '20261203 09:00', '20261203 09:30', N'Подвижность зуба 48', N'Хронический периодонтит 48', 1, '20261128 15:00'),
(4, 3, 2, 2, '20261204 14:00', '20261204 15:00', N'Скол коронки зуба 21', N'Перелом коронки зуба 21', 0, '20261130 10:10'),
(5, 1, 2, 3, '20261205 16:00', '20261205 17:00', NULL, NULL, 0, '20261201 11:00'),
(6, 2, 2, 4, '20261207 11:00', '20261207 11:30', NULL, NULL, 0, '20261202 16:20'),
(7, 4, 2, 2, '20261208 15:00', '20261208 15:30', N'Неровные зубы', N'Скученность зубов', 1, '20261203 13:45'),
(8, 1, 2, 1, '20261210 10:00', '20261210 11:00', N'Боль при накусывании', NULL, 0, '20261208 09:00'),
(9, 1, 2, 1, '20261210 11:00', '20261210 11:30', NULL, NULL, 0, '20261208 09:15'),
(10, 2, 2, 1, '20261210 12:00', '20261210 12:30', NULL, NULL, 0, '20261208 10:00'),
(1, 3, 2, 1, '20261211 09:00', '20261211 10:00', N'Протезирование', NULL, 0, '20261208 11:30'),
(2, 1, 2, 1, '20261211 14:00', '20261211 15:00', N'Повторный осмотр', NULL, 0, '20261208 12:00');

-- Цена в строке — цена услуги на дату приёма
INSERT INTO AppointmentServices (AppointmentId, ServiceId, ToothNumber, Quantity, Price) VALUES
(1, 3, 36, 1, 500.00),
(1, 4, 36, 1, 600.00),
(1, 5, 36, 1, 4500.00),
(2, 9, NULL, 1, 4000.00),
(2, 10, NULL, 1, 1000.00),
(3, 3, 48, 1, 500.00),
(3, 4, 48, 1, 600.00),
(3, 7, 48, 1, 2500.00),
(4, 2, NULL, 1, 1200.00),
(4, 12, 21, 2, 1500.00),
(7, 13, NULL, 1, 1000.00);

-- Даты записей выше даны для примера (запланированные — на 10 и 11.12.2026).
-- Сдвигаем их так, чтобы запланированные записи были сегодня и завтра,
-- а проведённые приёмы — в прошлом, в какой бы день ни создавалась база.
DECLARE @Shift INT = DATEDIFF(DAY, '20261210', CAST(GETDATE() AS DATE));
UPDATE Appointments
SET StartTime = DATEADD(DAY, @Shift, StartTime),
    EndTime   = DATEADD(DAY, @Shift, EndTime),
    CreatedAt = DATEADD(DAY, @Shift, CreatedAt);
GO
