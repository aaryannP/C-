using System;
using System.Collections.Generic;

class Book
{
    public int BookID;
    public string Title, Author;
    public int Copies;

    public Book(int id, string t, string a, int c)
    {
        BookID = id;
        Title = t;
        Author = a;
        Copies = c;
    }

    public virtual void BorrowBook()
    {
        if (Copies > 0)
        {
            Copies--;
            Console.WriteLine("Book Borrowed Successfully.");
        }
        else Console.WriteLine("No copies left!");
    }

    public virtual void ReturnBook()
    {
        Copies++;
        Console.WriteLine("Book Returned Successfully.");
    }

    public virtual void DisplayBook()
    {
        Console.WriteLine($"{BookID} - {Title} - {Author} - Copies: {Copies}");
    }
}

class EBook : Book
{
    public int FileSize;

    public EBook(int id, string t, string a, int c, int size) : base(id, t, a, c)
    {
        FileSize = size;
    }

    public override void DisplayBook()
    {
        base.DisplayBook();
        Console.WriteLine($"File Size: {FileSize} MB");
    }
}

class Program7
{
    static void Main()
    {
        List<Book> books = new List<Book>()
        {
            new Book(1,"C# Basics","John",3),
            new EBook(2,"Python Guide","Alex",10,15)
        };

        while (true)
        {
            Console.WriteLine("\n1.Display 2.Borrow 3.Return 4.Exit");
            int ch = int.Parse(Console.ReadLine());

            if (ch == 4) break;

            Console.Write("Enter Book ID: ");
            int id = int.Parse(Console.ReadLine());

            Book b = books.Find(x => x.BookID == id);
            if (b == null)
            {
                Console.WriteLine("Book Not Found!");
                continue;
            }

            switch (ch)
            {
                case 1: b.DisplayBook(); break;
                case 2: b.BorrowBook(); break;
                case 3: b.ReturnBook(); break;
            }
        }
    }
}
