using System.Diagnostics;

namespace AdventOfCode2026.Day06;

internal class Code : CodeBase
{
    protected override int DayNumber => 6;
    protected override List<int> ExampleInputsPartOne => [1];
    protected override List<int> ExampleInputsPartTwo => [0];
    protected override List<int> ExampleAnswersPartOne => [6];
    protected override List<int> ExampleAnswersPartTwo => [0];

    protected override int SolvePartOne(string[] input)
    {
        List<Node> nodes = [];

        foreach (string line in input)
        {
            ParseLine(nodes, line);
        }

        while(nodes.Count > 1)
        {
            int lowestNodeCount = nodes.MinBy(n => n.Connections.Count)!.Connections.Count;

            List<Node> nodesToRemove = [];

            foreach (Node? leastConnectedNode in nodes.Where(n => n.Connections.Count == lowestNodeCount))
            {
                leastConnectedNode.Disconnect(nodes);

                nodesToRemove.Add(leastConnectedNode);
            }

            nodes.RemoveAll(nodesToRemove.Contains);
        }

        return nodes.First().Number;
    }

    protected override int SolvePartTwo(string[] input)
    {
        return 0;
    }

    [DebuggerDisplay("{Number} -> {DisplayConnections}")]
    private class Node
    {
        public int Number { get; set; }
        public HashSet<int> Connections { get; } = [];
        private string DisplayConnections => string.Join(" , ", Connections);

        public void Connect(List<Node> nodes, int otherNodeNumber)
        {
            Connections.Add(otherNodeNumber);

            Node? otherNode = nodes.FirstOrDefault(n => n.Number == otherNodeNumber);

            if (otherNode is null)
            {
                nodes.Add(new Node { Number = otherNodeNumber });

                otherNode = nodes.First(n => n.Number == otherNodeNumber);
            }

            otherNode.Connections.Add(Number);
        }

        public void Disconnect(List<Node> nodes)
        {
            foreach (int nodeNumber in Connections)
            {
                Node otherNode = nodes.First(n => n.Number == nodeNumber);

                otherNode.Connections.Remove(Number);
            }

            Connections.Clear();
        }
    }

    private void ParseLine(List<Node> nodes, string input)
    {
        string[] parts = input.Split('-');

        int[] connections = parts[1].Split(',').Select(int.Parse).ToArray();

        int nodeNumber = int.Parse(parts[0]);

        Node? node = nodes.FirstOrDefault(n => n.Number == nodeNumber);

        if (node is null)
        {
            nodes.Add(new Node { Number = nodeNumber });

            node = nodes.First(n => n.Number == nodeNumber);
        }

        foreach (int connection in connections)
        {
            node.Connect(nodes, connection);
        }
    }
}
