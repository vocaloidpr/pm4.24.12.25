using System;

record Passport(string Number, string Country);

class Program
{
    static void Main()
    {
        Passport p1 = new Passport("PP472351", "Kazakhstan");
        Passport p2 = p1 with { Number = "BB904241" };

        Console.WriteLine(p1);
        Console.WriteLine(p2);

        Console.WriteLine(p1 == p2);
    }
}
