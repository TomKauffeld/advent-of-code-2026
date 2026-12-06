using System;
using System.Threading.Tasks;
using AdventOfCode.Core;
using AdventOfCode.Core.Helpers;

namespace AdventOfCode.Day03
{
    public static class Program
    {
        private static async Task<Field<bool>> GetInput(int test = -1)
        {
            return await InputFileHelper.GetField<bool>(test);
        }

        private static bool IsSquare(Field<bool> field, int x, int y, int length)
        {
            return field.Get(x, y) == '#' &&
                   field.Get(x + length, y) == '#' &&
                   field.Get(x, y + length) == '#' &&
                   field.Get(x + length, y + length) == '#';
        }

        private static bool IsSquare(Field<bool> field, int x, int y, int length, int offset)
        {
            return field.Get(x + offset, y) == '#' &&
                   field.Get(x + length, y + offset) == '#' &&
                   field.Get(x, y + length - offset) == '#' &&
                   field.Get(x + length - offset, y + length) == '#';
        }
        
        public static async Task Part1(int test = -1)
        {
            Field<bool> field = await GetInput(test);
            long squares = 0;
            long tests = 0;

            for (int length = 1; length < field.Width && length < field.Height; ++length)
            {
                for (int x = 0; x < field.Width - length; ++x)
                {
                    for (int y = 0; y < field.Height - length; ++y)
                    {
                        ++tests;
                        if (IsSquare(field, x, y, length))
                            ++squares;
                    }
                }
            }
            Console.WriteLine($"Part 1: {squares} / {tests}");
        }
        
        public static async Task Part2(int test = -1)
        {
            Field<bool> field = await GetInput(test);
            long squares = 0;
            long tests = 0;

            for (int length = 1; length < field.Width && length < field.Height; ++length)
            {
                for (int x = 0; x < field.Width - length; ++x)
                {
                    for (int y = 0; y < field.Height - length; ++y)
                    {
                        for (int offset = 0; offset < length; ++offset)
                        {
                            ++tests;
                            if (IsSquare(field, x, y, length, offset))
                                ++squares;
                        }
                    }
                }
            }
            Console.WriteLine($"Part 2: {squares} / {tests}");
        }
        
        public static async Task Main(string[] args)
        {
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: -1);
        }
    }
}
