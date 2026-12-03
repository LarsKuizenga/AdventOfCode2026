using System.Security.Cryptography;

namespace AdventOfCode2026;

internal abstract class CodeBase
{
    protected abstract int DayNumber { get; }
    protected abstract List<int> ExampleInputPartOneAnswer { get; }
    protected abstract List<int> ExampleInputPartTwoAnswer { get; }

    public abstract int SolvePartOne(string[] input);
    public abstract int SolvePartTwo(string[] input);

    public void Solve()
    {
        string dayNumber = DayNumber < 10 ? '0' + DayNumber.ToString() : DayNumber.ToString();

        string[] input = File.ReadAllLines($"../../../Day{dayNumber}/Input.txt");
        
        PartOne(dayNumber, input);
        PartTwo(dayNumber, input);
    }

    public void PartOne(string dayNumber, string[] input)
    {
        for (int index = 1; index < ExampleInputPartOneAnswer.Count + 1; index++)
        {
            string[] exampleInput = File.ReadAllLines($"../../../Day{dayNumber}/ExampleInput{index}.txt");

            int exampleOutput = SolvePartOne(exampleInput);

            if (ExampleInputPartOneAnswer[index - 1] != exampleOutput)
            {
                Console.WriteLine($"Part one example answer did not come out! Expected {ExampleInputPartOneAnswer[index - 1]}, but was {exampleOutput} in example {index}");

                return;
            }                
        }     

	    int answer = SolvePartOne(input);
        Console.WriteLine($"Part one answer: {answer}");
    }

    public void PartTwo(string dayNumber, string[] input)
    {
        for (int index = 1; index < ExampleInputPartTwoAnswer.Count + 1; index++)
        {
            string[] exampleInput = File.ReadAllLines($"../../../Day{dayNumber}/ExampleInput{index}.txt");

            int exampleOutput = SolvePartTwo(exampleInput);

            if (ExampleInputPartTwoAnswer[index - 1] != exampleOutput)
            {
                Console.WriteLine($"Part two example answer did not come out! Expected {ExampleInputPartTwoAnswer[index - 1]}, but was {exampleOutput} in example {index}");

                return;
            }
        }

        int answer = SolvePartTwo(input);
        Console.WriteLine($"Part two answer: {answer}");
    }
}
