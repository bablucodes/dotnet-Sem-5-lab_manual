using System.Globalization;

namespace NetTechnologiesLabExperiment1;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("       Employee Bonus Management System");
        Console.WriteLine("==============================================");
        Console.WriteLine("Name          : Bablu kumar");
        Console.WriteLine("Enrollment No : 92400103254");

        string studentClass = ReadRequiredText("Class");
        string batch = ReadRequiredText("Batch");
        Console.WriteLine($"Class         : {studentClass}");
        Console.WriteLine($"Batch         : {batch}");
        Console.WriteLine();

        Console.WriteLine("Select Employee Category");
        Console.WriteLine("1. Permanent Employee");
        Console.WriteLine("2. Contract Employee");

        int choice = ReadChoice();
        Employee employee = choice switch
        {
            1 => new PermanentEmployee(),
            2 => new ContractEmployee(),
            _ => throw new InvalidOperationException("The selected employee category is not supported.")
        };

        employee.GetDetails();
        employee.ShowDetails();
        ((IBonus)employee).CalculateBonus();
    }

    private static string ReadRequiredText(string label)
    {
        while (true)
        {
            Console.Write($"{label} (enter manually): ");
            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine($"{label} cannot be blank.");
        }
    }

    private static int ReadChoice()
    {
        while (true)
        {
            Console.Write("Enter your choice: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice is 1 or 2)
            {
                return choice;
            }

            Console.WriteLine("Please enter 1 or 2.");
        }
    }
}

internal interface IBonus
{
    void CalculateBonus();
}

internal abstract class Employee
{
    public int EmployeeId { get; private set; }
    public string EmployeeName { get; private set; } = string.Empty;
    public decimal BasicSalary { get; private set; }

    protected Employee()
    {
        Console.WriteLine("\nEnter Employee Details");
    }

    public void GetDetails()
    {
        EmployeeId = ReadEmployeeId();
        EmployeeName = ReadRequiredText("Employee name");
        BasicSalary = ReadBasicSalary();
    }

    public void ShowDetails()
    {
        Console.WriteLine("\n------ Employee Information ------");
        Console.WriteLine($"Employee ID   : {EmployeeId}");
        Console.WriteLine($"Employee Name : {EmployeeName}");
        Console.WriteLine($"Basic Salary  : {BasicSalary.ToString("C2", CultureInfo.CurrentCulture)}");
    }

    protected void ShowAmount(string label, decimal amount)
    {
        Console.WriteLine($"{label,-20}: {amount.ToString("C2", CultureInfo.CurrentCulture)}");
    }

    private static int ReadEmployeeId()
    {
        while (true)
        {
            Console.Write("Employee ID: ");
            if (int.TryParse(Console.ReadLine(), out int employeeId) && employeeId > 0)
            {
                return employeeId;
            }

            Console.WriteLine("Enter a positive whole number for the employee ID.");
        }
    }

    private static string ReadRequiredText(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine($"{label} cannot be blank.");
        }
    }

    private static decimal ReadBasicSalary()
    {
        while (true)
        {
            Console.Write("Basic salary: ");
            if (decimal.TryParse(
                    Console.ReadLine(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal salary) &&
                salary >= 0)
            {
                return salary;
            }

            Console.WriteLine("Enter a valid non-negative salary.");
        }
    }
}

internal sealed class PermanentEmployee : Employee, IBonus
{
    public void CalculateBonus()
    {
        decimal performanceBonus = BasicSalary * 0.25m;
        decimal festivalBonus = BasicSalary * 0.15m;
        decimal travelAllowance = BasicSalary * 0.10m;
        decimal tax = BasicSalary * 0.05m;
        decimal finalSalary = BasicSalary + performanceBonus + festivalBonus + travelAllowance - tax;

        Console.WriteLine("\nEmployee Type      : Permanent");
        ShowAmount("Performance Bonus", performanceBonus);
        ShowAmount("Festival Bonus", festivalBonus);
        ShowAmount("Travel Allowance", travelAllowance);
        ShowAmount("Tax Deduction", tax);
        ShowAmount("Final Salary", finalSalary);
    }
}

internal sealed class ContractEmployee : Employee, IBonus
{
    public void CalculateBonus()
    {
        decimal incentive = BasicSalary * 0.10m;
        decimal finalSalary = BasicSalary + incentive;

        Console.WriteLine("\nEmployee Type      : Contract");
        ShowAmount("Incentive", incentive);
        ShowAmount("Final Salary", finalSalary);
    }
}
