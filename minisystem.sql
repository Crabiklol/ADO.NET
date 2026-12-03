CREATE DATABASE StoreDB;
GO
USE StoreDB;
GO

CREATE TABLE Categories (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(100) NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    CategoryId INT FOREIGN KEY REFERENCES Categories(Id)
);

INSERT INTO Categories (Name) VALUES ('Электроника'), ('Одежда'), ('Книги');
INSERT INTO Products (Title, Price, CategoryId) VALUES 
('Ноутбук', 55000.00, 1),
('Смартфон', 35000.00, 1),
('Футболка', 1500.00, 2),
('Джинсы', 3500.00, 2);


