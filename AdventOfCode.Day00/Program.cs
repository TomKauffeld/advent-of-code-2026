using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdventOfCode.Core.Helpers;

namespace AdventOfCode.Day00
{
    public static class Program
    {
        private static async Task<List<string>> GetInput(int test = -1)
        {
            return await InputFileHelper.GetLines(test);
        }
        
        public static async Task Part1(int test = -1)
        {
            List<string> input = await GetInput(test);
            Console.WriteLine($"Part 1: {input.FirstOrDefault()}");
        }
        
        public static async Task Part2(int test = -1)
        {
            List<string> input = await GetInput(test);
            Console.WriteLine($"Part 2: {input.FirstOrDefault()}");
        }
        
        public static async Task Main(string[] args)
        {
            await TestHelper.Test();
            //await TestHelper.Main(part: -1, test: -1);
        }
    }
}
