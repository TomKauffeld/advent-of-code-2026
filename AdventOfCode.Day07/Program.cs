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
            const string target = "X";
            List<PositionRestraint> input = await GetInput2(test);
            
            // Remove not used restraints
            List<string> requiredVariables = [target];
            List<PositionRestraint> todo = [];
            bool added = true;
            while (added && input.Count > 0)
            {
                added = false;
                for (int i = input.Count - 1; i >= 0; --i)
                {
                    switch (input[i])
                    {
                        case ExactPositionRestraint exactPositionRestraint when requiredVariables.Contains(exactPositionRestraint.Name):
                            todo.Add(input[i]);
                            input.RemoveAt(i);
                            break;
                        case OffsetPositionRestraint offsetPositionRestraint when requiredVariables.Contains(offsetPositionRestraint.Name):
                            todo.Add(input[i]);
                            input.RemoveAt(i);
                            if (!requiredVariables.Contains(offsetPositionRestraint.Reference))
                            {
                                requiredVariables.Add(offsetPositionRestraint.Reference);
                                added = true;
                            }
                            break;
                        case OffsetPositionRestraint offsetPositionRestraint when requiredVariables.Contains(offsetPositionRestraint.Reference):
                            todo.Add(input[i]);
                            input.RemoveAt(i);
                            if (!requiredVariables.Contains(offsetPositionRestraint.Name))
                            {
                                requiredVariables.Add(offsetPositionRestraint.Name);
                                added = true;
                            }
                            break;
                        case BetweenPositionRestraint betweenPositionRestraint when 
                            requiredVariables.Contains(betweenPositionRestraint.Name)
                            || requiredVariables.Contains(betweenPositionRestraint.Other1)
                            || requiredVariables.Contains(betweenPositionRestraint.Other2):
                            todo.Add(input[i]);
                            input.RemoveAt(i);
                            if (!requiredVariables.Contains(betweenPositionRestraint.Name))
                            {
                                requiredVariables.Add(betweenPositionRestraint.Name);
                                added = true;
                            }
                            if (!requiredVariables.Contains(betweenPositionRestraint.Other1))
                            {
                                requiredVariables.Add(betweenPositionRestraint.Other1);
                                added = true;
                            }
                            if (!requiredVariables.Contains(betweenPositionRestraint.Other2))
                            {
                                requiredVariables.Add(betweenPositionRestraint.Other2);
                                added = true;
                            }
                            break;
                    }
                }
            }
            
            // Create the equation solvers
            EquationSolver solverX = new();
            EquationSolver solverY = new();
            foreach (PositionRestraint restraint in todo)
            {
                switch (restraint)
                {
                    case ExactPositionRestraint exactPositionRestraint:
                        // Name = position
                        solverX.AddEquation(new Dictionary<string, double>()
                        {
                            {exactPositionRestraint.Name, 1}
                        }, exactPositionRestraint.X);
                        solverY.AddEquation(new Dictionary<string, double>()
                        {
                            {exactPositionRestraint.Name, 1}
                        }, exactPositionRestraint.Y);
                        break;
                    case OffsetPositionRestraint offsetPositionRestraint:
                        // Name = Reference + offset
                        // Name - Reference = offset
                        solverX.AddEquation(new Dictionary<string, double>()
                        {
                            {offsetPositionRestraint.Name, 1},
                            {offsetPositionRestraint.Reference, -1}
                        }, offsetPositionRestraint.OffsetX);
                        solverY.AddEquation(new Dictionary<string, double>()
                        {
                            {offsetPositionRestraint.Name, 1},
                            {offsetPositionRestraint.Reference, -1}
                        }, offsetPositionRestraint.OffsetY);
                        break;
                    case BetweenPositionRestraint betweenPositionRestraint:
                        // Name = (Other1 + Other2) / 2
                        // Name = Other1 * 0.5 + Other2 * 0.5
                        // 0 = Other1 * 0.5 + Other2 * 0.5 - Name
                        solverX.AddEquation(new Dictionary<string, double>()
                        {
                            {betweenPositionRestraint.Name, -1},
                            {betweenPositionRestraint.Other1, 0.5},
                            {betweenPositionRestraint.Other2, 0.5}
                        }, 0);
                        solverY.AddEquation(new Dictionary<string, double>()
                        {
                            {betweenPositionRestraint.Name, -1},
                            {betweenPositionRestraint.Other1, 0.5},
                            {betweenPositionRestraint.Other2, 0.5}
                        }, 0);
                    break;
                }
            }

            Dictionary<string, double> resultX = solverX.Solve();
            Dictionary<string, double> resultY = solverY.Solve();

            double x = resultX["X"];
            double y = resultY["X"];

            Console.WriteLine($"Part 2: {x},{y}");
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
