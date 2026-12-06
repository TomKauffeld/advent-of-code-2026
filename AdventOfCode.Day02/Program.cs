using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdventOfCode.Core.Helpers;

namespace AdventOfCode.Day02
{
    public enum PathColor
    {
        Red = 0,
        Orange = 1,
        Yellow = 2,
        Green = 3,
        Blue = 4,
        Violet = 5
    }
    
    public static class Program
    {
        private static readonly int TotalEnumNumbers = Enum.GetValues<PathColor>().Length;
        
        private static async Task<List<PathColor>> GetInput(int test = -1)
        {
            string line = (await InputFileHelper.GetLines(test)).First();
            return line.Select(c => c switch
            {
                'r' => PathColor.Red,
                'o' => PathColor.Orange,
                'y' => PathColor.Yellow,
                'g' => PathColor.Green,
                'b' => PathColor.Blue,
                'v' => PathColor.Violet,
                _ => throw new ArgumentOutOfRangeException(nameof(c), c, null)
            }).ToList();
        }

        private static int GetDistance(PathColor from, PathColor to)
        {
            if (from == to)
                return TotalEnumNumbers;
            if (to > from)
                return to - from;
            return to + TotalEnumNumbers - from;
        }
        
        public static async Task Part1(int test = -1)
        {
            List<PathColor> input = await GetInput(test);
            long distance = 0;
            PathColor currentPos = PathColor.Red;
            foreach (PathColor color in input)
            {
                distance += GetDistance(currentPos, color);
                currentPos = color;
            }
            Console.WriteLine($"Part 1: {distance}");
        }
        
        public static async Task Part2(int test = -1)
        {
            List<PathColor> input = await GetInput(test);
            Dictionary<PathColor, int> counts = [];
            foreach (PathColor color in input)
            {
                if (!counts.TryAdd(color, 1))
                    ++counts[color];
            }
            long distance = 0;
            PathColor currentPos = PathColor.Red;
            while (counts.Count > 0)
            {
                int maxSingleDistance = 0;
                PathColor maxSingleColor = currentPos;
                foreach (KeyValuePair<PathColor, int> item in counts)
                {
                    int d = GetDistance(currentPos, item.Key);
                    if (d > maxSingleDistance)
                    {
                        maxSingleDistance = d;
                        maxSingleColor = item.Key;
                    }
                }
                if (counts.Remove(maxSingleColor, out int count))
                {
                    distance += maxSingleDistance;
                    distance += GetDistance(maxSingleColor, maxSingleColor) * (count - 1);
                    currentPos = maxSingleColor;
                }
            }
            Console.WriteLine($"Part 2: {distance}");
        }
        
        public static async Task Main(string[] args)
        {
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: -1);
        }
    }
}
