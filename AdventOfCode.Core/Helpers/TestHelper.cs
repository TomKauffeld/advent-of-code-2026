using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace AdventOfCode.Core.Helpers
{
    public static class TestHelper
    {
        public static Task Test(int test = -1)
        {
            if (test < 0)
            {
                IReadOnlyCollection<int> result = InputFileHelper.GetTestFiles();
                if (result.Count > 0)
                    test = result.Max();
            }
            return test >= 0 ? Main(test: test) : Main();
        }
        
        public static async Task Main(int part = -1, int test = -1)
        {
            List<Type> types = Assembly
                .GetEntryAssembly()
                ?.GetTypes()
                .Where(t => t.IsClass)
                .ToList() ?? [];
            MethodInfo? method1 = null;
            MethodInfo? method2 = null;
            if (types.Count > 0)
            {
                foreach (Type type in types)
                {
                    method1 ??= type.GetMethod("Part1", BindingFlags.Public | BindingFlags.Static, [typeof(int)]);
                    method2 ??= type.GetMethod("Part2", BindingFlags.Public | BindingFlags.Static, [typeof(int)]);
                    if (method1 is not null && method2 is not null)
                        break;
                }
            }
            object? result = null;
            switch (part)
            {
                case 1 when method1 is not null:
                    result = method1.Invoke(null, [test]);
                    break;
                case 2 when method2 is not null:
                case -1 when method2 is not null:
                    result = method2.Invoke(null, [test]);
                    break;
                case -1 when method1 is not null:
                    result = method1.Invoke(null, [test]);
                    break;
            }
            if (result is Task task)
                await task;
        }
    }
}
