namespace AdventOfCode.Core.Extensions
{
    public static class ArrayExtensions
    {
        public static (int x, int y) GetIndexOf<TValue>(this TValue[,] array, TValue value) 
        {
            int width = array.GetLength(0);
            int height = array.GetLength(1);
            for (int x = 0; x < width; ++x)
            {
                for (int y = 0; y < height; ++y)
                {
                    if (array[x, y]!.Equals(value))
                    {
                        return (x, y);
                    }
                }
            }
            return (-1, -1);
        }
    }
}
