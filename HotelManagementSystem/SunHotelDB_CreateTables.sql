
-- 1. USERS TABLE
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL
        CHECK (Role IN ('Administrator', 'Receptionist'))
);

-- 2. EMPLOYEES TABLE
CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- 3. GUESTS TABLE
CREATE TABLE Guests (
    GuestID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(250)
);

-- 4. ROOMS TABLE
CREATE TABLE Rooms (
    RoomID INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber NVARCHAR(10) NOT NULL UNIQUE,
    RoomType NVARCHAR(30) NOT NULL,
    PricePerNight DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL
        CHECK (Status IN ('Available', 'Occupied', 'Maintenance'))
);

-- 5. BOOKINGS TABLE
CREATE TABLE Bookings (
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    GuestID INT NOT NULL,
    RoomID INT NOT NULL,
    EmployeeID INT,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    NumberOfGuests INT NOT NULL,
    BookingStatus NVARCHAR(20) NOT NULL
        CHECK (BookingStatus IN ('Pending', 'Confirmed', 'Checked In', 'Checked Out', 'Cancelled')),
    FOREIGN KEY (GuestID) REFERENCES Guests(GuestID),
    FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID),
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    CHECK (CheckOutDate > CheckInDate),
    CHECK (NumberOfGuests > 0)
);

-- 6. PAYMENTS TABLE
CREATE TABLE Payments (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(30) NOT NULL,
    PaymentDate DATE NOT NULL,
    PaymentStatus NVARCHAR(20) NOT NULL,
    FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID),
    CHECK (Amount >= 0)
);

BACKUP DATABASE [SunHotelDB]
TO DISK = 'C:\Users\Public\Documents\SunHotelDB.bak'
WITH INIT;
