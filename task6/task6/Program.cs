using System;

enum StudyForm
{
    FullTime,
    PartTime
}

class Student
{
    public string Name { get; set; }
    public int Course { get; set; }
    public StudyForm Form { get; set; }

    public static int TotalStudents;

    public Student(string name, int course, StudyForm form)
    {
        Name = name;
        Course = course;
        Form = form;
        TotalStudents++;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Имя студента: " + Name);
        Console.WriteLine("Курс: " + Course);
        Console.WriteLine("Форма обучения: " + Form);
    }
}

class Program
{
    static void Main()
    {
        Student s1 = new Student("vadim", 2, StudyForm.PartTime);
        Student s2 = new Student("khalil", 1, StudyForm.FullTime);
        Student s3 = new Student("kanagat", 3, StudyForm.FullTime);

        Console.WriteLine("Общее количество студентов: " + Student.TotalStudents);
    }
}
