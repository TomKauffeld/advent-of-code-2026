using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
            int searchNodeValue = test < 0 ? 2026 : 7;
            Dictionary<int, (int x, int y)> nodeValueToCoordinates = [];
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

            // Step one, find the corners and edges
            List<(int id, int node)> nodes = graph.GetNodesWhere(_ => true);
            List<(int id, int node)> corners = [];
            List<(int id, int node)> edgeNodes = [];
            foreach ((int id, int node) in nodes)
            {
                List<(int id, int cost)> neighbors = graph.GetNeighborsOut(id);
                if (neighbors.Count == 2)
                    corners.Add((id, node));
                if (neighbors.Count == 3)
                    edgeNodes.Add((id, node));
            }
            
            // Calculate the size of the field/square
            int dis01 = graph.FindPath(corners[0].id, corners[1].id)?.cost ?? -1;
            int dis02 = graph.FindPath(corners[0].id, corners[2].id)?.cost ?? -1;
            int dis03 = graph.FindPath(corners[0].id, corners[3].id)?.cost ?? -1;
            int size;
            if (dis01 == dis03 || dis01 == dis02)
            {
                size = dis01 + 1;
            } else if (dis02 == dis03)
            {
                size = dis02 + 1;
            }
            else
            {
                throw new Exception("No square found");
            }
            // Create the field, initialized to -1
            int[,] field = new int[size, size];
            for (int x = 0; x < size; ++x)
            {
                for (int y = 0; y < size; ++y)
                    field[x, y] = -1;
            }
            
            // Fill in the top and left sides
            field[0, 0] = corners[0].id;
            for (int i = 0; i < size - 1; ++i)
            {
                if (i == 0)
                {
                    List<(int id, int cost)> neighbors = graph
                        .GetNeighborsOut(field[0, 0])
                        .Where(n => edgeNodes.Any(e => e.id == n.id))
                        .ToList();
                    field[1, 0] = neighbors[0].id;
                    field[0, 1] = neighbors[1].id;
                }
                else
                {
                    (int id, int cost) neighborX = graph
                        .GetNeighborsOut(field[i, 0])
                        .Where(n => edgeNodes.Any(e => e.id == n.id) || corners.Any(c => c.id == n.id))
                        .First(e => e.id != field[i - 1, 0]);
                    
                    (int id, int cost) neighborY = graph
                        .GetNeighborsOut(field[0, i])
                        .Where(n => edgeNodes.Any(e => e.id == n.id) || corners.Any(c => c.id == n.id))
                        .First(e => e.id != field[0, i - 1]);

                    field[i + 1, 0] = neighborX.id;
                    field[0, i + 1] = neighborY.id;
                }
            }
            // Fill in the rest of the field
            for (int y = 1; y < size; ++y)
            {
                for (int x = 1; x < size; ++x)
                {
                    List<int> neighborsTop = graph
                        .GetNeighborsOut(field[x, y - 1])
                        .Select(n => n.id)
                        .ToList();
                    (int id, int cost) point = graph
                        .GetNeighborsOut(field[x - 1, y])
                        .Where(n => neighborsTop.Contains(n.id))
                        .First(n => n.id != field[x - 1, y - 1]);
                    field[x, y] = point.id;
                }
            }
            
            // Use the reference points to determine the field's orientation.
            List<int> valuesToMap = [.. nodeValueToCoordinates.Keys];
            List<((int x, int y) fieldCoordinates, (int x, int y) targetCoordinates)> referencePoints = valuesToMap
                .Select(nodeValue =>
                {
                    int nodeId = graph.GetFirstNodeWhere(n => n == nodeValue)!.Value;
                    return (field.GetIndexOf(nodeId), nodeValueToCoordinates[nodeValue]);
                })
                .ToList();
            List<Func<(int x, int y), (int x, int y)>> transformations =
            [
                point => (point.x, point.y),
                point => (-point.x, point.y),
                point => (point.x, -point.y),
                point => (-point.x, -point.y),
                point => (point.y, point.x),
                point => (-point.y, point.x),
                point => (point.y, -point.x),
                point => (-point.y, -point.x)
            ];
            Func<(int x, int y), (int x, int y)> transform = transformations
                .First(orientation => referencePoints.Skip(1).All(reference =>
                {
                    (int x, int y) fieldDelta = (
                        reference.fieldCoordinates.x - referencePoints[0].fieldCoordinates.x,
                        reference.fieldCoordinates.y - referencePoints[0].fieldCoordinates.y
                    );
                    (int x, int y) targetDelta = (
                        reference.targetCoordinates.x - referencePoints[0].targetCoordinates.x,
                        reference.targetCoordinates.y - referencePoints[0].targetCoordinates.y
                    );
                    return orientation.Invoke(fieldDelta) == targetDelta;
                }));

            // Now we have the transformation required to rotate from the field to the reference
            // So calculate the offsetX, and offsetY using 1 of those reference points
            (int x, int y) referenceOrientedCoordinates = transform.Invoke(referencePoints[0].fieldCoordinates);
            int offsetX = referencePoints[0].targetCoordinates.x - referenceOrientedCoordinates.x;
            int offsetY = referencePoints[0].targetCoordinates.y - referenceOrientedCoordinates.y;
            
            // And finally, calculate the position of the request node
            int searchId = graph.GetFirstNodeWhere(n => n == searchNodeValue)!.Value;

            // Get the field coordinates
            (int x, int y) searchFieldCoordinates = field.GetIndexOf(searchId);
            // Transform into the correct orientation
            (int x, int y) searchOrientedCoordinates = transform.Invoke(searchFieldCoordinates);
            // And finally add the offset
            (int x, int y) searchFinalCoordinates = (searchOrientedCoordinates.x + offsetX, searchOrientedCoordinates.y + offsetY);
            
            Console.WriteLine($"Part 2: {searchFinalCoordinates.x},{searchFinalCoordinates.y}");
        }
        
        public static async Task Main(string[] args)
        {
            //await TestHelper.Test();
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: -1);
        }
    }
}
