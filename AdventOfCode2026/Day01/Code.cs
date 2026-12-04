namespace AdventOfCode2026.Day01;

internal class Code : CodeBase
{
    protected override int DayNumber => 1;
    protected override List<int> ExampleInputsPartOne => [1];
    protected override List<int> ExampleInputsPartTwo => [1];
    protected override List<int> ExampleAnswersPartOne => [186276];
    protected override List<int> ExampleAnswersPartTwo => [193050];

    protected override int SolvePartOne(string[] input)
    {
        Dictionary<int,int> IdCounts = [];

        foreach (string line in input)
        {
            if (!IdCounts.TryAdd(int.Parse(line), 1))
            {
                IdCounts[int.Parse(line)]++;
            }
        }

        IdCounts = IdCounts.OrderByDescending(k => k.Value).ToDictionary();

        int answer = 1;

        for (int index = 0; index < 3; index++)
        {
            answer *= IdCounts.ElementAt(index).Key;
        }

        return answer;
    }

    protected override int SolvePartTwo(string[] input)
    {
        Dictionary<int, int> IdCounts = [];

        foreach (string line in input)
        {
            int id = int.Parse(line);

            if (!IdCounts.TryAdd(id, 1))
            {
                IdCounts[id]++;
            }
        }

        IdCounts = IdCounts.OrderBy(k => k.Value).ToDictionary();

        int answer = 1;

        for (int index = 0; index < 3; index++)
        {
            answer *= IdCounts.ElementAt(index).Key;
        }

        return answer;
    }
}
