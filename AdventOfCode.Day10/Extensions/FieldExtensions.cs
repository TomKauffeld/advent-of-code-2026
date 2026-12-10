using AdventOfCode.Core;

namespace AdventOfCode.Day10.Extensions
{
    public static class FieldExtensions
    {
        extension(Field field)
        {
            public bool CanMoveRight(int x, int y)
            {
                if (x < 0 || x + 1 >= field.Width)
                    return false;
                if (y < 0 || y >= field.Height)
                    return false;
                char c = field.Get(x + 1, y);
                return c is '.' or 'S' or '@';
            }
            
            public bool CanMoveLeft(int x, int y)
            {
                if (x < 1 || x >= field.Width)
                    return false;
                if (y < 0 || y >= field.Height)
                    return false;
                char c = field.Get(x - 1, y);
                return c is '.' or 'S' or '@';
            }
            
            public bool CanMoveUp(int x, int y)
            {
                if (x < 0 || x >= field.Width)
                    return false;
                if (y < 1 || y >= field.Height)
                    return false;
                char c = field.Get(x, y - 1);
                return c is '.' or 'S' or '@';
            }
            
            public bool CanMoveDown(int x, int y)
            {
                if (x < 0 || x >= field.Width)
                    return false;
                if (y < 0 || y + 1 >= field.Height)
                    return false;
                char c = field.Get(x, y + 1);
                return c is '.' or 'S' or '@';
            }
        }
    }
}
