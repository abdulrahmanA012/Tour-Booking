CREATE DATABASE Tour_Booking;
GO
USE Tour_Booking;
GO
-- table of user <= login+ profile
CREATE TABLE Users
(
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    FirstName    NVARCHAR(50)  NOT NULL,
    LastName     NVARCHAR(50)  NOT NULL,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    Email        NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(256) NOT NULL,
    Phone        NVARCHAR(20)  NULL,
    Age          INT           NULL CHECK (Age BETWEEN 10 AND 120),
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE()
);

-- table of categories <= addprogram
CREATE TABLE Categories
(
    CategoryID   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE
);

-- table of program + tours <= addprogram +search
CREATE TABLE Programs
(
    ProgramID       INT IDENTITY(1,1) PRIMARY KEY,
    ProgramName     NVARCHAR(100) NOT NULL,
    CategoryID      INT           NOT NULL,
    SourcePlace     NVARCHAR(100) NOT NULL,   -- search: From
    Destination     NVARCHAR(100) NOT NULL,   -- search: To
    Description     NVARCHAR(500) NULL,
    DurationDays    INT           NOT NULL CHECK (DurationDays > 0),
    MaxParticipants INT           NOT NULL CHECK (MaxParticipants > 0),
    Rating          DECIMAL(3,1)  NULL CHECK (Rating BETWEEN 1 AND 10),
    Price           DECIMAL(10,2) NOT NULL CHECK (Price >= 0),  -- per traveler
    Notes           NVARCHAR(300) NULL,
    CONSTRAINT FK_Programs_Categories
        FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

-- 4) Table of Schedules  cmbSchedule: dates of each program
CREATE TABLE Schedules
(
    ScheduleID     INT IDENTITY(1,1) PRIMARY KEY,
    ProgramID      INT  NOT NULL,
    StartDate      DATE NOT NULL,
    EndDate        DATE NOT NULL,
    AvailableSeats INT  NOT NULL CHECK (AvailableSeats >= 0),
    CONSTRAINT CK_Schedules_Dates CHECK (EndDate >= StartDate),
    CONSTRAINT FK_Schedules_Programs
        FOREIGN KEY (ProgramID) REFERENCES Programs(ProgramID)
);
-- table of booking <= Booking
CREATE TABLE Bookings
(
    BookingID     INT IDENTITY(1,1) PRIMARY KEY,
    UserID        INT           NOT NULL,
    ScheduleID    INT           NOT NULL,
    CustomerName  NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(100) NOT NULL,
    Phone         NVARCHAR(20)  NULL,
    Travelers     INT           NOT NULL CHECK (Travelers >= 1),
    TotalPrice    DECIMAL(10,2) NOT NULL CHECK (TotalPrice >= 0),
    Status        NVARCHAR(20)  NOT NULL DEFAULT 'Pending'
                  CHECK (Status IN ('Pending','Confirmed','Cancelled')),
    PaymentMethod NVARCHAR(20)  NOT NULL DEFAULT 'Cash'
                  CHECK (PaymentMethod IN ('Cash','Credit Card')),
    BookingDate   DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Bookings_Users
        FOREIGN KEY (UserID)     REFERENCES Users(UserID),
    CONSTRAINT FK_Bookings_Schedules
        FOREIGN KEY (ScheduleID) REFERENCES Schedules(ScheduleID)
);
CREATE TABLE Payments
(
    PaymentID   INT IDENTITY(1,1) PRIMARY KEY,
    BookingID   INT           NOT NULL,
    Amount      DECIMAL(10,2) NOT NULL CHECK (Amount > 0),
    CardNum   CHAR(12)       NULL,
    CardTitle   NVARCHAR(50)  NULL,
    Street      NVARCHAR(150) NULL,
    City        NVARCHAR(50)  NULL,
    PostalCode  NVARCHAR(15)  NULL,
    PaidAt      DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Payments_Bookings
        FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID)
);

--  AuditLog 
CREATE TABLE AuditLog
(
    LogID      INT IDENTITY(1,1) PRIMARY KEY,
    ActionText NVARCHAR(200) NOT NULL,
    ActionDate DATETIME      NOT NULL DEFAULT GETDATE()
);
GO
--- test --- 
select * from Programs;
select * from Users;
select * from Categories;
select * from Schedules;
select * from Bookings;
select * from Payments;
select * from AuditLog;

-- some data --
INSERT INTO Categories (CategoryName) VALUES
('Adventure'), ('Historical'), ('Relaxation'), ('Family-friendly');

INSERT INTO Users(FirstName, LastName, Username, Email, Password, Phone, Age)
VALUES('Admin', 'User', 'admin', 'admin@tours.com', 'admin123', '01000000000', 30),
('Ahmed', 'Ali', 'ahmed', 'ahmed@mail.com', 'ahmed123', '01011111111', 25),
('Sara', 'Hassan', 'sara', 'sara@mail.com', 'sara123', '01022222222', 28),
('Omar', 'Adel', 'omar', 'omar@mail.com', 'omar123', NULL, 31),
('Mona', 'Tarek', 'mona', 'mona@mail.com', 'mona123', '01044444444', 22);

INSERT INTO Programs(ProgramName, CategoryID, SourcePlace, Destination, Description, DurationDays, MaxParticipants, Rating, Price, Notes) VALUES
('Luxor & Karnak Explorer', 2, 'Cairo',  'Luxor',        'Temples and Valley of the Kings', 3, 25, 9.0, 4500.00, 'Guide included'),
('Sharm Relax Break',       3, 'Cairo',  'Sharm El-Sheikh','Beach resort stay',             4, 30, 8.5, 6200.00, 'All inclusive'),
('Siwa Desert Safari',      1, 'Cairo',  'Siwa',         'Dunes, springs and camping',      3, 15, 9.2, 3800.00, 'Bring warm clothes'),
('Alexandria Family Day',   4, 'Cairo',  'Alexandria',   'Library, citadel and seafront',   1, 40, 8.0,  900.00, 'Kids discount'),
('Aswan & Nile Cruise',     2, 'Cairo',  'Aswan',        'Nile cruise with Abu Simbel',     5, 20, 9.5, 8000.00, NULL);

INSERT INTO Schedules (ProgramID, StartDate, EndDate, AvailableSeats) VALUES
(1,'2026-11-05','2026-11-07',25),
(1,'2026-12-20','2026-12-22',25),
(2,'2026-12-01','2026-12-04',30),
(3,'2027-01-10','2027-01-12',15),
(4,'2026-12-15','2026-12-15',40),
(5,'2027-02-01','2027-02-05',20);

INSERT INTO Bookings (UserID, ScheduleID, CustomerName, Email, Phone, Travelers, TotalPrice, Status, PaymentMethod) VALUES
(2,1,'Ahmed Ali','ahmed@mail.com','01011111111',2, 9000.00,'Confirmed','Credit Card'),
(3,3,'Sara Hassan','sara@mail.com','01022222222',1, 6200.00,'Pending','Cash'),
(5,5,'Mona Tarek','mona@mail.com','01044444444',4, 3600.00,'Confirmed','Credit Card');

INSERT INTO Payments (BookingID, Amount, CardNum, CardTitle, Street, City, PostalCode) VALUES
(1, 9000.00,'4242','My Visa','12 Nile St','Cairo','11511'),
(3, 3600.00,'1111',NULL,'5 Garden St','Giza','12511');

INSERT INTO AuditLog (ActionText) VALUES ('Database created with sample data');
GO

 --------test --------- 
SELECT * FROM Programs;

SELECT b.BookingID, b.CustomerName, p.ProgramName, s.StartDate,
       b.Travelers, b.TotalPrice, b.Status
FROM Bookings b
JOIN Schedules s ON b.ScheduleID = s.ScheduleID
JOIN Programs  p ON s.ProgramID  = p.ProgramID;
---
SELECT ProgramID, ProgramName, SourcePlace, Destination, DurationDays, Price
FROM Programs
WHERE SourcePlace = 'Cairo' AND Destination = 'Luxor';
---------------------
select * from Programs;
select * from Users;
SELECT * FROM Programs ORDER BY ProgramID DESC;
SELECT * FROM Schedules ORDER BY ScheduleID DESC;
SELECT * FROM AuditLog;