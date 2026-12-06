using System.Diagnostics;
using System.Text;

namespace AdventOfCode2026.Day05;

internal class Code : CodeBase
{
    protected override int DayNumber => 5;
    protected override List<int> ExampleInputsPartOne => [1];
    protected override List<int> ExampleInputsPartTwo => [1];
    protected override List<int> ExampleAnswersPartOne => [4268];
    protected override List<int> ExampleAnswersPartTwo => [35332647];

    private int Total = 0;

    protected override int SolvePartOne(string[] input)
    {
        List<Button> buttons = ParseNumbers(input.First());

        List<List<Button>> combinations = FindCombinations(buttons);

        List<int> solutions = [];

        foreach (List<Button> combination in combinations)
        {
            solutions.Add(SolveCombination(combination));
        }

        solutions = solutions.Distinct().ToList();

        return solutions.Sum();
    }

    protected override int SolvePartTwo(string[] input)
    {
        int total = 0;

        List<Button> buttons = ParseNumbers(input.First());

        for (int target = 1; target < 10000; target++)
        {
            total += PressRecursively(buttons, 0, target);
        }

        Console.WriteLine(Total.ToString("#,###"));

        return total;
    }

    private int PressRecursively(List<Button> buttons, int number, int target)
    {
        foreach (Button button in buttons)
        {
            number = button.Press(number);

            Total++;

            if (number == target)
            {
                return target;
            }

            if (number > 9999)
            {
                return 0;
            }

            if (target == PressRecursively(buttons, number, target))
            {
                return target;
            }
        }

        return 0;
    }

    private List<Button> ParseNumbers(string line)
    {
        List<Button> buttons = [];

        foreach (string instruction in line.Split(" "))
        {
            string trimmedInstruction = instruction.Trim(['[', ']']);

            if (trimmedInstruction == "oct")
            {
                buttons.Add(new Button { Instruction = Instruction.ToOctal });
            }
            else if (trimmedInstruction == "bksp")
            {
                buttons.Add(new Button { Instruction = Instruction.Backspace });
            }
            else if (trimmedInstruction.Contains('-'))
            {
                buttons.Add(
                    new Button
                    {
                        Instruction = Instruction.Replace,
                        Number = int.Parse(trimmedInstruction[0].ToString()),
                        ToNumber = int.Parse(trimmedInstruction[3].ToString())
                    });
            }
            else if (trimmedInstruction.Contains('/'))
            {
                buttons.Add(
                    new Button
                    {
                        Instruction = Instruction.Divide,
                        Number = int.Parse(trimmedInstruction[1].ToString())
                    });
            }
            else if (trimmedInstruction.Contains('*'))
            {
                buttons.Add(
                    new Button
                    {
                        Instruction = Instruction.Multiply,
                        Number = int.Parse(trimmedInstruction[1].ToString())
                    });
            }
            else
            {
                buttons.Add(
                    new Button
                    {
                        Instruction = Instruction.Append,
                        Number = int.Parse(trimmedInstruction[0].ToString())
                    });
            }
        }

        return buttons;
    }

    private List<List<Button>> FindCombinations(List<Button> buttons)
    {
        List<List<Button>> combinations = [];

        foreach (Button startingButton in buttons)
        {
            combinations.Add([startingButton]);

            foreach (Button secondButton in buttons)
            {
                combinations.Add([startingButton, secondButton]);

                foreach (Button thirdButton in buttons)
                {
                    combinations.Add([startingButton, secondButton, thirdButton]);
                }
            }
        }

        return combinations;
    }

    private int SolveCombination(List<Button> combination)
    {
        int number = 0;

        foreach (Button button in combination)
        {
            number = button.Press(number);
        }

        return number;
    }

    [DebuggerDisplay("{Instruction} {Number} {ToNumber}")]
    private class Button
    {
        public Instruction Instruction { get; set; }
        public int? Number { get; set; }
        public int? ToNumber { get; set; }

        public int Press(int number)
        {
            switch (Instruction)
            {
                case Instruction.Append:
                    number = int.Parse(number.ToString() + Number!.Value.ToString());
                    break;
                case Instruction.Multiply:
                    number *= Number!.Value;
                    break;
                case Instruction.Divide:
                    number /= Number!.Value;

                    if (number == 9)
                    {
                    }

                    break;
                case Instruction.Replace:
                    {
                        string numberString = number.ToString();

                        char fromNumber = char.Parse(Number!.ToString()!);
                        char toNumber = char.Parse(ToNumber!.ToString()!);

                        numberString = numberString.Replace(fromNumber, toNumber);

                        number = int.Parse(numberString);
                    }

                    break;
                case Instruction.ToOctal:
                    {
                        int quotient = number;
                        int remainder;

                        StringBuilder sb = new StringBuilder();

                        do
                        {
                            remainder = quotient % 8;
                            quotient /= 8;

                            sb.Insert(0, char.Parse(remainder!.ToString()!));
                        }
                        while (quotient != 0);

                        number = int.Parse(sb.ToString());
                    }

                    break;
                case Instruction.Backspace:
                    {
                        string numberString = number.ToString();

                        if (numberString.Length != 1)
                        {
                            numberString = numberString.Remove(numberString.Length - 1, 1);
                        }
                        else
                        {
                            numberString = "0";
                        }

                        number = int.Parse(numberString);
                    }
                    
                    break;
            }

            return number;
        }
    }

    private enum Instruction
    {
        Append,
        Multiply,
        Divide,
        Replace,
        ToOctal,
        Backspace
    }
}
