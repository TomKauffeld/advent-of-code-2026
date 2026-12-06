using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdventOfCode.Core.Helpers;

namespace AdventOfCode.Day01
{
    public static class Program
    {
        private static async Task<List<int>> GetInput(int test = -1)
        {
            return await InputFileHelper.GetNumbers(test);
        }
        
        public static async Task Part1(int test = -1)
        {
            List<int> input = await GetInput(test);
            Dictionary<int, int> counts = [];
            foreach (int i in input)
            {
                if (!counts.TryAdd(i, 1))
                    ++counts[i];
            }
            List<int> ids =
            [
                .. counts
                    .OrderByDescending(kv => kv.Value)
                    .Take(3)
                    .Select(kv => kv.Key)
            ];
            int result = ids[0] * ids[1] * ids[2];
            
            Console.WriteLine($"Part 1: {result}");
        }
        
        public static async Task Part2(int test = -1)
        {
            List<int> input = await GetInput(test);
            Dictionary<int, int> counts = [];
            foreach (int i in input)
            {
                if (!counts.TryAdd(i, 1))
                    ++counts[i];
            }
            List<int> ids =
            [
                .. counts
                    .OrderBy(kv => kv.Value)
                    .Take(3)
                    .Select(kv => kv.Key)
            ];
            int result = ids[0] * ids[1] * ids[2];
            
            Console.WriteLine($"Part 2: {result}");
        }
        
        public static async Task Main(string[] args)
        {
            //await TestHelper.Test();
            await TestHelper.Main(part: -1, test: -1);
        }
    }
}
