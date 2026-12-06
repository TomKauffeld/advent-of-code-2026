using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdventOfCode.Core.Helpers;

namespace AdventOfCode.Day04
{
    public static class Program
    {
        private const string Chars = "roygbv";
        
        private static async Task<List<string>> GetInput(int test = -1)
        {
            return await InputFileHelper.GetLines(test);
        }

        private static int MinRequired(char[] line, int currentMin)
        {
            if (line.Count(c => c == '?') >= line.Length - 1)
                return 1;
            int index = line.IndexOf('?');
            if (index >= 0)
            {
                foreach (char c in Chars)
                {
                    line[index] = c;
                    int result = MinRequired(line, currentMin);
                    if (result < currentMin)
                        currentMin = result;
                }
                line[index] = '?';
                return currentMin;
            }

            for (int i = 1; i <= line.Length && i < currentMin; ++i)
            {
                bool ok = true;
                for (int j = i; j < line.Length && ok; j += i)
                {
                    for (int k = 0; k < i && j + k < line.Length && ok; ++k)
                    {
                        if (line[k] != line[j + k])
                            ok = false;
                    }
                }
                if (ok && i < currentMin)
                    currentMin = i;
            }
            //Console.WriteLine(string.Join("", line) + ": " + currentMin);
            return currentMin;
        }
        
        public static async Task Part1(int test = -1)
        {
            List<string> input = await GetInput(test);
            int total = 0;
            foreach (string s in input)
            {
                int local = MinRequired([.. s], int.MaxValue);
                Console.WriteLine($"{s}: {local}");
                total += local;
            }
            Console.WriteLine($"Part 1: {total}");
        }
        
        

        private static int MinRequiredV2(char[] line)
        {
            for (int i = 1; i <= line.Length; ++i)
            {
                char[] test = [.. line.Take(i)];
                bool ok = true;
                for (int j = i; j < line.Length && ok; j += i)
                {
                    for (int k = 0; k < i && j + k < line.Length && ok; ++k)
                    {
                        if (test[k] == line[j + k] || line[j + k] == '?')
                            continue;
                        if (test[k] == '?')
                            test[k] = line[j + k];
                        else
                            ok = false;
                    }
                }
                if (ok)
                    return i;
            }
            return int.MaxValue;
        }
        
        public static async Task Part2(int test = -1)
        {
            List<string> input = await GetInput(test);
            string inputAll = string.Join("", input);
            int total = MinRequiredV2([.. inputAll]);
            Console.WriteLine($"Part 2: {total}");
        }
        
        
        public static async Task Main(string[] args)
        {
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: -1);
        }
    }
}
