namespace AdventOfCode2026;

internal abstract class CodeBase
{
    protected abstract int DayNumber { get; }
    protected abstract List<int> ExampleInputsPartOne { get; }
    protected abstract List<int> ExampleInputsPartTwo { get; }
    protected abstract List<int> ExampleAnswersPartOne { get; }
    protected abstract List<int> ExampleAnswersPartTwo { get; }

    protected abstract int SolvePartOne(string[] input);
    protected abstract int SolvePartTwo(string[] input);

    public void Solve()
    {
        string dayNumber = DayNumber < 10 ? '0' + DayNumber.ToString() : DayNumber.ToString();

        string[] input = File.ReadAllLines($"../../../Day{dayNumber}/Input.txt");
        
        PartOne(dayNumber, input);
        PartTwo(dayNumber, input);
    }

    private void PartOne(string dayNumber, string[] input)
    {
        for (int index = 1; index < ExampleAnswersPartOne.Count + 1; index++)
        {
            string[] exampleInput;

            try
            {
                exampleInput = File.ReadAllLines($"../../../Day{dayNumber}/ExampleInput{ExampleInputsPartOne[index - 1]}.txt");
            }
            catch (Exception)
            {
                Console.WriteLine($"Part one example input file not found for example {index}");
                return;
            }
            
            int exampleOutput = SolvePartOne(exampleInput);

            if (ExampleAnswersPartOne[index - 1] == exampleOutput) continue;

            Console.WriteLine($"Part one example answer did not come out! Expected {ExampleAnswersPartOne[index - 1]}, but was {exampleOutput} in example {index}");

            return;
        }     

	    int answer = SolvePartOne(input);
        Console.WriteLine($"Part one answer: {answer}");
    }

    private void PartTwo(string dayNumber, string[] input)
    {
        for (int index = 1; index < ExampleAnswersPartTwo.Count + 1; index++)
        {
            string[] exampleInput;

            try
            {
                exampleInput = File.ReadAllLines($"../../../Day{dayNumber}/ExampleInput{ExampleInputsPartTwo[index - 1]}.txt");
            }
            catch (Exception)
            {
                Console.WriteLine($"Part two example input file not found for example {index}");
                return;
            }

            int exampleOutput = SolvePartTwo(exampleInput);

            if (ExampleAnswersPartTwo[index - 1] == exampleOutput) continue;

            Console.WriteLine($"Part two example answer did not come out! Expected {ExampleAnswersPartTwo[index - 1]}, but was {exampleOutput} in example {index}");

            return;
        }

        int answer = SolvePartTwo(input);
        Console.WriteLine($"Part two answer: {answer}");
    }
}
