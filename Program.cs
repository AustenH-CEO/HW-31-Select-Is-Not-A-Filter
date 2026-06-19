// This program will demonstrate the select method for LINQ
// Austen Hernandez
// 6/19/26
using System.Linq;
public class Program
{
    public static void Main()
    {
        List<string> names = new() { "mage", "warrior", "rogue" };
        var upperNames = names.Select(n => n.ToUpper());
        foreach (var name in upperNames)
        {
            Console.WriteLine(name);
        }
        var nameLength = names.Select(n => n.Count());
        foreach (var name in nameLength)
        {
            Console.WriteLine(name);
        }
    }
}
// Select doesn't remove items from a list because it's meant to transform the data not filter it.