using System;

class Book
{
    string author, title, publisher;
    int year;

    public Book(string a, string t, string p, int y)
    {
        author = a;
        title = t;
        publisher = p;
        year = y;
    }

    public void Print()
    {
        Console.WriteLine($"{author} - {title}, {publisher}, {year}");
    }
}