using System.Globalization;

namespace Lab_02;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("=================================================");
        Console.WriteLine("          Employee Payroll System");
        Console.WriteLine("=================================================");
        Console.WriteLine("Name          : Bablu Kumar");
        Console.WriteLine("Enrollment No : 92400103254");
        Console.WriteLine("Class         : 5EC-4");
        Console.WriteLine("Batch         : A");
        Console.WriteLine();

        Console.WriteLine("Select Employee Category");
        Console.WriteLine("1. Permanent Employee");
        Console.WriteLine("2. Contract Employee");

        int choice = ReadChoice();
        Employee employee = choice == 1
            ? new PermanentEmployee()
            : new ContractEmployee();

        employee.EnterDetails();
        employee.DisplayDetails();
        employee.CalculateSalary();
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

internal interface IPayroll
{
    decimal CalculateSalary();
}

internal abstract class Employee : IPayroll
{
    public int EmployeeId { get; private set; }
    public string EmployeeName { get; private set; } = string.Empty;
    public decimal BasicSalary { get; private set; }

    public virtual void EnterDetails()
    {
        EmployeeId = ReadPositiveInt("Employee ID");
        EmployeeName = ReadRequiredText("Employee Name");
        BasicSalary = ReadNonNegativeDecimal("Basic Salary");
    }

    public virtual void DisplayDetails()
    {
        Console.WriteLine("\n---------- Employee Information ----------");
        Console.WriteLine($"Employee ID   : {EmployeeId}");
        Console.WriteLine($"Employee Name : {EmployeeName}");
        Console.WriteLine($"Basic Salary  : {FormatAmount(BasicSalary)}");
    }

    public abstract decimal CalculateSalary();

    protected static decimal ReadNonNegativeDecimal(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (decimal.TryParse(
                    Console.ReadLine(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal value) &&
                value >= 0)
            {
                return value;
            }

            Console.WriteLine($"Enter a valid non-negative {label.ToLowerInvariant()}.");
        }
    }

    protected static int ReadPositiveInt(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }

            Console.WriteLine($"Enter a positive whole number for {label.ToLowerInvariant()}.");
        }
    }

    protected static string ReadRequiredText(string label)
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

    protected static string FormatAmount(decimal amount)
    {
        return amount.ToString("C2", CultureInfo.CurrentCulture);
    }

    protected static void PrintAmount(string label, decimal amount)
    {
        Console.WriteLine($"{label,-18}: {FormatAmount(amount)}");
    }
}

internal sealed class PermanentEmployee : Employee
{
    public override decimal CalculateSalary()
    {
        decimal hra = BasicSalary * 0.20m;
        decimal da = BasicSalary * 0.10m;
        decimal pf = BasicSalary * 0.12m;
        decimal netSalary = BasicSalary + hra + da - pf;

        Console.WriteLine("\n---------- Payroll Details ----------");
        Console.WriteLine("Employee Type   : Permanent");
        PrintAmount("HRA (20%)", hra);
        PrintAmount("DA (10%)", da);
        PrintAmount("PF (12%)", pf);
        PrintAmount("Net Salary", netSalary);

        return netSalary;
    }
}

internal sealed class ContractEmployee : Employee
{
    private int WorkingDays { get; set; }

    public override void EnterDetails()
    {
        base.EnterDetails();
        WorkingDays = ReadPositiveInt("Working Days");
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine($"Working Days  : {WorkingDays}");
    }

    public override decimal CalculateSalary()
    {
        decimal dailyAllowance = 500m;
        decimal grossSalary = BasicSalary + (WorkingDays * dailyAllowance);
        decimal netSalary = grossSalary;

        Console.WriteLine("\n---------- Payroll Details ----------");
        Console.WriteLine("Employee Type   : Contract");
        PrintAmount("Daily Allowance", dailyAllowance);
        PrintAmount("Allowance Total", WorkingDays * dailyAllowance);
        PrintAmount("Net Salary", netSalary);

        return netSalary;
    }
}
