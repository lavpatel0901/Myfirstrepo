using System;

class LibraryUser
{
    public string UserId;
    public string Name;

    public LibraryUser(string userId, string name)
    {
        UserId = userId;
        Name = name;
    }

    public void PrintUserInfo()
    {
        Console.WriteLine($"User ID: {UserId}, Name: {Name}");
    }
}

class Book
{
    public int BookId;
    public string Title;

    public Book(int bookId, string title)
    {
        BookId = bookId;
        Title = title;
    }

    public void PrintBookInfo()
    {
        Console.WriteLine($"Book ID: {BookId}, Title: {Title}");
    }
}

class BorrowRecord
{
    public string UserId;
    public int BookId;
    public DateTime BorrowDate;

    public BorrowRecord(string userId, int bookId)
    {
        UserId = userId;
        BookId = bookId;
        BorrowDate = DateTime.Now;
    }

    public void GenerateReceipt()
    {
        Console.WriteLine($"Receipt:");
        Console.WriteLine($"User ID: {UserId}");
        Console.WriteLine($"Book ID: {BookId}");
        Console.WriteLine($"Borrowed On: {BorrowDate}");
    }
}

class Program
{
    static void Main()
    {
        LibraryUser user = new LibraryUser("U001", "Lav");
        Book book = new Book(101, "Clean Code");

        user.PrintUserInfo();
        book.PrintBookInfo();

        BorrowRecord record = new BorrowRecord(user.UserId, book.BookId);
        record.GenerateReceipt();

        Console.WriteLine("This is a feature branch update by Lav Patel.");
    }
}

