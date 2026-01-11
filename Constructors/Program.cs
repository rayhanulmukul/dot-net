// See https://aka.ms/new-console-template for more information
using System;

class ConstructorExample
{
    static void Main()
    {
        // The Problem: Without Constructors
        Student student1 = new Student();
        student1.Name = "Ami";
        student1.Id = "S001";
        student1.MathScore = 85;
        student1.ScienceScore = 88;
        student1.EnglishScore = 90;
        student1.DisplayInfo();
        
        // Solution 1: Default Constructor
        Student s2 = new Student();
        s2.DisplayInfo();

        // Solution 2: Parameterized Constructor
        Student student3 = new Student("Bani", "S002", 78, 82, 80);
        student3.DisplayInfo();

        // Solution 3: Partial Constructor
        Student student4 = new Student("Tumi", "S003");
        student4.DisplayInfo();

        // Solution 4: Copy Constructor
        Student student5 = new Student(student3);
        student5.DisplayInfo();

        
    }

}
class Student
{
    public string Name;
    public string Id;
    public int MathScore;
    public int ScienceScore;
    public int EnglishScore;

    // Default Constructor
    public Student()
    {
        Name = "Unknown";
        Id = "N/A";
        MathScore = 0;
        ScienceScore = 0;
        EnglishScore = 0;
    }
    // Parameterized Constructor
    public Student(string name, string id, int math, int science, int english)
    {
        Name = name;
        Id = id;
        MathScore = math;
        ScienceScore = science;
        EnglishScore = english;
    }
    // Partial Constructor
    public Student(string name, string id)
    {
        Name = name;
        Id = id;
        MathScore = 0;
        ScienceScore = 0;
        EnglishScore = 0;
    }
    // Copy Constructor
    public Student(Student other)
    {
        Name = other.Name;
        Id = other.Id;
        MathScore = other.MathScore;
        ScienceScore = other.ScienceScore;
        EnglishScore = other.EnglishScore;
    }
    public double averageScore()
    {
        return (MathScore + ScienceScore + EnglishScore) / 3.0;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Math Score: {MathScore}, Science Score: {ScienceScore}, English Score: {EnglishScore}");
        Console.WriteLine($"Average Score: {averageScore():F2}");
        Console.WriteLine("---------------------------");

    }
}
