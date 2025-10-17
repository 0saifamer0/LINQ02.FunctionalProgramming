using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FunctionalProgramming
{
    public static class ExtensionFunctional02
    {
        // Pure Function
        public static IEnumerable<Employee> Filter(this IEnumerable<Employee> source, Func<Employee, bool> predicate)
        {
            // No External Dependency
            foreach (var employee in source)
            {
                // Declarative Code (Focus on "what to achive")
                if (predicate(employee))
                {
                    yield return employee;
                }
            }
        }

        public static void Print(this IEnumerable<Employee> employees, string title)
        {
            if (employees == null)
                return;
            Console.WriteLine();
            Console.WriteLine("┌───────────────────────────────────────────────────────┐");
            Console.WriteLine($"│   {title.PadRight(52, ' ')}│");
            Console.WriteLine("└───────────────────────────────────────────────────────┘");
            Console.WriteLine();
            foreach (var employee in employees)
                Console.WriteLine(employee);
        }
    }
}
