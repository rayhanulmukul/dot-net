// See https://aka.ms/new-console-template for more information
class GradeCalculator
{
    static void Main()
    {
        // Create student objects 
        Student student1 = new Student();
        student1.Name = "Ami";
        student1.StudentID = "S001";
        student1.MathGrade = 85;
        student1.EnglishGrade = 90;
        student1.ScienceGrade = 78;

        Student student2 = new Student();
        student2.Name = "Bani";
        student2.StudentID = "S002";
        student2.MathGrade = 92;
        student2.EnglishGrade = 88;
        student2.ScienceGrade = 95;

        Student student3 = new Student();
        student3.Name = "Tumi";
        student3.StudentID = "S003";
        student3.MathGrade = 76;
        student3.EnglishGrade = 85;
        student3.ScienceGrade = 80;

        student1.DisplayStudentInfo();
        student2.DisplayStudentInfo();
        student3.DisplayStudentInfo();

        student3.ImproveGrade("Math", 10);
        student3.DisplayStudentInfo();
    }
}