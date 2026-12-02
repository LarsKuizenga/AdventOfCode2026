namespace AdventOfCode2026;

internal abstract class CodeBase
{
    protected abstract int DayNumber { get; }
    protected abstract int ExampleInputPartOneAnswer { get; }
    protected abstract int ExampleInputParTwoAnswer { get; }

    public abstract int SolvePartOne(string[] input);
    public abstract int SolvePartTwo(string[] input);

    public void Solve()
    {
        string dayNumber = DayNumber < 10 ? '0' + DayNumber.ToString() : DayNumber.ToString();

        string[] input = File.ReadAllLines($"../../../Day{dayNumber}/Input.txt");
        string[] exampleInput = File.ReadAllLines($"../../../Day{dayNumber}/ExampleInput.txt");

        PartOne(exampleInput, input);
        PartTwo(exampleInput, input);
    }

    public void PartOne(string[] exampleInput, string[] input)
    {
        int exampleOutput = SolvePartOne(exampleInput);

        if (ExampleInputPartOneAnswer != exampleOutput)
        {
            Console.WriteLine($"Part one example answer did not come out! Expected {ExampleInputPartOneAnswer}, but was {exampleOutput}");
        }
        else
        {
	        int answer = SolvePartOne(input);
            Console.WriteLine($"Part one answer: {answer}");
        }
    }

    public void PartTwo(string[] exampleInput, string[] input)
    {
        if (ExampleInputParTwoAnswer == 0)
        {
            Console.WriteLine($"Part two is not yet implemented");
            
            return;
        }

        int exampleOutput = SolvePartTwo(exampleInput);

        if (ExampleInputParTwoAnswer != exampleOutput)
        {
            Console.WriteLine($"Part two example answer did not come out! Expected {ExampleInputParTwoAnswer}, but was {exampleOutput}");
        }
        else
        {
            int answer = SolvePartTwo(input);
            Console.WriteLine($"Part two answer: {answer}");
        }
    }
}
