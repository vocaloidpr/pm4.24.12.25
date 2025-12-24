using System;
using System.Collections.Generic;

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
}

class Group
{
    public string Name { get; set; }
    public List<Student> Students { get; set; }

    public Group(string name)
    {
        Name = name;
        Students = new List<Student>();
    }

    public void AddStudent(Student s)
    {
        Students.Add(s);
    }

    public (int count, double avgCourse) GetStatistics()
    {
        if (Students.Count == 0)
        {
            return (0, 0);
        }

        int sum = 0;

        foreach (Student s in Students)
        {
            sum += s.Course;
        }

        double average = (double)sum / Students.Count;

        return (Students.Count, average);
    }
}

class Program
{
    static void Main()
    {
        Group group = new Group("P-307");

        group.AddStudent(new Student("vadim", 3, StudyForm.PartTime));
        group.AddStudent(new Student("arthur", 1, StudyForm.FullTime));
        group.AddStudent(new Student("muhammad", 2, StudyForm.FullTime));

        var stats = group.GetStatistics();

        Console.WriteLine("Количество студентов: " + stats.count);
        Console.WriteLine("Средний курс: " + stats.avgCourse);
    }
}
