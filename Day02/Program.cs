Console.WriteLine("Hello, World!");

Console.WriteLine("Hello, World! Welcome to Day 2 of Advent of Code 2026!");
Console.WriteLine();

string path = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory) + "/Input.txt";
string[] lines = File.ReadAllLines(path);