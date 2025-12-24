using System;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title) : this(title, "Неизвестен", 0)
    {
    }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Название: " + Title);
        Console.WriteLine("Автор: " + Author);
        Console.WriteLine("Год: " + Year);
    }
}

class Program
{
    static void Main()
    {
        Book b1 = new Book("1984");
        Book b2 = new Book("Унесенные ветром", "Маргарет Митчелл", 1936);

        b1.PrintInfo();
        Console.WriteLine();
        b2.PrintInfo();
    }
}
