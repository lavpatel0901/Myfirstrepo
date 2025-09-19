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
}

class Program
{
    static void Main()
    {
        LibraryUser user = new LibraryUser("U001", "Atharva");
        Book book = new Book(101, "Clean Code");

        Console.WriteLine($"{user.Name} borrowed the book '{book.Title}'");
    }
}
