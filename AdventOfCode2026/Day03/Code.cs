namespace AdventOfCode2026.Day03;

internal class Code : CodeBase
{
    protected override int DayNumber => 3;
    protected override List<int> ExampleInputsPartOne => [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
    protected override List<int> ExampleInputsPartTwo => [11, 12, 13, 14, 15, 16, 17, 18];
    protected override List<int> ExampleAnswersPartOne => [1, 1, 1, 1, 2, 2, 2, 2, 5, 30];
    protected override List<int> ExampleAnswersPartTwo => [1, 1, 1, 1, 6, 6, 5, 196];

    protected override int SolvePartOne(string[] input)
    {
        Grid grid = new Grid();

        grid.MapTrees(input);

        return grid.CountSquares();
    }

    protected override int SolvePartTwo(string[] input)
    {
        return 0;
    }

    private class Grid
    {
        public List<Coords> TreeCoords = [];

        public void MapTrees(string[] inputLines)
        {
            for (int rowIndex = 0; rowIndex < inputLines.Length; rowIndex++)
            {
                for (int columnIndex = 0; columnIndex < inputLines[rowIndex].Length; columnIndex++)
                {
                    if (inputLines[rowIndex][columnIndex] == '#')
                    {
                        TreeCoords.Add(new Coords(columnIndex, rowIndex));
                    }
                }
            }
        }

        public int CountSquares()
        {
            int count = 0;

            foreach(Coords treeCoords in TreeCoords)
            {
                List<Coords> sameRowTrees = TreeCoords.Where(tc => tc.Y == treeCoords.Y && tc.X > treeCoords.X).ToList();
                List<Coords> sameColumnTrees = TreeCoords.Where(tc => tc.X == treeCoords.X && tc.Y > treeCoords.Y).ToList();

                foreach (Coords sameRowTree in sameRowTrees)
                {
                    int distance = sameRowTree.X - treeCoords.X;

                    Coords? bottomLeftCorner = sameColumnTrees.FirstOrDefault(sct => sct.Y > sameRowTree.Y && sct.Y - treeCoords.Y == distance);

                    if (bottomLeftCorner is not null && TreeCoords.Any(tc => tc.Y == bottomLeftCorner?.Y && tc.X == sameRowTree.X))
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }

    private class Ground
    {
        public bool HasTree { get; set; }
    }

    private class Coords
    {
        public int X { get; }
        public int Y { get; }

        public Coords(int x, int y)
        {
            X = x;
            Y = y;
        }       
    }
}
