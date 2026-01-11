class Student
{
    public string Name;
    public string StudentID;
    public int MathGrade;
    public int EnglishGrade;
    public int ScienceGrade;

    public void DisplayStudentInfo()
    {
        Console.WriteLine($"Student Name: {Name}");
        Console.WriteLine($"Student ID: {StudentID}");
        Console.WriteLine($"Math Grade: {MathGrade}");
        Console.WriteLine($"English Grade: {EnglishGrade}");
        Console.WriteLine($"Science Grade: {ScienceGrade}");
        Console.WriteLine($"Average Grade: {CalculateAverage()}");
        Console.WriteLine("---------------------------");
    }
    public double CalculateAverage()
    {
        return (MathGrade + EnglishGrade + ScienceGrade) / 3.0;
    }
    public void ImproveGrade(string subject, int increment)
    {
        switch (subject)
        {
            case "Math":
                MathGrade = Math.Min(100, MathGrade + increment);
                break;
            case "English":
                EnglishGrade = Math.Min(100, EnglishGrade + increment);
                break;
            case "Science":
                ScienceGrade = Math.Min(100, ScienceGrade + increment);
                break;
            default:
                Console.WriteLine("Invalid subject");
                break;
        }
    }
}