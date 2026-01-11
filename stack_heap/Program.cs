using System;
using System.Diagnostics;

class StackVsHeap
{
    static void Main()
    {
        // Simple memory allocation
        int studentCount = 3;
        string courseName = "Mathematics";
        string courseName1 = "Science";
        courseName1 = "History";

        Student ami = new Student();
        ami.Name = "Ami";
        ami.MathGrade = 95;

        Console.WriteLine("\nCourse Name: " + courseName);
        Console.WriteLine("Student Name: " + ami.Name + ", Math Grade: " + ami.MathGrade);

        Console.WriteLine("Memory Layout:");
        Console.WriteLine("Stack: studentCount, courseName, courseName1");
        Console.WriteLine("Heap: Student object");


        // Method call and stack frame
        ProcessStudent(ami, studentCount);

        Console.WriteLine($"\nami.MathGrade = {ami.MathGrade}");
        Console.WriteLine($"studentCount = {studentCount}");

        // Multiple References to the Same Object
        Student bani = new Student();
        bani.Name = "Bani";
        bani.MathGrade = 85;

        Student tumi = bani; // both reference the same object

        Console.WriteLine("\nMemory after Student tumi = bani:");
        Console.WriteLine("Stack: studentCount, courseName, courseName1, tumi");
        Console.WriteLine("Heap: Student object referenced by bani and tumi");

        tumi.MathGrade = 90; // modifying through tumi
        Console.WriteLine($"bani.MathGrade = {bani.MathGrade}"); // reflects change
    }
    static void ProcessStudent(Student student, int count)
    {
        // New stack frame for this method
        Console.WriteLine("\nInside ProcessStudent method:");
        Console.WriteLine($"Student Name: {student.Name}, Math Grade: {student.MathGrade}");
        Console.WriteLine($"Student Count: {count}");

        // Modifying the parameters
        student.MathGrade += 5; // modifies the object on heap
        count += 1; // modifies local copy only

        Console.WriteLine("\nAfter modification inside ProcessStudent:");
        Console.WriteLine($"Student Name: {student.Name}, Math Grade: {student.MathGrade}");
        Console.WriteLine($"Student Count: {count}");
    }

}

class Student
{
    public string Name;
    public int MathGrade;
}