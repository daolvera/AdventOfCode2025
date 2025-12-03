namespace AdventOfCode2025.DayOne;

public class DayOneService(int StartingPosition)
{
    public int GetSafePassword(List<Instruction> instructions)
    {
        int position = StartingPosition;
        int numTimesHitZero = 0;
        foreach (var instruction in instructions)
        {
            position += instruction.IsRight ? instruction.Interval : -instruction.Interval;
            position = (position + 100) % 100; // Wrap around 0-99
            if (position == 0)
            {
                numTimesHitZero++;
            }
        }
        return numTimesHitZero;
    }
}
