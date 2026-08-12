using System;
using System.Collections.Generic;

namespace Practical4_lab
{
    class student
    {
        private int Rollno;
        public string Name;

        public student(int Rollno, string Name)
        {
            this.Rollno = Rollno;
            this.Name = Name;
        }
        public void display()
        {
            Console.WriteLine($"Rollno: { Rollno}, Name: { Name}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<student> students = new List<student>();
            int Roll_no = 1;
            bool running = true;

            while (running) {
                Console.WriteLine("1. Admit Student 2. view 3. Exit");
                Console.WriteLine("Enter Choice : ");
                string choice = (Console.ReadLine());
                if (choice == "1")
                {
                    Console.Write("Enter Name : ");
                    string name = Console.ReadLine();
                    student s = new student(Roll_no, name);
                    students.Add(s);
                    Roll_no = Roll_no + 1;
                }
                else if (choice == "2")
                {
                    foreach(student s in students)
                    {
                        s.display();
                    }
                }
                else if(choice == "3")
                {
                    running = false;
                }
                else { 
                    Console.WriteLine("Invalid Choice"); 
                }
            }
            
        }
    }
}