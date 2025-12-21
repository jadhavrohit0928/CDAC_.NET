using System.ComponentModel.DataAnnotations;

namespace Array_Employee_Task2_Day_004
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("-----------------Enter The Details of Employee--------------- ");
            Console.WriteLine("Enter the No of Employee: ");
            int EmployeeCount = int.Parse(Console.ReadLine());
            Employee[] Employee = new Employee[EmployeeCount];
            for (int i = 0; i < EmployeeCount; i++)
            {

                Console.Write($"Enter the EmployeeID of Employee {i + 1}: ");
                int EmployeeID = int.Parse(Console.ReadLine());

                Console.Write($"Enter the Name of Employee {i + 1}: ");
                string Name = Console.ReadLine();

                Console.Write($"Enter the Salary of Employee {i + 1}: ");
                decimal Salary = decimal.Parse(Console.ReadLine());

                Employee[i] = new Employee(EmployeeID, Name, Salary);
            }
            


            // Employee Highest Salary
            Employee HighestSalary = Employee[0];
            foreach (var emp in Employee)
            {
                if (emp.Salary > HighestSalary.Salary)
                {
                    HighestSalary = emp;
                }
            }
            Console.WriteLine("\nEmployee With Highest Salary: ");
            HighestSalary.Display1();

            // Search Employee By id

            Console.WriteLine("\nWrite EmployeeID :");
            int searchID = int.Parse(Console.ReadLine());

            bool found = false;

            foreach (var emp in Employee)
            {
                if (emp.EmployeeID == searchID)
                {
                    Console.WriteLine("\n Employee Found :");
                    emp.Display1();
                }
            }
            if (!found)
            {
                Console.WriteLine($" {Employee} Employee Not Found");
            }

        }
        public class Employee
        {

            public int EmployeeID { get; set; }
            public string? Name { get; set; }
            //public string? Gender { get; set; }

            //public int Age { get; set; }

            public decimal Salary { get; set; }

            //public string? Department { get; set; }

            public Employee(int EmployeeID, string Name, decimal Salary)
            {
                this.EmployeeID = EmployeeID;
                this.Name = Name;
                this.Salary = Salary;
            }
            public void Display1()
            {
                Console.WriteLine($"EmployeeID: {EmployeeID}, Name: {Name}, Salary: {Salary}");
            }
            //public void Display2()
            //{
            //    Console.WriteLine($"{Salary}");
            //}
            //public void Display3()
            //{
            //    Console.WriteLine($"{EmployeeID}");
            //}
        }
    }
}


            
        