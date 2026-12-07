using System;
using System.Threading.Tasks;

namespace AdventOfCode.Core
{
    public class Matrix
    {
        public const double Tolerance = 1e-9;
        public int Columns { get; private init; }
        public int Rows { get; private init; }
        
        private readonly double[] _values;
        
        public Matrix(int columns, int rows)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
            Columns = columns;
            Rows = rows;
            _values = new double[columns * rows];
        }

        public double GetValue(int column, int row)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(column);
            ArgumentOutOfRangeException.ThrowIfNegative(row);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, Columns);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, Rows);
            return _values[column + row * Columns];
        }

        public void SetValue(int column, int row, double value)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(column);
            ArgumentOutOfRangeException.ThrowIfNegative(row);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, Columns);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, Rows);
            _values[column + row * Columns] = value;
        }

        public void SwapPositions(int column1, int row1, int column2, int row2)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(column1);
            ArgumentOutOfRangeException.ThrowIfNegative(row1);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column1, Columns);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row1, Rows);
            ArgumentOutOfRangeException.ThrowIfNegative(column2);
            ArgumentOutOfRangeException.ThrowIfNegative(row2);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column2, Columns);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row2, Rows);
            if (column1 == column2 && row1 == row2)
                return;
            (
                _values[column1 + row1 * Columns],
                _values[column2 + row2 * Columns]
            ) = (
                _values[column2 + row2 * Columns],
                _values[column1 + row1 * Columns]
            );
        }

        public Matrix Clone()
        {
            Matrix result = new(Columns, Rows);
            Array.Copy(_values, result._values, _values.Length);
            return result;
        }
        
        public Matrix GaussianElimination()
        {
            Matrix result = Clone();

            int pivotRow = 0;
            for (int column = 0; column < Columns && pivotRow < Rows; ++column)
            {
                int bestRow = pivotRow;
                for (int row = pivotRow + 1; row < Rows; ++row)
                    if (Math.Abs(result.GetValue(column, row)) > Math.Abs(result.GetValue(column, bestRow)))
                        bestRow = row;

                double pivot = result.GetValue(column, bestRow);
                if (pivot == 0)
                    continue;

                if (bestRow != pivotRow)
                {
                    for (int swapColumn = 0; swapColumn < Columns; ++swapColumn)
                    {
                        result.SwapPositions(swapColumn, pivotRow, swapColumn, bestRow);
                    }
                }

                result.SetValue(column, pivotRow, 1);
                for (int j = column + 1; j < Columns; ++j)
                    result.SetValue(j, pivotRow, result.GetValue(j, pivotRow) / pivot);

                for (int row = 0; row < Rows; ++row)
                {
                    if (row == pivotRow)
                        continue;

                    double factor = result.GetValue(column, row);
                    result.SetValue(column, row, 0);
                    for (int j = column + 1; j < Columns; ++j)
                    {
                        double value = result.GetValue(j, row) - factor * result.GetValue(j, pivotRow);
                        result.SetValue(j, row, value);
                    }
                }

                ++pivotRow;
            }

            return result;
        }
        
        public static Matrix Multiply(Matrix a, Matrix b)
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(a.Columns, b.Rows);
            Matrix result = new(b.Columns, a.Rows);
            Parallel.For(0, result.Rows * result.Columns, i =>
            {
                int row = i / result.Columns;
                int column = i % result.Columns;
                double sum = 0;
                for (int j = 0; j < a.Columns; ++j)
                    sum += a.GetValue(j, row) * b.GetValue(column, j);
                result.SetValue(column, row, sum);
            });
            return result;
        }
        

        public static Matrix operator *(Matrix a, Matrix b)
        {
            return Multiply(a, b);
        }
    }
}
