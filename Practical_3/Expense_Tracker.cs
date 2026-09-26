using System;
using System.Collections.Generic;

class Expense
{
    public string Description { get; set; }
    public double Amount { get; set; }

    public Expense(string description, double amount)
    {
        Description = description;
        Amount = amount;
    }
}

class ExpenseTracker
{
    static List<Expense> expenses = new List<Expense>();

    // Feature 1: Add Expense
    static void AddExpense()
    {
        try
        {
            Console.Write("Enter expense description: ");
            string description = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(description))
                throw new Exception("Description cannot be empty.");

            Console.Write("Enter amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (amount <= 0)
                throw new Exception("Amount must be greater than 0.");

            expenses.Add(new Expense(description, amount));

            Console.WriteLine("Expense added successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid amount.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Feature 2: View All Expenses
    static void ViewExpenses()
    {
        try
        {
            if (expenses.Count == 0)
                throw new Exception("No expenses found.");

            Console.WriteLine("\n----- All Expenses -----");

            for (int i = 0; i < expenses.Count; i++)
            {
                Console.WriteLine(
                    (i + 1) + ". " +
                    expenses[i].Description +
                    " - ₹" + expenses[i].Amount);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Feature 3: Calculate Total Expense
    static void CalculateTotal()
    {
        try
        {
            if (expenses.Count == 0)
                throw new Exception("No expenses available.");

            double total = 0;

            foreach (Expense e in expenses)
            {
                total += e.Amount;
            }

            Console.WriteLine("Total Expense = ₹" + total);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Feature 4: Search Expense
    static void SearchExpense()
    {
        try
        {
            Console.Write("Enter description to search: ");
            string search = Console.ReadLine();

            bool found = false;

            foreach (Expense e in expenses)
            {
                if (e.Description.ToLower().Contains(search.ToLower()))
                {
                    Console.WriteLine(
                        "Found: " + e.Description +
                        " - ₹" + e.Amount);

                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("Expense not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Feature 5: Delete Expense
    static void DeleteExpense()
    {
        try
        {
            if (expenses.Count == 0)
                throw new Exception("No expenses available.");

            ViewExpenses();

            Console.Write("Enter expense number to delete: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number < 1 || number > expenses.Count)
                throw new Exception("Invalid expense number.");

            expenses.RemoveAt(number - 1);

            Console.WriteLine("Expense deleted successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Enter a valid number.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Main Method
    static void Main()
    {
        int choice = 0;

        do
        {
            Console.WriteLine("\n==============================");
            Console.WriteLine("       EXPENSE TRACKER");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View All Expenses");
            Console.WriteLine("3. Calculate Total Expense");
            Console.WriteLine("4. Search Expense");
            Console.WriteLine("5. Delete Expense");
            Console.WriteLine("6. Exit");
            Console.WriteLine("==============================");

            try
            {
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddExpense();
                        break;

                    case 2:
                        ViewExpenses();
                        break;

                    case 3:
                        CalculateTotal();
                        break;

                    case 4:
                        SearchExpense();
                        break;

                    case 5:
                        DeleteExpense();
                        break;

                    case 6:
                        Console.WriteLine("Thank you for using Expense Tracker!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }

        } while (choice != 6);
    }
}