using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AdventOfCode.Core.Helpers;

namespace AdventOfCode.Day05
{
    public static partial class Program
    {
        private static async Task<List<string>> GetInput(int test = -1)
        {
            List<string> lines = await InputFileHelper.GetLines(test);
            List<string> instructions = [];
            foreach (string line in lines)
            {
                MatchCollection matches = MyRegex.Matches(line);
                foreach (Match match in matches)
                {
                    if (match.Groups["instruction"].Success)
                    {
                        instructions.Add(match.Groups["instruction"].Value);
                    }
                }
            }
            return instructions;
        }

        private static int ExecuteInstruction(string instruction, int display = 0)
        {
            if (instruction.StartsWith('*'))
                display *= instruction[1] - '0';
            else if (instruction.StartsWith('/'))
                display /= instruction[1] - '0';
            else if (instruction.Contains("->"))
                display = int.Parse(display.ToString().Replace(instruction[0], instruction[^1]));
            else if (instruction is "bksp")
                display /= 10;
            else if (instruction is "oct")
            {
                string oct = Convert.ToString(display, 8);
                display = int.Parse(oct);
            }
            else
                display = display * 10 + instruction[0] - '0';
            return display;
        }

        private static int ExecuteInstructions(List<string> instructions, int display = 0)
        {
            foreach (string instruction in instructions)
            {
                display = ExecuteInstruction(instruction, display);
            }
            return display;
        }
        
        
        public static async Task Part1(int test = -1)
        {
            List<string> input = await GetInput(test);
            List<int> numbers = [0];
            for (int i = 0; i < input.Count; ++i)
            {
                numbers.Add(ExecuteInstructions([input[i]]));
                
                for (int j = 0; j < input.Count; ++j)
                {
                    numbers.Add(ExecuteInstructions([input[i], input[j]]));
                    for (int k = 0; k < input.Count; ++k)
                    {
                        numbers.Add(ExecuteInstructions([input[i], input[j], input[k]]));
                    }
                }
            }

            IOrderedEnumerable<int> distinct = numbers.Distinct().Order();
            long total = distinct.Sum();
            
            Console.WriteLine($"Part 1: {total}");
        }


        private static void CalculateRecurse(ref ConcurrentDictionary<int, int> results, List<string> instructions,
            int display = 0, int instructionCount = 0)
        {
            int resultCount = results.GetOrAdd(display, _ => instructionCount);
            if (resultCount == instructionCount)
            {
                foreach (string instruction in instructions)
                {
                    int next = ExecuteInstruction(instruction, display);
                    if (next < 10_000)
                        CalculateRecurse(ref results, instructions, next, instructionCount + 1);
                }
            }
        }

        private static void CalculateLoop(ref ConcurrentDictionary<int, int> results, List<string> instructions)
        {
            PriorityQueue<(int display, int instructionIndex), int> queue = new();
            
            for (int i = 0; i < instructions.Count; ++i)
                queue.Enqueue((0, i), 0);

            while (queue.TryDequeue(out (int display, int instructionIndex) item, out int instructionCount))
            {
                int display = ExecuteInstruction(instructions[item.instructionIndex], item.display);
                if (display >= 10_000)
                    continue;
                if (!results.TryAdd(display, instructionCount + 1))
                    continue;
                for (int i = 0; i < instructions.Count; ++i)
                    queue.Enqueue((display, i), instructionCount + 1);
            }
        }
        
        public static async Task Part2(int test = -1)
        {
            List<string> input = await GetInput(test);
            ConcurrentDictionary<int, int> results = [];
            
            CalculateLoop(ref results, input);

            int result = results.Sum(kv => kv.Key);
            
            Console.WriteLine($"Part 2: {result}");
        }
        
        public static async Task Main(string[] args)
        {
            //await TestHelper.Test();
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: -1);
        }

        [GeneratedRegex(@"\[(?<instruction>[^\]]+)\]")]
        private static partial Regex MyRegex { get; }
    }
}
