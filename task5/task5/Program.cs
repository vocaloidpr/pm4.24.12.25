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

    public Student(string name, int course, StudyForm form)
    {
        Name = name;
        Course = course;
        Form = form;
    }

    public string GetStudyFormText()
    {
        switch (Form)
        {
            case StudyForm.FullTime:
                return "Очное обучение";
            case StudyForm.PartTime:
                return "Заочное обучение";
            default:
                return "Неизвестно";
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine("Имя студента: " + Name);
        Console.WriteLine("Курс: " + Course);
        Console.WriteLine("Форма обучения: " + GetStudyFormText());
    }
}

class Program
{
    static void Main()
    {
        Student student = new Student("vadim", 3, StudyForm.PartTime);
        student.PrintInfo();
    }
}
