// See https://aka.ms/new-console-template for more information
using System.Diagnostics.CodeAnalysis;

Console.WriteLine("Hello, World!");
//Console.WriteLine("The current time is " + DateTime.Now);
Console.WriteLine($"The current time is {DateTime.Now}");
DateTime now = DateTime.Now;
DateTime nextChristmas = new DateTime(now.Year, 12, 25);
if (now > nextChristmas)
{
    nextChristmas = nextChristmas.AddYears(1);
}
Console.WriteLine($"There are {(nextChristmas - now).Days} days until Christmas.");