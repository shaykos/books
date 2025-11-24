
create database Books
go

use Books
go

-- יצירת טבלת סופרים
CREATE TABLE Authors (
    AuthorID INT IDENTITY(1,1) PRIMARY KEY,
    AuthorName NVARCHAR(100) NOT NULL
);

-- יצירת טבלת ספרים
CREATE TABLE Books (
    BookID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    AuthorID INT NULL,
    FOREIGN KEY (AuthorID) REFERENCES Authors(AuthorID)
);

-- הזנת 10 סופרים
INSERT INTO Authors (AuthorName)
VALUES
('יאיר לפיד'),
('אתגר קרת'),
('אורלי קסטל-בלום'),
('דוד גרוסמן'),
('עמוס עוז'),
('ש"י עגנון'),
('מאיר שלו'),
('אהרן אפלפלד'),
('גליה עוז'),
('נעמי רגן');  -- זה יהיה סופר ללא ספרים למשל
go

-- הזנת 10 ספרים – חלקם משויכים לסופרים, חלקם יכולים להיות AuthorID NULL
INSERT INTO Books (Title, AuthorID)
VALUES
('ספר 1', 1),
('ספר 2', 2),
('ספר 3', 3),
('ספר 4', 4),
('ספר 5', 5),
('ספר 6', 6),
('ספר 7', 7),
('ספר 8', 8),
('ספר ללא מחבר', NULL),  -- ספר שאין לו סופר
('עוד ספר של אתגר קרת', 2);
go

-- פרוצדורה לקבלת כל הספרים של סופר מסוים
CREATE PROCEDURE GetBooksByAuthor
    @AuthorID INT
AS
BEGIN
    SELECT B.BookID, B.Title, A.AuthorName
    FROM Books B
    INNER JOIN Authors A ON B.AuthorID = A.AuthorID
    WHERE B.AuthorID = @AuthorID;
END
go

-- פרוצדורה לקבלת כל הסופרים
CREATE PROCEDURE GetAllAuthors
AS
BEGIN
    SELECT AuthorID, AuthorName
    FROM Authors;
END
go

-- פרוצדורה לקבלת כל הספרים 
CREATE PROCEDURE GetAllBooks
AS
BEGIN
    SELECT B.BookID, B.Title, B.AuthorID, A.AuthorName
    FROM Books B
    LEFT JOIN Authors A ON B.AuthorID = A.AuthorID;
END
go

-- פרוצדורה להוספת ספר
CREATE PROCEDURE AddBook
    @Title NVARCHAR(200),
    @AuthorID INT = NULL
AS
BEGIN
    INSERT INTO Books (Title, AuthorID)
    VALUES (@Title, @AuthorID);

    SELECT SCOPE_IDENTITY() AS NewBookID;
END
go

-- פרוצדורה להוספת סופר 
CREATE PROCEDURE AddAuthor
    @AuthorName NVARCHAR(100)
AS
BEGIN
    INSERT INTO Authors (AuthorName)
    VALUES (@AuthorName);

    SELECT SCOPE_IDENTITY() AS NewAuthorID;
END
go

-- פרוצדורה לעדכון פרטי ספר
CREATE PROCEDURE UpdateBook
    @BookID INT,
    @Title NVARCHAR(200),
    @AuthorID INT = NULL
AS
BEGIN
    UPDATE Books
    SET Title = @Title,
        AuthorID = @AuthorID
    WHERE BookID = @BookID;

    SELECT @@ROWCOUNT AS RowsAffected;
END
go

-- פרוצדורה לעדכון פרטי סופר
CREATE PROCEDURE UpdateAuthor
    @AuthorID INT,
    @AuthorName NVARCHAR(100)
AS
BEGIN
    UPDATE Authors
    SET AuthorName = @AuthorName
    WHERE AuthorID = @AuthorID;

    SELECT @@ROWCOUNT AS RowsAffected;
END
go

