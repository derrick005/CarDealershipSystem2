USE CarDealershipDB;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        Role NVARCHAR(30) NOT NULL DEFAULT 'Salesperson',
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID('dbo.Vehicles', 'U') IS NULL
BEGIN
    CREATE TABLE Vehicles (
        VehicleID INT IDENTITY(1,1) PRIMARY KEY,
        Make NVARCHAR(50) NOT NULL,
        Model NVARCHAR(50) NOT NULL,
        Year INT NOT NULL,
        VIN NVARCHAR(17) NOT NULL UNIQUE,
        Color NVARCHAR(30) NOT NULL,
        Mileage INT NOT NULL DEFAULT 0,
        Price DECIMAL(12, 2) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Available',
        ImagePath NVARCHAR(255) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID('dbo.Customers', 'U') IS NULL
BEGIN
    CREATE TABLE Customers (
        CustomerID INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(20) NOT NULL,
        Email NVARCHAR(100) NULL,
        Address NVARCHAR(255) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID('dbo.Sales', 'U') IS NULL
BEGIN
    CREATE TABLE Sales (
        SaleID INT IDENTITY(1,1) PRIMARY KEY,
        VehicleID INT NOT NULL,
        CustomerID INT NOT NULL,
        UserID INT NOT NULL,
        SaleDate DATETIME NOT NULL DEFAULT GETDATE(),
        VehiclePrice DECIMAL(12, 2) NOT NULL,
        Discount DECIMAL(12, 2) NOT NULL DEFAULT 0,
        TaxAmount DECIMAL(12, 2) NOT NULL DEFAULT 0,
        TotalAmount DECIMAL(12, 2) NOT NULL,
        PaymentMethod NVARCHAR(30) NOT NULL,
        Notes NVARCHAR(255) NULL,
        CONSTRAINT FK_Sales_Vehicles FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID),
        CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
        CONSTRAINT FK_Sales_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, Password, FullName, Role)
    VALUES ('admin', 'admin123', 'System Administrator', 'Admin');
END
GO

