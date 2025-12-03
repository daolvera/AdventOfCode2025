using AdventOfCode2025.DayOne;

namespace AdventOfCodeTests.DayOne;

public class DayOneTests
{
    [Fact]
    public void ExampleShouldReturnThree()
    {
        List<string> instructionsInString = [
            "L68",
            "L30",
            "R48",
            "L5",
            "R60",
            "L55",
            "L1",
            "L99",
            "R14",
            "L82",
        ];
        var instructions = instructionsInString
            .Select(o => new Instruction(o)).ToList();
        var dayOne = new DayOneService(50);
        var result = dayOne.GetSafePassword(instructions);
        Assert.Equal(3, result);
    }
}
