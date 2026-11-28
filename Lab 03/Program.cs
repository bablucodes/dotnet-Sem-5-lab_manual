using System.Globalization;

namespace ExpenseTrackingModule;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("=================================");
        Console.WriteLine("    Expense Tracking Module");
        Console.WriteLine("=================================");
        Console.WriteLine("Name          : Bablu Kumar");
        Console.WriteLine("Enrollment No : 92400103254");
        Console.WriteLine("Class         : 5EC-4");
        Console.WriteLine("Batch         : A");
        Console.WriteLine();

        try
        {
            Console.Write("Enter Expense Name : ");
            string expenseName = ReadRequiredText();

            Console.Write("Enter Expense Category : ");
            string category = ReadRequiredText();

            Console.Write("Enter Expense Amount : ");
            decimal amount = ReadExpenseAmount();

            if (amount <= 0)
            {
                throw new Exception("Expense amount must be greater than zero.");
            }

            Expense expense = new(expenseName, amount, category);
            expense.DisplayExpense();

            Console.WriteLine("\nExpense recorded successfully.");
        }
        catch (FormatException)
        {
            Console.WriteLine("\nError: Please enter a valid numeric amount.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nException: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("\nThank you for using the Expense Tracking Module.");
        }

        Console.WriteLine("\nPress any key to exit...");
        try
        {
            Console.ReadKey();
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("Console input unavailable.");
        }
    }

    private static string ReadRequiredText()
    {
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            throw new InvalidOperationException("Expense name and category cannot be blank.");
        }

        return input.Trim();
    }

    private static decimal ReadExpenseAmount()
    {
        string? input = Console.ReadLine();

        if (!decimal.TryParse(
                input,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount))
        {
            throw new FormatException();
        }

        return amount;
    }
}

internal sealed class Expense
{
    private readonly string expenseName;
    private readonly decimal amount;
    private readonly string category;

    public Expense(string name, decimal amount, string category)
    {
        expenseName = name;
        this.amount = amount;
        this.category = category;
    }

    public void DisplayExpense()
    {
        Console.WriteLine("\n========== Expense Details ==========");
        Console.WriteLine("Expense Name : " + expenseName);
        Console.WriteLine("Category     : " + category);
        Console.WriteLine("Amount       : " +
            amount.ToString("C2", CultureInfo.CurrentCulture));
    }
}
