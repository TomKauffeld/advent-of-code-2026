using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Core
{
    public class EquationSolver
    {
        private readonly List<(Dictionary<string, double> variables, double result)> _equations = [];

        public void AddEquation(Dictionary<string, double> variables, double result)
        {
            _equations.Add((variables, result));
        }

        public Dictionary<string, double> Solve()
        {
            List<string> variables = _equations
                .SelectMany(equation => equation.variables.Keys)
                .Distinct()
                .ToList();
            Matrix matrix = new(variables.Count + 1, _equations.Count);
            for (int row = 0; row < _equations.Count; ++row)
            {
                for (int column = 0; column < variables.Count; ++column)
                {
                    double value = _equations[row].variables.GetValueOrDefault(variables[column], 0);
                    matrix.SetValue(column, row, value);
                }
                matrix.SetValue(variables.Count, row, _equations[row].result);
            }
            Matrix gaussianElimination = matrix.GaussianElimination();
            Dictionary<string, double> result = [];
            for (int row = 0; row < _equations.Count; ++row)
            {
                for (int column = 0; column < variables.Count; ++column)
                {
                    if (Math.Abs(gaussianElimination.GetValue(column, row) - 1) < 0.0001)
                    {
                        result[variables[column]] = gaussianElimination.GetValue(variables.Count, row);
                    }
                }
            }
            
            return result;
        }
    }
}
