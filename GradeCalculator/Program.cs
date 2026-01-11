class proceduralApproach
{
    static void Main()
    {
        // compettive programming style - procedural approach
        // can deal with thousand to million students
        string[] studentNames = { "Alice", "Bob", "Charlie", "Diana" };
        string[] ids = { "S001", "S002", "S003", "S004" };
        int[] mathGrades = { 85, 92, 78, 90 };
        int[] englishGrades = { 88, 79, 95, 91 };
        int[] scienceGrades = { 90, 85, 80, 87 };

        DisplayAllStudents(studentNames, ids, mathGrades, englishGrades, scienceGrades);

        mathGrades[2] = ImproveGrade(mathGrades[2], 10);

        // Display updated grades for Charlie
    }
    static void DisplayAllStudents(string[] names, string[] ids, int[] math, int[] english, int[] science)
    {
        Console.WriteLine("Student Grades:");
        for (int i = 0; i < names.Length; i++)
        {
            DisplayAllStudents(i, names, ids, math, english, science);
        }
    }
    static void DisplayAllStudents(int index, string[] names, string[] ids, int[] math, int[] english, int[] science)
    {
        double avg = CalculateAverage(math[index], english[index], science[index]);
        string status = GetStatus(avg);

        Console.WriteLine($"Student ID: {ids[index]}");
        Console.WriteLine($"Name: {names[index]}");
        Console.WriteLine($"Math: {math[index]}, English: {english[index]}, Science: {science[index]}");
        Console.WriteLine($"Average: {avg:F2}, Status: {status}");
        Console.WriteLine();
    }
    static double CalculateAverage(int math, int english, int science)
    {
        return (math + english + science) / 3.0;
    }
    static string GetStatus(double average)
    {
        return average >= 60 ? "Pass" : "Fail";
    }
    static int ImproveGrade(int currentGrade, int increment)
    {
        int newGrade = currentGrade + increment;
        return newGrade > 100 ? 100 : newGrade;
    }
}