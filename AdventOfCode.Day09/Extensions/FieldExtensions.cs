using System.Collections.Generic;
using AdventOfCode.Core;

namespace AdventOfCode.Day09.Extensions
{
    public static class FieldExtensions
    {
        extension(Field field)
        {
            public bool? HasLinkToRight(int x, int y)
            {
                if (x < 0 || x >= field.Width)
                    return false;
                if (y < 0 || y >= field.Height)
                    return false;
                char c = field.Get(x, y);
                return c switch
                {
                    'L' or 'F' or '-' => true,
                    '#' or '|' or '7' or 'J' => false,
                    _ => null
                };
            }
            
            public bool? HasLinkToLeft(int x, int y)
            {
                if (x < 0 || x >= field.Width)
                    return false;
                if (y < 0 || y >= field.Height)
                    return false;
                char c = field.Get(x, y);
                return c switch
                {
                    '7' or 'J' or '-' => true,
                    '#' or '|' or 'F' or 'L' => false,
                    _ => null
                };
            }
            
            public bool? HasLinkToTop(int x, int y)
            {
                if (x < 0 || x >= field.Width)
                    return false;
                if (y < 0 || y >= field.Height)
                    return false;
                char c = field.Get(x, y);
                return c switch
                {
                    'L' or 'J' or '|' => true,
                    '#' or '-' or 'F' or '7' => false,
                    _ => null
                };
            }
            
            public bool? HasLinkToBottom(int x, int y)
            {
                if (x < 0 || x >= field.Width)
                    return false;
                if (y < 0 || y >= field.Height)
                    return false;
                char c = field.Get(x, y);
                return c switch
                {
                    'F' or '7' or '|' => true,
                    '#' or '-' or 'L' or 'J' => false,
                    _ => null
                };
            }

            public (int x, int y)? GetLastPositionToRepair()
            {
                for (int y = field.Height; y >= 0; --y)
                {
                    for (int x = field.Width - 1; x >= 0; --x)
                    {
                        if (field.Get(x, y) is '.')
                            return (x, y);
                    }
                }
                return null;
            }

            public List<(int x, int y)> GetPossibleDirections(int x, int y)
            {
                List<(int x, int y)> directions = [];
                if (field.HasLinkToLeft(x, y) is true)
                    directions.Add((x - 1, y));
                if (field.HasLinkToRight(x, y) is true)
                    directions.Add((x + 1, y));
                if (field.HasLinkToTop(x, y) is true)
                    directions.Add((x, y - 1));
                if (field.HasLinkToBottom(x, y) is true)
                    directions.Add((x, y + 1));
                return directions;
            }
        }
    }
}
