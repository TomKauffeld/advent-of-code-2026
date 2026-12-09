using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AdventOfCode.Core;
using AdventOfCode.Core.Helpers;
using AdventOfCode.Day09.Extensions;

namespace AdventOfCode.Day09
{
    public static class Program
    {
        private static async Task<Field> GetInput(int test = -1)
        {
            Field field = await InputFileHelper.GetField(test);
            return field;
        }

        
        private static bool FillInUsingRules(Field field)
        {
            bool changed = false;

            for (int x = 0; x < field.Width; ++x)
            {
                for (int y = 0; y < field.Height; ++y)
                {
                    if (field.Get(x, y) != '.')
                        continue;
                    bool? canGoLeft = field.HasLinkToRight(x - 1, y);
                    bool? canGoRight = field.HasLinkToLeft(x + 1, y);
                    bool? canGoTop = field.HasLinkToBottom(x, y - 1);
                    bool? canGoBottom = field.HasLinkToTop(x, y + 1);

                    if (canGoLeft is false && canGoRight is false && canGoBottom is not false & canGoTop is not false)
                        field.Set(x, y, '|');
                    if (canGoBottom is false && canGoTop is false && canGoLeft is not false & canGoRight is not false)
                        field.Set(x, y, '-');
                    if (canGoLeft is false && canGoTop is false && canGoBottom is not false & canGoRight is not false)
                        field.Set(x, y, 'F');
                    if (canGoRight is false && canGoTop is false && canGoBottom is not false & canGoLeft is not false)
                        field.Set(x, y, '7');
                    if (canGoLeft is false && canGoBottom is false && canGoTop is not false & canGoRight is not false)
                        field.Set(x, y, 'L');
                    if (canGoRight is false && canGoBottom is false && canGoLeft is not false & canGoTop is not false)
                        field.Set(x, y, 'J');
                    if (canGoBottom is true && canGoTop is true && canGoRight is not true && canGoLeft is not true)
                        field.Set(x, y, '|');
                    if (canGoRight is true && canGoLeft is true && canGoTop is not true && canGoBottom is not true)
                        field.Set(x, y, '-');
                    if (canGoRight is true && canGoBottom is true && canGoLeft is not true & canGoTop is not true)
                        field.Set(x, y, 'F');
                    if (canGoLeft is true && canGoBottom is true && canGoTop is not true & canGoRight is not true)
                        field.Set(x, y, '7');
                    if (canGoRight is true && canGoTop is true && canGoBottom is not true & canGoLeft is not true)
                        field.Set(x, y, 'L');
                    if (canGoLeft is true && canGoTop is true && canGoRight is not true & canGoBottom is not true)
                        field.Set(x, y, 'J');
                    if (field.Get(x, y) != '.')
                        changed = true;
                }
            }

            return changed;
        }

        private static List<char> GetPossible(Field field, int x, int y)
        {
            char current = field.Get(x, y);
            if (current is not '.')
                return [current];
            bool? canGoLeft = field.HasLinkToRight(x - 1, y);
            bool? canGoRight = field.HasLinkToLeft(x + 1, y);
            bool? canGoTop = field.HasLinkToBottom(x, y - 1);
            bool? canGoBottom = field.HasLinkToTop(x, y + 1);
            List<char> possibles = [];

            if (canGoTop is not false && canGoBottom is not false)
                possibles.Add('|');
            if (canGoLeft is not false && canGoRight is not false)
                possibles.Add('-');
            if (canGoRight is not false && canGoBottom is not false)
                possibles.Add('F');
            if (canGoLeft is not false && canGoBottom is not false)
                possibles.Add('7');
            if (canGoTop is not false && canGoRight is not false)
                possibles.Add('L');
            if (canGoTop is not false && canGoLeft is not false)
                possibles.Add('J');
            return possibles;
        }
        
        
        private static bool? FillInUsingRulesAndCheck(Field field)
        {
            bool changed = false;

            for (int x = 0; x < field.Width; ++x)
            {
                for (int y = 0; y < field.Height; ++y)
                {
                    bool? canGoLeft = field.HasLinkToRight(x - 1, y);
                    bool? canGoRight = field.HasLinkToLeft(x + 1, y);
                    bool? canGoTop = field.HasLinkToBottom(x, y - 1);
                    bool? canGoBottom = field.HasLinkToTop(x, y + 1);
                    char current = field.Get(x, y);
                    if (current is not '.')
                    {
                        switch (current)
                        {
                            case '|' when canGoTop is false || canGoBottom is false:
                            case '|' when canGoLeft is true || canGoRight is true:
                            case '-' when canGoLeft is false || canGoRight is false:
                            case '-' when canGoTop is true || canGoBottom is true:
                            case 'F' when canGoRight is false || canGoBottom is false:
                            case 'F' when canGoTop is true || canGoLeft is true:
                            case '7' when canGoLeft is false || canGoBottom is false:
                            case '7' when canGoTop is true || canGoRight is true:
                            case 'L' when canGoRight is false || canGoTop is false:
                            case 'L' when canGoLeft is true || canGoBottom is true:
                            case 'J' when canGoTop is false || canGoLeft is false:
                            case 'J' when canGoRight is true || canGoBottom is true:
                                return null;
                        }
                    }
                    else
                    {
                        if (canGoLeft is false && canGoRight is false)
                        {
                            if (canGoBottom is not false & canGoTop is not false)
                                field.Set(x, y, '|');
                            else
                                return null;
                        }
                        if (canGoBottom is false && canGoTop is false)
                        {
                            if (canGoLeft is not false & canGoRight is not false)
                                field.Set(x, y, '-');
                            else
                                return null;
                        }
                        if (canGoLeft is false && canGoTop is false)
                        {
                            if (canGoBottom is not false & canGoRight is not false)
                                field.Set(x, y, 'F');
                            else
                                return null;
                        }
                        if (canGoRight is false && canGoTop is false)
                        {
                            if (canGoBottom is not false & canGoLeft is not false)
                                field.Set(x, y, '7');
                            else
                                return null;
                        }
                        if (canGoLeft is false && canGoBottom is false)
                        {
                            if (canGoTop is not false & canGoRight is not false)
                                field.Set(x, y, 'L');
                            else
                                return null;
                        }
                        if (canGoRight is false && canGoBottom is false)
                        {
                            if (canGoLeft is not false & canGoTop is not false)
                                field.Set(x, y, 'J');
                            else
                                return null;
                        }
                        if (canGoBottom is true && canGoTop is true)
                        {
                            if (canGoRight is not true && canGoLeft is not true)
                                field.Set(x, y, '|');
                            else
                                return null;
                        }
                        if (canGoRight is true && canGoLeft is true)
                        {
                            if (canGoTop is not true && canGoBottom is not true)
                                field.Set(x, y, '-');
                            else
                                return null;
                        }
                        if (canGoRight is true && canGoBottom is true)
                        {
                            if (canGoLeft is not true & canGoTop is not true)
                                field.Set(x, y, 'F');
                            else
                                return null;
                        }
                        if (canGoLeft is true && canGoBottom is true)
                        {
                            if (canGoTop is not true & canGoRight is not true)
                                field.Set(x, y, '7');
                            else
                                return null;
                        }
                        if (canGoRight is true && canGoTop is true)
                        {
                            if (canGoBottom is not true & canGoLeft is not true)
                                field.Set(x, y, 'L');
                            else
                                return null;
                        }
                        if (canGoLeft is true && canGoTop is true)
                        {
                            if (canGoRight is not true & canGoBottom is not true)
                                field.Set(x, y, 'J');
                            else
                                return null;
                        }
                        if (field.Get(x, y) != '.')
                            changed = true;
                    }
                }
            }

            return changed;
        }

        private static long CalculateCost(Field field)
        {
            long cost = 0;
            Dictionary<char, long> costs = new()
            {
                { '|', 2 },
                { '-', 3 },
                { 'F', 5 },
                { '7', 7 },
                { 'L', 11 },
                { 'J', 13 }
            };
            for (int x = 0; x < field.Width; ++x)
            {
                for (int y = 0; y < field.Height; ++y)
                {
                    long charCost = costs.GetValueOrDefault(field.Get(x, y));
                    long mult = 1 + x * 1000 + y;
                    cost += mult * charCost;
                }
            }
            return cost;
        }

        private static bool ValidatePartialField(Field field)
        {
            int requiredPath = field.Height * field.Width;
            List<(int x, int y)> startingPositions = [];
            for (int x = 0; x < field.Width; ++x)
            {
                for (int y = 0; y < field.Height; ++y)
                {
                    if (field.Get(x, y) == '#')
                        --requiredPath;
                    else if (field.Get(x, y) == 'F')
                        startingPositions.Add((x, y));
                }
            }
            while (startingPositions.Count > 0)
            {
                (int x, int y) startingPosition = startingPositions[^1];
                startingPositions.RemoveAt(startingPositions.Count - 1);
                (int x, int y)? last = null;
                (int x, int y) current = startingPosition;
                int pathLength = 0;
                bool canRun = true;
                while (canRun && (current.x != startingPosition.x || current.y != startingPosition.y || !last.HasValue))
                {
                    List<(int x, int y)> possibles = field.GetPossibleDirections(current.x, current.y);
                    List<(int x, int y)> next = possibles
                        .Where(p => !last.HasValue || p.x != last.Value.x || p.y != last.Value.y)
                        .ToList();
                    if (next.Count != 1 && last.HasValue)
                        canRun = false;
                    else if (next.Count != 2 && !last.HasValue)
                        canRun = false;
                    else
                    {
                        ++pathLength;
                        last = current;
                        current = next[0];
                        int index = startingPositions.FindIndex(pos => pos.x == current.x && pos.y == current.y);
                        if (index >= 0)
                            startingPositions.RemoveAt(index);
                    }
                }
                if (canRun)
                    return pathLength == requiredPath;
            }
            return true;
        }
        
        private static bool? ValidateField(Field field)
        {
            int requiredPath = field.Height * field.Width;

            (int x, int y)? startingPos = null;
            for (int x = 0; x < field.Width; ++x)
            {
                for (int y = 0; y < field.Height; ++y)
                {
                    if (field.Get(x, y) == '#')
                        --requiredPath;
                    else if (field.Get(x, y) == '.')
                        return null;
                    else if (!startingPos.HasValue)
                        startingPos = (x, y);
                }
            }
            if (!startingPos.HasValue)
                return false;
            (int x, int y) last = startingPos.Value;
            (int x, int y) current = field.GetPossibleDirections(last.x, last.y).First();
            long pathLength = 1;
            while (current.x != startingPos.Value.x || current.y != startingPos.Value.y)
            {
                List<(int x, int y)> possibles = field.GetPossibleDirections(current.x, current.y);
                List<(int x, int y)> next = possibles.Where(p => p.x != last.x || p.y != last.y).ToList();
                if (next.Count != 1)
                    return false;
                ++pathLength;
                last = current;
                current = next[0];
            }
            return pathLength == requiredPath;
        }
        
        public static async Task Part1(int test = -1)
        {
            Field field = await GetInput(test);
            while (FillInUsingRules(field)) {}

            long cost = CalculateCost(field);
            
            Console.WriteLine($"Part 1: {cost}");
        }

        private class Cost
        {
            private long _cost;
            private Field _field;
            private readonly Lock _lock = new();

            public Cost(Field field, long cost = long.MaxValue)
            {
                _cost = cost;
                _field = field;
            }

            public (long cost, Field field) GetBest()
            {
                lock (_lock)
                {
                    return (_cost, _field);
                }
            }

            public bool IsBetterAndExchange(long cost, Field field)
            {
                Console.WriteLine($"Checking {cost}");
                lock (_lock)
                {
                    if (cost >= _cost)
                        return false;
                    _cost = cost;
                    _field = field;
                    return true;
                }
            }

            public bool IsBetter(long cost)
            {
                lock (_lock)
                {
                    return cost < _cost;
                }
            }
        }

        private static void RepairField(Field field, Cost bestCost, long depth = 0)
        {
            bool changed = true;
            while (changed)
            {
                bool? result = FillInUsingRulesAndCheck(field);
                if (result is null)
                    return;
                changed = result.Value;
            }
            
            long cost = CalculateCost(field);
            if (!bestCost.IsBetter(cost))
                return;
            (int x, int y)? toRepair = field.GetLastPositionToRepair();
            if (!toRepair.HasValue)
            {
                bool? valid = ValidateField(field);
                if (valid is true)
                    bestCost.IsBetterAndExchange(cost, field);
                return;
            }
            if (!ValidatePartialField(field))
                return;
            
            List<char> possibles = GetPossible(field, toRepair.Value.x, toRepair.Value.y);
            if (possibles.Count < 1)
                return;
            Parallel.ForEach(possibles, possible =>
            {
                if (!bestCost.IsBetter(cost))
                    return;
                Field newField = field.Clone();
                newField.Set(toRepair.Value.x, toRepair.Value.y, possible);
                RepairField(newField, bestCost, depth + 1);
            });
        }
        
        
        public static async Task Part2(int test = -1)
        {
            Field field = await GetInput(test);
            Cost bestCost = new(field);
            RepairField(field, bestCost);

            (long cost, Field field) result = bestCost.GetBest();
            
            Console.WriteLine($"Part 2: {result.cost}");
        }
        

        public static async Task Main(string[] args)
        {
            //await TestHelper.Test();
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: -1);
        }
    }
}
