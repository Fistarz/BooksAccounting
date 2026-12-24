USE master;
GO
--Бд
IF DB_ID(N'BooksAccounting') IS NULL
BEGIN
    CREATE DATABASE BooksAccounting;
END;
GO

USE BooksAccounting;
GO
--таблица авторов
IF OBJECT_ID(N'dbo.Authors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Authors
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
END;
GO

--таблица категорий
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL
    );
END;
GO

-- таблица книг
IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Year INT NULL,
        IsAvailable BIT NOT NULL DEFAULT 1,
        AuthorId INT NOT NULL,
        CategoryId INT NOT NULL,

        CONSTRAINT FK_Books_Authors
            FOREIGN KEY (AuthorId)
            REFERENCES dbo.Authors(Id),

        CONSTRAINT FK_Books_Categories
            FOREIGN KEY (CategoryId)
            REFERENCES dbo.Categories(Id)
    );
END;
GO

-- Добавление авторов
IF NOT EXISTS (SELECT 1 FROM dbo.Authors)
BEGIN
    INSERT INTO dbo.Authors (Name)
    VALUES
        (N'Лев Толстой'),
        (N'Фёдор Достоевский'),
        (N'Александр Пушкин'),
        (N'Михаил Булгаков'),
        (N'Антон Чехов');
END;
GO

-- Добавление категорий
IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
BEGIN
    INSERT INTO dbo.Categories (Name)
    VALUES
        (N'Роман'),
        (N'Поэзия'),
        (N'Драма'),
        (N'Фантастика'),
        (N'Классика');
END;
GO

-- Добавление книг
IF NOT EXISTS (SELECT 1 FROM dbo.Books)
BEGIN
    INSERT INTO dbo.Books
        (Title, Year, IsAvailable, AuthorId, CategoryId)
    VALUES
        (N'Война и мир', 1869, 1, 1, 1),
        (N'Преступление и наказание', 1866, 1, 2, 1),
        (N'Евгений Онегин', 1833, 1, 3, 2),
        (N'Мастер и Маргарита', 1967, 1, 4, 5),
        (N'Вишнёвый сад', 1904, 0, 5, 3);
END;
GO

--Проверка 
SELECT * FROM dbo.Authors;
SELECT * FROM dbo.Categories;

SELECT
    b.Id,
    b.Title,
    b.Year,
    b.IsAvailable,
    a.Name AS Author,
    c.Name AS Category
FROM dbo.Books b
INNER JOIN dbo.Authors a ON b.AuthorId = a.Id
INNER JOIN dbo.Categories c ON b.CategoryId = c.Id;
GO
