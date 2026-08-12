using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Practical3_lab
{
    class InvalidAmountException : Exception
    {
        public InvalidAmountException(string message) : base(message) { }
    }

    class InvalidCategoryException: Exception
    {
        public InvalidCategoryException(string message) : base(message) { }
    }


    internal class Program
    {
        static List<double> expenss = new List<double>();
        static void AddExpense(string amountInput, string category)
        {
            double amount;
            bool ok = double.TryParse(amountInput, out amount);
            if(!ok || amount < 0)
            {
                throw new InvalidAmountException("Amount must be Positive Number.");
            }

            string[] allowedCategories = { "food", "transport", "rent" };
            bool validCategory = false;

            foreach(string c in allowedCategories)
            {
                if(c == category.ToLower())
                {
                    validCategory = true;
                    break;
                }
            }

            if(!validCategory)
            {
                throw new InvalidCategoryException("Category must be out off food, transport, rent.");
            }
            expenss.Add(amount);
            Console.WriteLine($"Expenss Added:{amount} ({category})");
        }
        static void Main(string[] args)
        {
            bool runnin = true;

            while (runnin)
            {
                Console.WriteLine("1. Add Expense  2. View Total Expenses  3. Exit");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();
                
                if(choice == "1")
                {
                    Console.Write("Amount : ");
                    string amountInt = Console.ReadLine();
                    Console.WriteLine("food,transport,rent");
                    Console.Write("Category : ");
                    string category = Console.ReadLine();

                    try
                    {
                        AddExpense(amountInt, category);
                    }

                    catch(InvalidAmountException ex)
                    {
                        Console.WriteLine("[Amount Error]"+ ex.Message);
                    }
                    catch(InvalidCategoryException ex)
                    {
                        Console.WriteLine("[Category Error]"+ ex.Message);
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine("[Error]" + ex.Message);
                    }
                }
                else if(choice == "2")
                {
                    double total = 0;
                    foreach(double i in expenss)
                    {
                        total = total + i;
                    }
                    Console.WriteLine("Total Expense : " + total);
                }
                else if(choice == "3")
                {
                    runnin = false;
                }
                else
                {
                    Console.WriteLine("Invalid Input, Please try again.");
                }
            }
        }
    }
}


