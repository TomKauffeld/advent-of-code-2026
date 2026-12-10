using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdventOfCode.Core;
using AdventOfCode.Core.Extensions;
using AdventOfCode.Core.Helpers;
using AdventOfCode.Day10.Extensions;

namespace AdventOfCode.Day10
{
    public static class Program
    {
        private static async Task<List<Field<bool>>> GetInput(int test = -1)
        {
            List<Field<bool>> fields = await InputFileHelper.GetFields<bool>(test);

            return fields;
        }

        private static List<Field> SplitFields(Field field)
        {
            List<int> splits = [];
            for (int x = 0; x < field.Width; ++x)
            {
                bool full = true;
                for (int y = 0; y < field.Height && full; ++y)
                {
                    full &= field.Get(x, y) == '#';
                }
                if (full)
                    splits.Add(x);
            }
            List<Field> fields = [];
            for (int i = 1; i < splits.Count; ++i)
            {
                int startX = splits[i - 1];
                int endX = splits[i];
                int width = endX - startX;
                char[] data = new char[width * field.Height];
                for (int y = 0; y < field.Height; ++y)
                {
                    for (int x = 0; x < width; ++x)
                    {
                        data[x + y * width] = field.Get(x + startX, y);
                    }
                }
                fields.Add(new Field(data, width, field.Height));
            }
            return fields;
        }

        private static PositionalGraph<char> CreateGraph(Field field)
        {
            PositionalGraph<char> graph = new();
            for (int x = 0; x < field.Width; ++x)
            {
                for (int y = 0; y < field.Height; ++y)
                {
                    char c = field.Get(x, y);
                    if (c is '#')
                        continue;
                    if (!graph.GetNodeId(x, y).HasValue)
                        graph.AddNode(x, y, c);
                    if (field.CanMoveLeft(x, y))
                        graph.AddBidirectionalEdge((x - 1, y), (x, y));
                    if (field.CanMoveUp(x,y))
                        graph.AddBidirectionalEdge((x, y - 1), (x, y));
                }
            }
            return graph;
        }
        
        public static async Task Part1(int test = -1)
        {
            List<Field<bool>> input = await GetInput(test);
            List<List<long>> scores = [];

            foreach (Field<bool> multipleField in input)
            {
                List<Field> fields = SplitFields(multipleField);
                List<long> localScores = [];
                foreach (Field field in fields)
                {
                    PositionalGraph<char> graph = CreateGraph(field);
                    int? startId = graph.GetFirstNodeWhere(p => p.Value == '@');
                    int? endId = graph.GetFirstNodeWhere(p => p.Value == 'S');
                    if (startId.HasValue && endId.HasValue)
                    {
                        (int cost, List<int> reversePath)? path = graph.FindPath(startId.Value, endId.Value);
                        if (path.HasValue)
                        {
                            localScores.Add(path.Value.cost);
                        }
                    }
                }
                scores.Add(localScores);
            }

            List<long> sums = scores.Select(s => s.Sum()).ToList();
            long mult = 1;
            foreach (long sum in sums)
            {
                mult *= sum;
            }
            
            Console.WriteLine($"Part 1: {mult}");
        }
        
        
        public static async Task Main(string[] args)
        {
            //await TestHelper.Test();
            await TestHelper.Main(part: -1, test: -1);
        }
    }
}
