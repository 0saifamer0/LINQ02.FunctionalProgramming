namespace FunctionalProgramming
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //RunExtensionProcedural();

            //RunExtensionFunctional01();

            //RunExtensionFunctional02();

            Console.ReadKey();
        }

        static void RunExtensionProcedural()
        {
            var q1 = ExtnensionProcedural.GetEmployeesWithFirstNameStartsWith("ma");
            ExtnensionProcedural.Print(q1, "Employees with first name starts with 'ma'");

            var q2 = ExtnensionProcedural.GetEmployeesWithLastNameStartsWith("ju");
            ExtnensionProcedural.Print(q2, "Employees with last name starts with 'ju'");

            var q3 = ExtnensionProcedural.GetEmployeesWithDepartmentEqualsTo("hr");
            ExtnensionProcedural.Print(q3, "Employees in 'HR' department");

            var q4 = ExtnensionProcedural.GetEmployeesByGender("female");
            ExtnensionProcedural.Print(q4, "Female employees");

            var q5 = ExtnensionProcedural.GetEmployeesHiredInYear(2018);
            ExtnensionProcedural.Print(q5, "Employees hired in '2018'");

            var q6 = ExtnensionProcedural.GetEmployeesWithPensionPlanValueEqualsTo(true);
            ExtnensionProcedural.Print(q6, "Employees with Pension Plan");

            var q7 = ExtnensionProcedural.GetEmployeesWithHealthInsuranceValueEqualsTo(false);
            ExtnensionProcedural.Print(q7, "Employees without Health insurance");

            var q8 = ExtnensionProcedural.GetEmployeesWithSalaryEqualsTo(103200);
            ExtnensionProcedural.Print(q8, "Employees with Salary = $103200");

            var q9 = ExtnensionProcedural.GetEmployeesWithSalaryGreaterThan(107000);
            ExtnensionProcedural.Print(q9, "Employees with Salary > $107000");

            var q10 = ExtnensionProcedural.GetEmployeesWithSalaryLessThan(107000);
            ExtnensionProcedural.Print(q10, "Employees with Salary < $107000");
        }

        static void RunExtensionFunctional01()
        {
            var employeeList = Repository.LoadEmployees();

            // Call Filter() and Print() as static methods in static class
            var q1 = ExtensionFunctional01.Filter(employeeList, e => e.FirstName.ToLowerInvariant().StartsWith("ma"));
            ExtnensionProcedural.Print(q1, "Employees with first name starts with 'ma'");

            var q2 = ExtensionFunctional01.Filter(employeeList, e => e.LastName.ToLowerInvariant().StartsWith("ju"));
            ExtnensionProcedural.Print(q2, "Employees with last name starts with 'ju'");

            var q3 = ExtensionFunctional01.Filter(employeeList, e => e.Department.ToLowerInvariant() == "hr");
            ExtnensionProcedural.Print(q3, "Employees in 'HR' department");

            var q4 = ExtensionFunctional01.Filter(employeeList, e => e.Gender.ToLowerInvariant() == "female");
            ExtnensionProcedural.Print(q4, "Female employees");

            var q5 = ExtensionFunctional01.Filter(employeeList, e => e.HireDate.Year == 2018);
            ExtnensionProcedural.Print(q5, "Employees hired in '2018'");

            var q6 = ExtensionFunctional01.Filter(employeeList, e => e.HasPensionPlan);
            ExtnensionProcedural.Print(q6, "Employees with Pension Plan");

            var q7 = ExtensionFunctional01.Filter(employeeList, e => !e.HasHealthInsurance);
            ExtnensionProcedural.Print(q7, "Employees without Health insurance");

            var q8 = ExtensionFunctional01.Filter(employeeList, e => e.Salary == 103200);
            ExtnensionProcedural.Print(q8, "Employees with Salary = $103200");

            var q9 = ExtensionFunctional01.Filter(employeeList, e => e.Salary > 107000);
            ExtnensionProcedural.Print(q9, "Employees with Salary > $107000");

            var q10 = ExtensionFunctional01.Filter(employeeList, e => e.Salary < 107000);
            ExtnensionProcedural.Print(q10, "Employees with Salary < $107000");

            var q11 = ExtensionFunctional01.Filter(employeeList, e => e.Salary < 107000 && e.Gender == "female");
            ExtnensionProcedural.Print(q11, "Employees with Salary < $107000 and Gender is female");
        }

        static void RunExtensionFunctional02()
        {
            var employeeList = Repository.LoadEmployees();

            // Call Filter() and Print() as extension methods
            var q1 = employeeList.Filter(e => e.FirstName.ToLowerInvariant().StartsWith("ma"));
            q1.Print("Employees with first name starts with 'ma'");

            var q2 = employeeList.Filter(e => e.LastName.ToLowerInvariant().StartsWith("ju"));
            q2.Print("Employees with last name starts with 'ju'");

            var q3 = employeeList.Filter(e => e.Department.ToLowerInvariant() == "hr");
            q3.Print("Employees in 'HR' department");

            var q4 = employeeList.Filter(e => e.Gender.ToLowerInvariant() == "female");
            q3.Print("Female employees");

            var q5 = employeeList.Filter(e => e.HireDate.Year == 2018);
            q5.Print("Employees hired in '2018'");

            var q6 = employeeList.Filter(e => e.HasPensionPlan);
            q6.Print("Employees with Pension Plan");

            var q7 = employeeList.Filter(e => !e.HasHealthInsurance);
            q7.Print("Employees without Health insurance");

            var q8 = employeeList.Filter(e => e.Salary == 103200);
            q8.Print("Employees with Salary = $103200");

            var q9 = employeeList.Filter(e => e.Salary > 107000);
            q9.Print("Employees with Salary > $107000");

            var q10 = employeeList.Filter(e => e.Salary < 107000);
            q10.Print("Employees with Salary < $107000");

            var q11 = employeeList.Filter(e => e.Salary < 107000 && e.Gender == "female");
            q11.Print("Employees with Salary < $107000 and Gender is female");
        }
    }
}
