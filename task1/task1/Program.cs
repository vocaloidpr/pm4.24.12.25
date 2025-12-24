using System;

class Student
{
    public string Name;
    public int Course;
}

class Program
{
    static void Main()
    {
        Student student = new Student();

        student.Name = "vadim";
        student.Course = 3;

        Console.WriteLine("Имя студента: " + student.Name);
        Console.WriteLine("Курс: " + student.Course);
    }
}
