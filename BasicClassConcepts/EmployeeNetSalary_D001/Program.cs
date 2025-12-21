namespace EmployeeNetSalary_D001
{
    internal class Employee
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Employee Net Salary.");

            Company obj1 = new Company();

            Console.WriteLine(obj1.Name = "Rama");
            Console.WriteLine(obj1.EmpNo = 15);

            Console.WriteLine(obj1.Basic = 45000.45M);
            Console.WriteLine(obj1.DeptNo = 2);

            Console.WriteLine(obj1.GetNetSalary());



        }
    }

    public class Company
    {
        private string name;
        public string Name
        {
            set 
            {
                name = value;
            }
            get
            {
                return name;
            }
        }

        private int empNo;
        public int EmpNo
        {
            set
            {
                if(value>0)
                {
                    empNo = value;
                }
                else
                {
                    Console.WriteLine("Invalid User.");
                }
            }
            get
            {
                return empNo;
            }
        }
        
        private decimal basic;
        public decimal Basic
        {
            set
            {
                if (value <= 500000.00M || value >= 10000.00M )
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


        private short deptNo;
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
            decimal deduction = 18/100M;
            // return basic * 0.18M;
            return basic * deduction;
        }
    }
}
