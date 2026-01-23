namespace class_object
{
    internal class Program
    {
        static void Main(string[] args)
        {
        // Create two objects of the Car class
            Car audi = new Car("A7", "Audi");
            Car bmw = new Car("B5", "BMW");

            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
