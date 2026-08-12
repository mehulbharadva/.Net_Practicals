//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Practical2
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//        }
//    }
//}

using System;
using System.Collections.Generic;

namespace Practical5_lab
{
    interface IPayable
    {
        double CalculateSalary();
    }

    class Employee : IPayable
    {
        public string Name;

        public Employee(string name)
        {
            Name = name;
        }

        public virtual double CalculateSalary()
        {
            return 0;
        }
    }

    class FullTimeEmployee : Employee
    {
        public double MonthlySalary;

        public FullTimeEmployee(string name, double monthlySalary) : base(name)
        {
            MonthlySalary = monthlySalary;
        }
        public override double CalculateSalary()
        {
            return MonthlySalary;
        }
    }
    class PartTimeEmployee : Employee
    {
        public double HourlyRate;
        public int HoursWorked;

        public PartTimeEmployee(string name, double hourlyRate, int hoursWorked) : base(name)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        public override double CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            employees.Add(new FullTimeEmployee("Mehul", 50000));
            employees.Add(new PartTimeEmployee("Amit", 500, 80));
            foreach (Employee e in employees)
            {
                Console.WriteLine(e.Name + " - Salary: " + e.CalculateSalary());
            }
        }
    }
}
