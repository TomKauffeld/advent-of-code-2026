using AdventOfCode.Core;
using AdventOfCode.Core.Extensions;
using AdventOfCode.Core.Helpers;

namespace AdventOfCode.Day06
{
    public static class Program
    {
        private static async Task<Graph<int>> GetInput(int test = -1)
        {
            List<string> lines = await InputFileHelper.GetLines(test);
            Graph<int> graph = new();
            Dictionary<int, int> valueToId = [];
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                parts = [..parts[0].Split('-'), .. parts.Length > 1 ? parts[1..] : []];
                int firstValue = int.Parse(parts[0]);
                if (!valueToId.TryGetValue(firstValue, out int firstId))
                {
                    firstId = graph.AddNode(firstValue);
                    valueToId[firstValue] = firstId;
                }
                foreach (string otherValueString in parts[1..])
                {
                    int otherValue = int.Parse(otherValueString);
                    
                    if (!valueToId.TryGetValue(otherValue, out int otherId))
                    {
                        otherId = graph.AddNode(otherValue);
                        valueToId[otherValue] = otherId;
                    }
                    graph.AddBidirectionalEdge(firstId, otherId);
                }
            }
            return graph;
        }

        public static async Task Part1(int test = -1)
        {
            Graph<int> graph = await GetInput(test);

            List<(int id, int node)> nodes = graph.GetNodesWhere(_ => true);
            List<(int id, int node)> corners = [];
            List<(int id, int node)> centerNodes = [];
            foreach ((int id, int node) in nodes)
            {
                List<(int id, int cost)> neighbors = graph.GetNeighborsOut(id);
                if (neighbors.Count == 2)
                    corners.Add((id, node));
                if (neighbors.Count == 4)
                    centerNodes.Add((id, node));
            }
            int dis01 = graph.FindPath(corners[0].id, corners[1].id)?.cost ?? -1;
            int dis02 = graph.FindPath(corners[0].id, corners[2].id)?.cost ?? -1;
            int dis03 = graph.FindPath(corners[0].id, corners[3].id)?.cost ?? -1;
            int expectedDistance;
            if (dis01 == dis03 || dis01 == dis02)
            {
                expectedDistance = dis01;
            } else if (dis02 == dis03)
            {
                expectedDistance = dis02;
            }
            else
            {
                throw new Exception("No square found");
            }
            int foundNode = -1;
            foreach ((int id, int node) in centerNodes)
            {
                int distance = graph.FindPath(corners[0].id, id)?.cost ?? -1;
                if (distance != expectedDistance)
                    continue;
                distance = graph.FindPath(corners[1].id, id)?.cost ?? -1;
                if (distance != expectedDistance)
                    continue;
                distance = graph.FindPath(corners[2].id, id)?.cost ?? -1;
                if (distance != expectedDistance)
                    continue;
                distance = graph.FindPath(corners[3].id, id)?.cost ?? -1;
                if (distance != expectedDistance)
                    continue;
                foundNode = node;
                break;
            }
            
            Console.WriteLine($"Part 1: {foundNode}");
        }


        public static async Task Part2(int test = -1)
        {
            Dictionary<int, (int x, int y)> nodeValueToCoordinates = [];
            Dictionary<(int x, int y), int> coordinatesToNodeValues = [];
            if (test < 0)
            {
                nodeValueToCoordinates[1] = (47, 30);
                nodeValueToCoordinates[2] = (29, 59);
                nodeValueToCoordinates[3] = (56, 35);
            }
            else
            {
                nodeValueToCoordinates[1] = (11, 20);
                nodeValueToCoordinates[2] = (10, 22);
                nodeValueToCoordinates[3] = (12, 20);
            }
            Graph<int> graph = await GetInput(test);

            
        }
        
        public static async Task Main(string[] args)
        {
            //await TestHelper.Test();
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: 0);
        }
    }
}
