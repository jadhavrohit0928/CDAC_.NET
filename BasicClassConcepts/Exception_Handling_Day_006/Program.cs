namespace Exception_Handling_Day_006
{
    internal class Program
    {
                static void Main(string[] args)
                {
                    //Console.WriteLine("Employee Net Salary.");
                    try
                    {
                        Company objCmp = new Company();
                     objCmp.Name = null;
                        objCmp.EmpNo = -123;
                        objCmp.Basic = -45000.45M;
                        objCmp.DeptNo = -2;
                        objCmp.GetNetSalary();
                    }
                    catch (TryException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
            class TryException : ApplicationException
            {
                public TryException(string message) : base(message)
                {

       }
    }
    public class Company
    {
        private string name;
        public string Name
        {
            set
            {
                if (value == null)
                {
                    //throw new TryException("Enter the valid name");
                }
                else
                {
                    name = value;
                }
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
                if (value > 0)
                {
                   empNo = value;
                }
                else
                {
                    //TryException objapp = new TryException("Inavalid Emp No");
                    //Console.WriteLine("Invalid User.");
                    //throw objapp;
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
                    //throw new TryException("Salary is bellow Expectations.");
                }
                else
                {
                    basic = value;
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
                    //throw new TryException("Invalid Department No."); 
                }
            }
            get
           {
                return deptNo;
            }
        }


        public decimal GetNetSalary()
        {
            if (Basic < 0)
            {
                throw new TryException("Enter salary cant be in negative");
            }
            else
            {
                decimal deduction = 18 / 100M;
                // return basic * 0.18M;
                return basic * deduction;
            }
        }
    }
}

//        static void Main1()
//        {
//            try
//            {
//                Class1 objA = new Class1();
//                //objA = null;
//                int x = Convert.ToInt32(Console.ReadLine());
//                objA.A1 = 100 / x;
//                Console.WriteLine(objA.A1);
//                Console.WriteLine("NoExpectations");
//            }
//            catch
//            {
//                Console.WriteLine("Expectation occurs");
//            }
//            Console.WriteLine("code after try");
//        }

//        static void Main2()
//        {
//            try
//            {
//                Class1 objA = new Class1();
//                //objA = null;
//                int x = Convert.ToInt32(Console.ReadLine());
//                objA.A1 = 100 / x;
//                Console.WriteLine(objA.A1);
//                Console.WriteLine("NoExpectations");
//            }
//            catch(DivideByZeroException)
//            {
//                Console.WriteLine("DivideByZeroException");
//            }
//            catch (NullReferenceException)
//            {
//                Console.WriteLine("NullReferenceException");
//            }
//            catch (FormatException)
//            {
//                Console.WriteLine("FormatException");
//            }
//            Console.WriteLine("code after try");
//        }

//        static void Main()
//        {
//            Class1 objC = new Class1(); 
//            try
//            {
//                int x = Convert.ToInt32(Console.ReadLine());
//                objC.A1 = 2 * x;
//                Console.WriteLine(objC.A1);
//            }
//            catch
//            {

//            }
//        }

//    }
//    public class Class1
//    {
//        private int a1;
//        public int A1
//        {
//            get { return a1; }
//            set { a1 = value; }
//        }
//    }
//}