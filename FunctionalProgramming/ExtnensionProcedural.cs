using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FunctionalProgramming
{
    public static class ExtnensionProcedural
    {
        // Impure Function
        public static IEnumerable<Employee> GetEmployeesWithFirstNameStartsWith(string value)
        {
            // Repository.LoadEmployees(); → External Dependency
            var employees = Repository.LoadEmployees(); 
            foreach (var employee in employees)
            {
                // employee.FirstName.ToLowerInvariant().StartsWith(value.ToLowerInvariant()) → Imperative Code (Focus on "how to achive it")
                if (employee.FirstName.ToLowerInvariant().StartsWith(value.ToLowerInvariant())) 
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesWithFirstNameEndsWith(string value)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.FirstName.ToLowerInvariant().EndsWith(value.ToLowerInvariant()))
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesWithLastNameStartsWith(string value)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.LastName.ToLowerInvariant().StartsWith(value.ToLowerInvariant()))
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesWithDepartmentEqualsTo(string value)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.Department.ToLowerInvariant() == value.ToLowerInvariant())
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesHiredInYear(int year)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.HireDate.Year == year)
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesByGender(string gender)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.Gender.ToLowerInvariant() == gender.ToLowerInvariant())
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesWithHealthInsuranceValueEqualsTo(bool value)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.HasHealthInsurance == value)
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesWithPensionPlanValueEqualsTo(bool value)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.HasPensionPlan == value)
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesWithSalaryEqualsTo(decimal value)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.Salary == value)
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesWithSalaryGreaterThan(decimal value)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.Salary > value)
                {
                    yield return employee;
                }
            }
        }

        public static IEnumerable<Employee> GetEmployeesWithSalaryLessThan(decimal value)
        {
            var employees = Repository.LoadEmployees();
            foreach (var employee in employees)
            {
                if (employee.Salary < value)
                {
                    yield return employee;
                }
            }
        }

        public static void Print(IEnumerable<Employee> employees, string title)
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
