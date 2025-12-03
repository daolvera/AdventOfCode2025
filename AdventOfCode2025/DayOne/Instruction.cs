using System.ComponentModel.DataAnnotations;

namespace AdventOfCode2025.DayOne;

public class Instruction
{
    public bool IsRight { get; set; }
    [Range(0, 99)]
    public int Interval { get; set; }

    public Instruction(string line)
    {
        var firstChar = line[0];
        IsRight = firstChar == 'R';
        if (int.TryParse(line[1..], out int interval))
        {
            Interval = interval;
        }
        else
        {
            throw new ArgumentException("Invalid instruction format");
        }
    }
}