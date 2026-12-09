using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Core
{
    public class Field
    {
        private readonly char[] _field;
        public int Width { get; }
        public int Height { get; }

        public Field(char[] field, int width, int height)
        {
            if (width * height != field.Length)
                throw new ArgumentException($"Expected size {Width * Height} but found {field.Length}", nameof(field));
            _field = field;
            Width = width;
            Height = height;
        }

        protected char Get(int index)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _field.Length);
            return _field[index];
        }

        public char Get(int x, int y)
        {
            if (x < 0 || x >= Width)
                return '\0';
            if (y < 0 || y >= Height)
                return '\0';
            return _field[x + y * Width];
        }

        public char Set(int x, int y, char c)
        {
            if (x < 0 || x >= Width)
                return '\0';
            if (y < 0 || y >= Height)
                return '\0';
            _field[x + y * Width] = c;
            return c;
        }

        public Field Clone()
        {
            char[] field = new char[Width * Height];
            for (int i = 0; i < Width * Height; ++i)
                field[i] = _field[i];
            
            return new Field(field, Width, Height);
        }

        public override string ToString()
        {
            List<string> lines = [];
            for (int y = 0; y < Height; ++y)
            {
                string str = string.Join("", _field.Skip(y * Width).Take(Width));
                lines.Add(str);
            }
            return string.Join('\n', lines);
        }
    }
    
    
    public class Field<TCustomData> : Field where TCustomData : struct
    {
        private readonly TCustomData?[] _data;

        public Field(char[] field, int width, int height) : base(field, width, height)
        {
            _data = new TCustomData?[width * height];
        }

        public TCustomData? GetCustomData(int x, int y)
        {
            if (x < 0 || x >= Width)
                return null;
            if (y < 0 || y >= Height)
                return null;
            return _data[x + y * Width];
        }

        public void SetCustomData(int x, int y, TCustomData? value)
        {
            if (x < 0 || x >= Width)
                return;
            if (y < 0 || y >= Height)
                return;
            _data[x + y * Width] = value;
        }

        public new Field<TCustomData> Clone()
        {
            char[] field = new char[Width * Height];
            for (int i = 0; i < Width * Height; ++i)
                field[i] = Get(i);
            
            return new Field<TCustomData>(field, Width, Height);
        }
    }
}
