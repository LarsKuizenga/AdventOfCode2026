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
        Grid grid = new Grid();

        grid.MapTrees(input);

        return grid.CountRotatedSquares();
    }

    private class Grid
    {
        public List<Position> TreePositions = [];

        public void MapTrees(string[] inputLines)
        {
            for (int rowIndex = 0; rowIndex < inputLines.Length; rowIndex++)
            {
                for (int columnIndex = 0; columnIndex < inputLines[rowIndex].Length; columnIndex++)
                {
                    if (inputLines[rowIndex][columnIndex] == '#')
                    {
                        TreePositions.Add(new Position(columnIndex, rowIndex));
                    }
                }
            }
        }

        public int CountSquares()
        {
            int count = 0;

            foreach(Position treePositions in TreePositions)
            {
                List<Position> sameRowTrees = TreePositions.Where(tp => tp.Row == treePositions.Row && tp.Column > treePositions.Column).ToList();
                List<Position> sameColumnTrees = TreePositions.Where(tp => tp.Column == treePositions.Column && tp.Row > treePositions.Row).ToList();

                foreach (Position sameRowTree in sameRowTrees)
                {
                    int distance = sameRowTree.Column - treePositions.Column;

                    Position? bottomLeftCorner = sameColumnTrees.FirstOrDefault(sct => sct.Row > sameRowTree.Row && sct.Row - treePositions.Row == distance);

                    if (bottomLeftCorner is not null && TreePositions.Any(tp => tp.Row == bottomLeftCorner?.Row && tp.Column == sameRowTree.Column))
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        public int CountRotatedSquares()
        {
            int count = 0;

            foreach (Position treePositions in TreePositions)
            {
                List<Position> rightSideTrees = TreePositions.Where(tp => tp.Column > treePositions.Column && tp.Row >= treePositions.Row).ToList();

                foreach(Position rightSideTree in rightSideTrees)
                {
                    (int right, int down) steps = (rightSideTree.Column - treePositions.Column, rightSideTree.Row - treePositions.Row);

                    Position? bottomSideTree = TreePositions.FirstOrDefault(tp => tp.Column == rightSideTree.Column - steps.down && tp.Row == rightSideTree.Row + steps.right);

                    if (bottomSideTree is null)
                    {
                        continue;
                    }

                    if (TreePositions.Any(tp => tp.Column == bottomSideTree.Column - steps.right && tp.Row == bottomSideTree.Row - steps.down))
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

    private class Position
    {
        public int Column { get; }
        public int Row { get; }

        public Position(int x, int y)
        {
            Column = x;
            Row = y;
        }       
    }
}
