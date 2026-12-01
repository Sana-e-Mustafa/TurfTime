IF OBJECT_ID('dbo.Turfs') IS NULL
CREATE TABLE Turfs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Sport NVARCHAR(50) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    PricePerHour DECIMAL(10,2) NOT NULL
);

IF OBJECT_ID('dbo.Bookings') IS NULL
CREATE TABLE Bookings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TurfId INT NOT NULL FOREIGN KEY REFERENCES Turfs(Id),
    PlayerId NVARCHAR(450) NOT NULL,
    BookingDate DATE NOT NULL,
    Slot NVARCHAR(20) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Confirmed'
);

IF NOT EXISTS (SELECT 1 FROM Turfs)
INSERT INTO Turfs (Name, Sport, City, PricePerHour) VALUES
('Green Arena', 'Football', 'Lahore', 3000),
('Cricket Hub', 'Cricket', 'Karachi', 4000),
('Smash Court', 'Badminton', 'Islamabad', 1500);