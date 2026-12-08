using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdventOfCode.Core.Helpers;

namespace AdventOfCode.Day08
{
    public static class Program
    {
        private class Input
        {
            public string Seed { get; set; } = string.Empty;
            public long Start { get; set; }
            public long Length { get; set; }
        }
        
        private static async Task<Input> GetInput(int test = -1)
        {
            Input input = new();
            List<string> lines = await InputFileHelper.GetLines(test);
            foreach (string line in lines)
            {
                string[] parts = line.Split(':');
                if (parts.Length == 2)
                {
                    string key = parts[0].Trim().ToLowerInvariant();
                    string value = parts[1].Trim();
                    switch (key)
                    {
                        case "seed":
                            input.Seed = value;
                            break;
                        case "password start":
                            input.Start = int.Parse(value);
                            break;
                        case "password length":
                            input.Length = int.Parse(value);
                            break;
                    }
                }
            }
            return input;
        }
        
        public static async Task Part1(int test = -1)
        {
            Input input = await GetInput(test);
            char[] buffer = new char[input.Start - 1 + input.Length];
            int step = 0;
            int length = input.Seed.Length;
            for (int i = 0; i < length; ++i)
                buffer[i] = input.Seed[i];
            while (length < buffer.Length)
            {
                ++step;
                for (int i = 0; i < step && length < buffer.Length; ++i)
                {
                    int fromIndex = step - 1 + (step - 1) - i;
                    char c = buffer[fromIndex];
                    buffer[length] = c;
                    ++length;
                }
            }
            Span<char> password = buffer.AsSpan((int)(input.Start - 1), (int)input.Length);
            Console.WriteLine($"Part 1: {string.Join("", [.. password])}");
        }


        private static (long step, long offset) GetStep(long position)
        {
            double pos = (Math.Sqrt(8d * position + 1) - 1) / 2d;
            long step = (long)Math.Floor(pos);
            long start = (step | 1) * ((step + 1) / 2);
            long offset = position - start;
            return (step, offset);
        } 

        private static char GetCharAt(string seed, long position)
        {
            if (position < seed.Length)
                return seed[(int)position];
            (long step, long offset) = GetStep(position - seed.Length);
            long newPosition = step + step - offset;
            return GetCharAt(seed, newPosition);
        }
        
        public static async Task Part2(int test = -1)
        {
            Input input = await GetInput(test);
            input.Start += 100_000_000_000_000;
            string password = "";
            for (int i = 0; i < input.Length; ++i)
            {
                char c = GetCharAt(input.Seed, input.Start - 1 + i);
                password += c;
            }
            
            Console.WriteLine($"Part 2: {password}");
        }
        
        
        public static async Task Main(string[] args)
        {
            //await TestHelper.Test();
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: -1);
        }
    }
}
