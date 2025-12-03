using AdventOfCode2025.DayOne;

if (!File.Exists($"{Directory.GetCurrentDirectory()}/DayOne/DayOneInput.txt"))
{
    Console.WriteLine("Input file not found.");
    return;
}
var lines = File.ReadAllLines($"{Directory.GetCurrentDirectory()}/DayOne/DayOneInput.txt");
List<Instruction> instructions = lines.Select(o => new Instruction(o)).ToList();

var dayOne = new DayOneService(50);
Console.WriteLine($"result for day 1 is : {dayOne.GetSafePassword(instructions)}");