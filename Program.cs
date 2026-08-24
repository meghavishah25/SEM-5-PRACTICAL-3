// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

namespace Practical_ExpenseTracking
{
    /// <summary>
    /// Expense class stores expense details and provides methods
    /// to add and display expense information.
    /// </summary>
    class Expense
    {
        public int ExpenseId;
        public string Category;
        public double Amount;
        public string PaymentMode;
        public string ExpenseDate;

        /// <summary>
        /// Accepts expense details from the user.
        /// </summary>
        public void AddExpense()
        {
            Console.Write("Enter Expense ID: ");
            ExpenseId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Category: ");
            Category = Console.ReadLine();

            Console.Write("Enter Amount: ");
            Amount = Convert.ToDouble(Console.ReadLine());

            if (Amount <= 0)
            {
                throw new Exception("Negative or Zero Expense cannot be added.");
            }

            Console.Write("Enter Payment Mode: ");
            PaymentMode = Console.ReadLine();

            Console.Write("Enter Expense Date: ");
            ExpenseDate = Console.ReadLine();
        }

        /// <summary>
        /// Displays expense details.
        /// </summary>
        public void DisplayExpense()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Expense ID      : " + ExpenseId);
            Console.WriteLine("Category        : " + Category);
            Console.WriteLine("Amount          : " + Amount);
            Console.WriteLine("Payment Mode    : " + PaymentMode);
            Console.WriteLine("Expense Date    : " + ExpenseDate);
        }
    }

    /// <summary>
    /// Program class is the entry point of the application.
    /// It demonstrates expense management using List collection.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Main method provides menu-driven expense tracking operations.
        /// </summary>
        static void Main(string[] args)
        {
            List<Expense> expenses = new List<Expense>();
            int choice;

            do
            {
                Console.WriteLine("\n===== Expense Tracking Module =====");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. View All Expenses");
                Console.WriteLine("3. View Total Expense");
                Console.WriteLine("4. Exit");

                Console.Write("Enter Choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        try
                        {
                            Expense e = new Expense();
                            e.AddExpense();
                            expenses.Add(e);

                            Console.WriteLine("Expense Added Successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error : " + ex.Message);
                        }
                        break;

                    case 2:
                        if (expenses.Count == 0)
                        {
                            Console.WriteLine("No Expenses Found.");
                        }
                        else
                        {
                            foreach (Expense e in expenses)
                            {
                                e.DisplayExpense();
                            }
                        }
                        break;

                    case 3:
                        double total = 0;

                        foreach (Expense e in expenses)
                        {
                            total += e.Amount;
                        }

                        Console.WriteLine("Total Expense = " + total);
                        break;

                    case 4:
                        Console.WriteLine("Thank You!");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice.");
                        break;
                }

            } while (choice != 4);

            Console.ReadKey();
        }
    }
}