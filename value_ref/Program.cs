// See https://aka.ms/new-console-template for more information

class valueVsReference
{
    static void Main()
    {
        // Value Type
        int ami = 100;
        int bani = 200;
        
        bani = 50;
        Console.WriteLine("Value Types:");
        Console.WriteLine("ami: " + ami + ", bani: " + bani);

        // Reference Type
        Student amii = new Student();
        amii.Name = "Amii";
        amii.MathGrade = 90;

        Student banii = amii;
        banii.Name = "Banii";
        banii.MathGrade = 80;

        Console.WriteLine("\nReference Types:");
        Console.WriteLine("amii: " + amii.Name + ", Math Grade: " + amii.MathGrade);
        Console.WriteLine("banii: " + banii.Name + ", Math Grade: " + banii.MathGrade);
    }
}

class Student
{
    public string Name; 
    public int MathGrade;
}
