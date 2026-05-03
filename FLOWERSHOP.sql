-- Таблица клиентов
CREATE TABLE Clients (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    RegistrationDate DATETIME NOT NULL,
    TotalPurchases DECIMAL(18,2) DEFAULT 0
)

-- Таблица товаров
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NULL,
    Price DECIMAL(18,2) NOT NULL,
    Quantity INT NOT NULL
)

-- Таблица продаж
CREATE TABLE Sales (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SaleDate DATETIME NOT NULL,
    ClientId INT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Clients(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
)

-- Добавим немного тестовых данных
INSERT INTO Products (Name, Category, Price, Quantity) VALUES
('Розы белые', 'Розы', 350, 100),
('Тюльпаны', 'Тюльпаны', 120, 150),
('Хризантемы', 'Хризантемы', 350, 80),
('Лилии', 'Лилии', 1200, 60),
('Букет "Нежность"', 'Букеты', 1850, 20)

INSERT INTO Clients (FullName, Phone, Email, RegistrationDate, TotalPurchases) VALUES
('Волков Олег', '+7-999-123-45-67', 'volkov.o@mail.ru', GETDATE(), 0),
('Анна Матвеева', '+7-999-234-56-78', 'annmat@mail.ru', GETDATE(), 0),
('Илья', '+7-999-345-67-89', 'ill2001@mail.ru', GETDATE(), 0)