CREATE TABLE Books (
    BookId INT PRIMARY KEY IDENTITY,
    Title NVARCHAR(200),
    Author NVARCHAR(100),
    Price DECIMAL(10,2),
    Stock INT
);

INSERT INTO Books (Title, Author, Price, Stock) VALUES
('C# Programming', 'John Smith', 25.00, 10),
('Learning C#', 'Mark J. Price', 30.00, 5),
('C# in a Nutshell', 'Joseph Albahari', 28.00, 7);
