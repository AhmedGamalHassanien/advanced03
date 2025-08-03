// Assignment 03 - Advanced C#
using System;
using System.Collections.Generic;

#region Book Class Definition
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public DateTime PublicationDate { get; set; }

    public Book(string title, string author, string isbn, DateTime pubDate)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        PublicationDate = pubDate;
    }

    public string GetISBN() => ISBN;
    public DateTime GetPublicationDate() => PublicationDate;
    public string GetTitle() => Title;
}
#endregion

#region User Defined Delegate
public delegate string BookFunction(Book book);
#endregion

class Program
{
    static void Main()
    {
        #region Book List Initialization
        List<Book> books = new List<Book>
        {
            new Book("C# Basics", "John Doe", "123-456", new DateTime(2021, 5, 1)),
            new Book("Advanced C#", "Jane Smith", "789-012", new DateTime(2022, 3, 15))
        };
        #endregion

        #region ProcessBooks - User Defined Delegate
        ProcessBooksWithDelegate(books, new BookFunction(b => b.GetTitle()));
        #endregion

        #region ProcessBooks - Built-in Func<>
        ProcessBooksWithFunc(books, b => b.GetTitle());
        #endregion

        #region ProcessBooks - Anonymous Method
        ProcessBooksWithFunc(books, delegate (Book b) { return b.GetISBN(); });
        #endregion

        #region ProcessBooks - Lambda Expression
        ProcessBooksWithFunc(books, b => b.GetPublicationDate().ToShortDateString());
        #endregion
    }

    #region ProcessBooks with User Defined Delegate
    static void ProcessBooksWithDelegate(List<Book> books, BookFunction function)
    {
        foreach (var book in books)
            Console.WriteLine(function(book));
    }
    #endregion

    #region ProcessBooks with Func<>
    static void ProcessBooksWithFunc(List<Book> books, Func<Book, string> function)
    {
        foreach (var book in books)
            Console.WriteLine(function(book));
    }
    #endregion
}
