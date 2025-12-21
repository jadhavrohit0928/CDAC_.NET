using System.Runtime.CompilerServices;

namespace EmployeeNetSalary_D001
{
    internal class Company
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Employee Information.");

            Employee obj1 = new Employee("Amol", 12465M, 10);
            obj1.Display();

            Console.WriteLine();

            Employee obj2 = new Employee("Amol", 12365M);
            obj2.Display();
            Console.WriteLine();

            //Employee obj3 = new Employee("Amol");
            //obj3.Display();
            //Console.WriteLine();

            //Employee obj4 = new Employee();
            //obj4.Display();
            //Console.WriteLine();

            //Console.WriteLine(obj1.EmpNo);
            //Console.WriteLine(obj2.EmpNo);
            //Console.WriteLine(obj3.EmpNo);

            Console.WriteLine();
            //Console.WriteLine(obj3.EmpNo);
            //Console.WriteLine(obj2.EmpNo);
            //Console.WriteLine(obj1.EmpNo);
            



        }
    }

    public class Employee
    {
        private string name;
        private static int empNo = 0;
        private decimal basic;
        private short deptNo;
        public string Name
        {
            set
            {
                if (value != null && value == "")
                    Console.WriteLine("Not name please provide name!");
                else
                    name = value;
            }
            get
            {
                return name;
            }
        }

        public int EmpNo { get; }  // it only increament automatically when new onject is create and initiallize 

        public decimal Basic
        {
            set
            {
                if (value <= 500000.00M || value >= 10000.00M)
                {
                    basic = value;
                }
                else
                {
                    Console.WriteLine("Salary is Higher than Expectations.");
                }
            }
            get
            {
                return basic;
            }
        }
        public short DeptNo
        {
            set
            {
                if (value > 0)
                {
                    deptNo = value;
                }
                else
                {
                    Console.WriteLine("Invalid Department No.");
                }
            }
            get
            {
                return deptNo;
            }
        }
        public decimal GetNetSalary()
        {
            decimal deduction = 18 / 100M;
            // return basic * 0.18M;
            return basic * deduction;
        }
        
        
        //public Employee()
        //{
        //    name = "null";
        //    basic = 0;
        //    deptNo = 0;
        //    EmpNo = ++empNo;
        //}
        //public Employee(string name)
        //{
        //    this.name = name;
        //    EmpNo = ++empNo;
        //}
        public Employee(string name, decimal basic)
        {
            this.Name = name;    // this.property = value  this.Name=name;
            EmpNo = ++empNo;
            this.Basic = basic;
        }
        public Employee(string name, decimal basic, short deptNo)
        {

            this.Name = name;
            EmpNo = ++empNo;
            this.Basic = basic;
            this.DeptNo = deptNo;
        }

        public void Display()
            {
                Console.WriteLine("Name is: " + Name);
                Console.WriteLine("EmpNo is: " + EmpNo);
                Console.WriteLine("Basic is: " + Basic);
                Console.WriteLine("Deprt is: " + DeptNo);
                Console.WriteLine("NetSalary is: " + GetNetSalary());
            }
        }
    }

