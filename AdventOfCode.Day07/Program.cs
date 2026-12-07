using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AdventOfCode.Core;
using AdventOfCode.Core.Extensions;
using AdventOfCode.Core.Helpers;
using AdventOfCode.Day07.Restraints;

namespace AdventOfCode.Day07
{
    public static partial class Program
    {
        private static async Task<Dictionary<string, List<PositionRestraint>>> GetInput(int test = -1)
        {
            List<string> lines = await InputFileHelper.GetLines(test);
            Dictionary<string, List<PositionRestraint>> restraints = [];
            foreach (string line in lines)
            {
                PositionRestraint? restraint = null;
                if (IsAtRegex.Match(line) is { Success: true } isAtMatch)
                {
                    restraint = new ExactPositionRestraint(
                        name: isAtMatch.Groups["place"].Value,
                        x: int.Parse(isAtMatch.Groups["x"].Value),
                        y: int.Parse(isAtMatch.Groups["y"].Value)
                    );
                }
                else if (IsFromRegex.Match(line) is { Success: true } isFromMatch)
                {
                    restraint = new OffsetPositionRestraint(
                        name: isFromMatch.Groups["place"].Value,
                        reference: isFromMatch.Groups["other"].Value,
                        offsetX: int.Parse(isFromMatch.Groups["x"].Value),
                        offsetY: int.Parse(isFromMatch.Groups["y"].Value)
                    );
                } 
                else if (IsBetweenRegex.Match(line) is { Success: true } isBetweenMatch)
                {
                    restraint = new BetweenPositionRestraint(
                        name: isBetweenMatch.Groups["place"].Value,
                        other1: isBetweenMatch.Groups["other1"].Value,
                        other2: isBetweenMatch.Groups["other2"].Value
                    );
                }
                if (restraint is null)
                    continue;
                if (restraints.TryGetValue(restraint.Name, out List<PositionRestraint>? value))
                    value.Add(restraint);
                else
                    restraints.Add(restraint.Name, [restraint]);
            }
            return restraints;
        }
        
        private static async Task<List<PositionRestraint>> GetInput2(int test = -1)
        {
            List<string> lines = await InputFileHelper.GetLines(test);
            List<PositionRestraint> restraints = [];
            foreach (string line in lines)
            {
                if (IsAtRegex.Match(line) is { Success: true } isAtMatch)
                {
                    ExactPositionRestraint restraint = new(
                        name: isAtMatch.Groups["place"].Value,
                        x: int.Parse(isAtMatch.Groups["x"].Value),
                        y: int.Parse(isAtMatch.Groups["y"].Value)
                    );
                    restraints.Add(restraint);
                }
                else if (IsFromRegex.Match(line) is { Success: true } isFromMatch)
                {
                    OffsetPositionRestraint restraint = new(
                        name: isFromMatch.Groups["place"].Value,
                        reference: isFromMatch.Groups["other"].Value,
                        offsetX: int.Parse(isFromMatch.Groups["x"].Value),
                        offsetY: int.Parse(isFromMatch.Groups["y"].Value)
                    );
                    
                    restraints.Add(restraint);
                } 
                else if (IsBetweenRegex.Match(line) is { Success: true } isBetweenMatch)
                {
                    BetweenPositionRestraint restraint = new(
                        name: isBetweenMatch.Groups["place"].Value,
                        other1: isBetweenMatch.Groups["other1"].Value,
                        other2: isBetweenMatch.Groups["other2"].Value
                    );
                    
                    restraints.Add(restraint);
                }
            }
            return restraints;
        }

        private static (int x, int y) CalculatePosition(string place, ref Dictionary<string, PositionRestraint> restraints)
        {
            int x, y;
            PositionRestraint? restraint = restraints.GetValueOrDefault(place);
            switch (restraint)
            {
                case ExactPositionRestraint exactPositionRestraint:
                    return (exactPositionRestraint.X, exactPositionRestraint.Y);
                case OffsetPositionRestraint offsetPositionRestraint:
                    (int x, int y) other = CalculatePosition(offsetPositionRestraint.Reference, ref restraints);
                    x = other.x + offsetPositionRestraint.OffsetX;
                    y = other.y + offsetPositionRestraint.OffsetY;
                    restraints[place] = new ExactPositionRestraint(
                        name: restraint.Name,
                        x: x,
                        y: y
                    );
                    return (x, y);
                case BetweenPositionRestraint betweenPositionRestraint:
                    (int x, int y) other1 = CalculatePosition(betweenPositionRestraint.Other1, ref restraints);
                    (int x, int y) other2 = CalculatePosition(betweenPositionRestraint.Other2, ref restraints);
                    x = (other1.x + other2.x) / 2;
                    y = (other1.y + other2.y) / 2;
                    restraints[place] = new ExactPositionRestraint(
                        name: restraint.Name,
                        x: x,
                        y: y
                    );
                    return (x, y);
                default:
                    throw new Exception("could not find restraint");
            }
        }
        
        private static Dictionary<string, PositionRestraint> Reduce(Dictionary<string, List<PositionRestraint>> restraints)
        {
            Dictionary<string, PositionRestraint> results = [];

            foreach (KeyValuePair<string, List<PositionRestraint>> pair in restraints)
            {
                foreach (PositionRestraint positionRestraint in pair.Value)
                {
                    if (positionRestraint is BetweenPositionRestraint betweenPositionRestraint)
                    {
                        if (restraints.ContainsKey(betweenPositionRestraint.Other1) && restraints.ContainsKey(betweenPositionRestraint.Other2))
                        {
                            if (!results.TryAdd(pair.Key, positionRestraint))
                                Console.WriteLine($"DUPLICATE: {pair.Key}");
                        }                    
                    }
                    if (positionRestraint is OffsetPositionRestraint offsetPositionRestraint)
                    {
                        if (restraints.ContainsKey(offsetPositionRestraint.Reference))
                        {
                            if (!results.TryAdd(pair.Key, positionRestraint))
                                Console.WriteLine($"DUPLICATE: {pair.Key}");
                        }
                    }
                    if (positionRestraint is ExactPositionRestraint)
                        results[pair.Key] = positionRestraint;
                }
            }

            return results;
        }
        
        
        public static async Task Part1(int test = -1)
        {
            Dictionary<string, List<PositionRestraint>> input = await GetInput(test);
            Dictionary<string, PositionRestraint> restraints = Reduce(input);

            (int x, int y) result = CalculatePosition("SHOVEL", ref restraints);
            
            Console.WriteLine($"Part 1: {result.x},{result.y}");
        }
        
        public static async Task Part2(int test = -1)
        {
            List<PositionRestraint> input = await GetInput2(test);

            Dictionary<string, ExactPositionRestraint> positions = [];
            for (int i = input.Count - 1; i >= 0; --i)
            {
                if (input[i] is ExactPositionRestraint exactPositionRestraint)
                {
                    positions[exactPositionRestraint.Name] = exactPositionRestraint;
                    input.RemoveAt(i);
                }
            }
            bool changed = true;
            while (changed && input.Count > 0)
            {
                changed = false;
                for (int i = input.Count - 1; i >= 0; --i)
                {
                    if (input[i] is OffsetPositionRestraint offsetPositionRestraint)
                    {
                        if (positions.TryGetValue(offsetPositionRestraint.Name, out ExactPositionRestraint? pos1))
                        {
                            positions[offsetPositionRestraint.Reference] = new ExactPositionRestraint(
                                name: offsetPositionRestraint.Reference,
                                x: pos1.X - offsetPositionRestraint.OffsetX,
                                y: pos1.Y - offsetPositionRestraint.OffsetY
                            );
                            input.RemoveAt(i);
                            changed = true;
                        }
                        else if (positions.TryGetValue(offsetPositionRestraint.Reference, out ExactPositionRestraint? pos2))
                        {
                            positions[offsetPositionRestraint.Name] = new ExactPositionRestraint(
                                name: offsetPositionRestraint.Name,
                                x: pos2.X + offsetPositionRestraint.OffsetX,
                                y: pos2.Y + offsetPositionRestraint.OffsetY
                            );
                            input.RemoveAt(i);
                            changed = true;
                        }
                    } 
                    else if (input[i] is BetweenPositionRestraint betweenPositionRestraint)
                    {
                        if (positions.TryGetValue(betweenPositionRestraint.Other1, out ExactPositionRestraint? pos11)
                            && positions.TryGetValue(betweenPositionRestraint.Other2, out ExactPositionRestraint? pos12))
                        {
                            positions[betweenPositionRestraint.Name] = new ExactPositionRestraint(
                                name: betweenPositionRestraint.Name,
                                x: (pos11.X + pos12.X) / 2,
                                y: (pos11.Y + pos12.Y) / 2
                            );
                            input.RemoveAt(i);
                            changed = true;
                        }
                        else if (positions.TryGetValue(betweenPositionRestraint.Name, out ExactPositionRestraint? pos21)
                            && positions.TryGetValue(betweenPositionRestraint.Other2, out ExactPositionRestraint? pos22))
                        {
                            int offsetX = pos22.X - pos21.X;
                            int offsetY = pos22.Y - pos21.Y;
                            positions[betweenPositionRestraint.Other1] = new ExactPositionRestraint(
                                name: betweenPositionRestraint.Other1,
                                x: pos22.X + offsetX * 2,
                                y: pos22.X + offsetY * 2
                            );
                            input.RemoveAt(i);
                            changed = true;
                        }
                        else if (positions.TryGetValue(betweenPositionRestraint.Name, out ExactPositionRestraint? pos31)
                                 && positions.TryGetValue(betweenPositionRestraint.Other1, out ExactPositionRestraint? pos32))
                        {
                            int offsetX = pos32.X - pos31.X;
                            int offsetY = pos32.Y - pos31.Y;
                            positions[betweenPositionRestraint.Other2] = new ExactPositionRestraint(
                                name: betweenPositionRestraint.Other2,
                                x: pos32.X + offsetX * 2,
                                y: pos32.X + offsetY * 2
                            );
                            input.RemoveAt(i);
                            changed = true;
                        }
                    }
                }
            }

            ExactPositionRestraint? position = positions.GetValueOrDefault("X");

            Console.WriteLine($"Part 2: {position}");
        }
        
        public static async Task Main(string[] args)
        {
            //await TestHelper.Test();
            await TestHelper.Main(part: 1, test: -1);
            await TestHelper.Main(part: 2, test: -1);
        }

        [GeneratedRegex("^(?<place>[A-Z]+) is at (?<x>-?[0-9]+),(?<y>-?[0-9]+)$")]
        private static partial Regex IsAtRegex { get; }
        
        [GeneratedRegex("^(?<place>[A-Z]+) is (?<x>[-+]?[0-9]+),(?<y>[-+]?[0-9]+) from (?<other>[A-Z]+)$")]
        private static partial Regex IsFromRegex { get; }
        
        [GeneratedRegex("^(?<place>[A-Z]+) is between (?<other1>[A-Z]+) and (?<other2>[A-Z]+)$")]
        private static partial Regex IsBetweenRegex { get; }
    }
}
