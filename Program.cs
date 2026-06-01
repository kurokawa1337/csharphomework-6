using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] countries1 = { "Україна", "Польща", "США", "Канада", "Німеччина", "Україна" };
        string[] countries2 = { "США", "Франція", "Іспанія", "Польща", "Італія" };

        Console.WriteLine("Масив 1: " + string.Join(", ", countries1));
        Console.WriteLine("Масив 2: " + string.Join(", ", countries2));
        Console.WriteLine(new string('-', 40));

        var difference = countries1.Except(countries2).ToArray();
        Console.WriteLine("1. Різниця (Масив 1 без елементів Масиву 2):");
        Console.WriteLine(string.Join(", ", difference));
        Console.WriteLine();

        var intersection = countries1.Intersect(countries2).ToArray();
        Console.WriteLine("2. Перетин (спільні елементи):");
        Console.WriteLine(string.Join(", ", intersection));
        Console.WriteLine();

        var union = countries1.Union(countries2).ToArray();
        Console.WriteLine("3. Об'єднання (всі елементи без дублікатів):");
        Console.WriteLine(string.Join(", ", union));
        Console.WriteLine();

        var distinctFirst = countries1.Distinct().ToArray();
        Console.WriteLine("4. Масив 1 без повторень:");
        Console.WriteLine(string.Join(", ", distinctFirst));
    }
}