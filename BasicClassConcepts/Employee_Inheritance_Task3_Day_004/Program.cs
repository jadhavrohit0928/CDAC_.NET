using EmployeeNetSalary_D001;
using System.Runtime.CompilerServices;

namespace EmployeeNetSalary_D001
{
    internal class Company
    {
        static void Main()
        {
            //Console.WriteLine("Employee Information.");

            Manager obj = new Manager("Engineer","sahil",50.00M,100);
            obj.Display();
            Console.WriteLine();

            //Employee obj2 = new Employee();
            //obj2.Display();
            //Console.WriteLine();

            //Employee obj3 = new Employee("Amol");
            //obj3.Display();
            //Console.WriteLine();

            //Employee obj4 = new Employee();
            //obj4.Display();
            //Console.WriteLine();

            //Console.WriteLine(obj1.EmpNo);
            //Console.WriteLine(obj2.EmpNo);
            //Console.WriteLine(obj3.EmpNo);

            //Console.WriteLine();
            //Console.WriteLine(obj3.EmpNo);
            //Console.WriteLine(obj2.EmpNo);
            //Console.WriteLine(obj1.EmpNo);




        }
    }
    public interface IDbFunction
    {
        void Insert();
        void Update();
        void Delete();

    }

     public abstract class Employee:IDbFunction
    {
        private string? name;

        private static int empgen = 0;
        private  int empNo ;
        private short deptNo;
        protected decimal basic;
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

        public decimal Basic { get; set; }
  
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
        abstract public decimal GetNetSalary();
       


        public Employee(string Name = "Null", decimal Basic = 0, short DeptNo = 0)
        {

            this.Name = Name;
            EmpNo = ++empgen;
            this.Basic = Basic;
            this.DeptNo = DeptNo;
        }
        public virtual void Insert()
        {
            Console.WriteLine("Display Employee: Deleted");
        }
        public virtual void Update()
        {
            Console.WriteLine("Display Employee: Deleted");
        }
        public virtual void Delete()
        {
            Console.WriteLine("Display Employee: Deleted");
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

    // Manager : Employee
     public  class Manager : Employee, IDbFunction
    {
        private string? designation;
        public string? Designation;

        public Manager(string designation="NUll", string name ="Null", decimal basic = 0, short deptNo = 0) : base(name, basic, deptNo)
        {
            if (designation == null)
            {
                Console.WriteLine("No designation Return!");
            }
            else
            this.Designation = designation;
        }
        //void IDbFunction.Insert()
        //{
        //    Console.WriteLine("Display Manager: Deleted");
        //}
        //void IDbFunction.Update()
        //{
        //    Console.WriteLine("Display Manager: Deleted");
        //}
        //void IDbFunction.Delete()
        //{
        //    Console.WriteLine("Display Manager: Deleted");
        //}

        public override void Insert()
        {
            Console.WriteLine("Display Employee: Deleted");
        }
        public override void Update()
        {
            Console.WriteLine("Display Employee: Deleted");
        }
        public override void Delete()
        {
            Console.WriteLine("Display Employee: Deleted");
        }
        public override decimal GetNetSalary()
        {
            //decimal deduction = 18 / 100M;
             return Basic * 0.18M;
            //return deduction;
        }
          

    }

    public class GeneralManager : Manager, IDbFunction
    {

        public string? Perks;
        public GeneralManager(string perks, string designation, string name, decimal basic, short deptNo) : base(designation, name, basic, deptNo)
        {
            this.Perks = perks;
            
        }
        //void IDbFunction.Insert()
        //{
        //    Console.WriteLine("Display GeneralManager: Deleted");
        //}
        //void IDbFunction.Update()
        //{
        //    Console.WriteLine("Display GeneralManager: Deleted");
        //}
        //void IDbFunction.Delete()
        //{
        //    Console.WriteLine("Display GeneralManager: Deleted");
        //}
        public override void Insert()
        {
            Console.WriteLine("Display Employee: Deleted");
        }
        public override void Update()
        {
            Console.WriteLine("Display Employee: Deleted");
        }
        public override void Delete()
        {
            Console.WriteLine("Display Employee: Deleted");
        }
        public override decimal GetNetSalary()
        {
            //decimal deduction = 18 / 100M;
            return Basic * 0.18M;
            //return deduction;
        }
    }


    }
    public class CEO : Employee, IDbFunction
    {
        

        public CEO(string name = "Null", decimal basic = 0, short deptNo = 0) : base(name, basic, deptNo)
        {

            
        }
    public override void Insert()
    {
        Console.WriteLine("Display CEO: Deleted");
    }
    public override void Update()
    {
        Console.WriteLine("Display CEO: Deleted");
    }
    public override void Delete()
    {
        Console.WriteLine("Display CEO: Deleted");
    }
    override sealed public decimal GetNetSalary()
    { 
        //decimal deduction = 18 / 100M;
        return Basic * 0.18M;
        //return deduction;
    }
}




