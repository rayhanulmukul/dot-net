// See https://aka.ms/new-console-template for more information
using System.ComponentModel;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.CompilerServices;
using System.Web;
using Utilities;

Utility.Greet("Alice");

Utility addNonStatic = new Utility();
int sum = addNonStatic.Add(5, 7);
Console.WriteLine($"Sum: {sum}");


bool isEven = Utility.IsEven(10);
Console.WriteLine($"Is 10 even? {isEven}");
double square = Utility.Square(4.5);
Console.WriteLine($"Square of 4.5: {square}");
Utility.Divide(20, 3, out int result, out int remainder);
Console.WriteLine($"20 divided by 3 is {result} with a remainder of {remainder}");