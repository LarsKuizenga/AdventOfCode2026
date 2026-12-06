using System.Security.Cryptography.X509Certificates;

namespace AdventOfCode2026.Day05;

internal class Code : CodeBase
{
    protected override int DayNumber => 5;
    protected override List<int> ExampleInputsPartOne => [1];
    protected override List<int> ExampleInputsPartTwo => [0];
    protected override List<int> ExampleAnswersPartOne => [4268];
    protected override List<int> ExampleAnswersPartTwo => [0];

    protected override int SolvePartOne(string[] input)
    {
        int count = 0;

        List<Button> buttons = ParseNumbers(input.First());

        List<List<Button>> combinations = FindCombinations(buttons);

        foreach (List<Button> combination in combinations)
        {
            count += SolveCombination(combination);
        }

        return count;
    }

    protected override int SolvePartTwo(string[] input)
    {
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

        List<Button> startingNumbers = buttons.Where(b => b.Instruction == Instruction.Append).ToList();

        foreach (Button startingButton in startingNumbers)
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
        int number = combination[0].Number!.Value;

        foreach (Button button in combination[1..])
        {
            number = button.Press(number);
        }

        return number;
    }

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
                    number *= number;
                    break;
                case Instruction.Divide:
                    {
                        if (number > 0)
                        {
                            number /= number;
                        }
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
                        string numberString = number.ToString();

                        int total = 0;

                        for (int index = 0; index < numberString.Length; index++)
                        {
                            string numberChar = numberString.Substring(numberString.Length - 1 - index, 1);

                            total += (int)Math.Pow(8, index) * int.Parse(numberChar) + total;
                        }

                        number = total;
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
