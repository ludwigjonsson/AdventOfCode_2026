using System.Runtime.CompilerServices;

Console.WriteLine("Hello, World! Welcome to Day 1 of Advent of Code 2026!");
Console.WriteLine();

string path = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory) + "/Input.txt";
string[] lines = File.ReadAllLines(path);

Console.WriteLine("The 3 most common ID's multiplied together is: " + part1(lines));
Console.WriteLine();
Console.WriteLine("The 3 least common ID's multiplied together is: " + part2(lines));

static int part1(string[] input)
{
    List<int> numbers = new List<int>();
    foreach (string line in input)
    {
        numbers.Add(int.Parse(line));
    }

    var topThree = numbers.GroupBy(x => x)
        .OrderByDescending(x => x.Count())
        .Take(3)
        .Select(x => x.Key);

    var result = topThree.ElementAt(0) * topThree.ElementAt(1) * topThree.ElementAt(2);

    return result;
}

static int part2(string[] input)
{
    List<int> numbers = new List<int>();
    foreach (string line in input)
    {
        numbers.Add(int.Parse(line));
    }

    var topThree = numbers.GroupBy(x => x)
        .OrderBy(x => x.Count())
        .Take(3)
        .Select(x => x.Key);

    var result = topThree.ElementAt(0) * topThree.ElementAt(1) * topThree.ElementAt(2);

    return result;
}