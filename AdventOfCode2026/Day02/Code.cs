using System.Collections.Immutable;

namespace AdventOfCode2026.Day02;

internal class Code : CodeBase
{
    protected override int DayNumber => 2;
    protected override List<int> ExampleInputsPartOne => [1];
    protected override List<int> ExampleInputsPartTwo => [1];
    protected override List<int> ExampleAnswersPartOne => [16];
    protected override List<int> ExampleAnswersPartTwo => [31];

    private readonly ImmutableArray<char> ColorPositions = ['r', 'o', 'y', 'g', 'b', 'v'];

    protected override int SolvePartOne(string[] input)
    {
        int total = 0;
        char currPos = 'r';

        foreach (char instruction in input.First())
        {
            int currIndex = ColorPositions.IndexOf(currPos);
            int nextIndex = ColorPositions.IndexOf(instruction);

            int steps = nextIndex - currIndex;

            if (steps > 0)
            {
                total += steps;
            }
            else
            {
                total += steps + 6;
            }

            currPos = instruction;
        }

        return total;
    }

    protected override int SolvePartTwo(string[] input)
    {
        return input.First().Length * 6 - 5;
    }
}
