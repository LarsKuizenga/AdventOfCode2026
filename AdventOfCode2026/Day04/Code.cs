using System.Drawing;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Day04;

internal class Code : CodeBase
{
    protected override int DayNumber => 4;
    protected override List<int> ExampleInputsPartOne => [1];
    protected override List<int> ExampleInputsPartTwo => [0];
    protected override List<int> ExampleAnswersPartOne => [16];
    protected override List<int> ExampleAnswersPartTwo => [0];

    private const string Colors = "roygbv";

    protected override int SolvePartOne(string[] input)
    {
        int count = 0;

        foreach (string line in input)
        {
            var charGroups = line.GroupBy(c => c);

            if (charGroups.Count() == 1 || (charGroups.Count() == 2 && charGroups.Any(g => g.Key == '?')))
            {
                count++;

                continue;
            }

            string trimmedLine = line.Trim('?');

            if (trimmedLine.GroupBy(c => c).Count() == trimmedLine.Length)
            {
                count += trimmedLine.Length;

                continue;
            }

            count += GetCount(trimmedLine);
        }

        return count;
    }

    private static int GetCount(string trimmedLine)
    {
        for (int sequenceLength = 2; sequenceLength < trimmedLine.Length; sequenceLength++)
        {
            string sequence = trimmedLine[..sequenceLength];

            List<string> chunks = SplitStringByChunkCount(trimmedLine, sequenceLength);

            if (chunks.All(sequence.StartsWith))
            {
                return sequence.Length;
            }

            if (!trimmedLine.Contains('?'))
            {
                continue;
            }
                        
            if (MatchingWithWildcards(sequence, chunks))
            {
                return sequence.Length;
            }
        }

        return trimmedLine.Length;
    }

    private static bool MatchingWithWildcards(string sequence, List<string> chunks)
    {
        for (int index = 0; index < sequence.Length; index++)
        {
            var characters = chunks.GroupBy(c => c.ElementAtOrDefault(index)).ToList();
            characters.RemoveAll(c => c.Key == '\0');

            if (characters.Count() == 1 || (characters.Count() == 2 && characters.Any(g => g.Key == '?')))
            {
                continue;
            }

            return false;
        }

        return true;
    }

    private static List<string> SplitStringByChunkCount(string trimmedLine, int sequenceLength)
    {
        List<string> sequences = [];

        for (int sequenceIndex = 0; sequenceIndex < trimmedLine.Length; sequenceIndex += sequenceLength)
        {
            if (sequenceIndex + sequenceLength > trimmedLine.Length)
            {
                sequences.Add(trimmedLine[sequenceIndex..]);

                break;
            }

            sequences.Add(trimmedLine[sequenceIndex..(sequenceIndex + sequenceLength)]);
        }

        return sequences;
    }

    protected override int SolvePartTwo(string[] input)
    {
        return 0;
    }
}
