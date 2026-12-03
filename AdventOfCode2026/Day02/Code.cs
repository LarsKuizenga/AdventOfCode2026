using System.Collections.Immutable;
using System.Drawing;

namespace AdventOfCode2026.Day2;

internal class Code : CodeBase
{
    protected override int DayNumber => 2;
    protected override List<int> ExampleInputPartOneAnswer => [16];
    protected override List<int> ExampleInputPartTwoAnswer => [33];

    private readonly ImmutableArray<char> ColorPositions = ['r', 'o', 'y', 'g', 'b', 'v'];

    public override int SolvePartOne(string[] input)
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

    public override int SolvePartTwo(string[] input)
    {
        return input.First().Length * 6 - 5;
    }
}
