using System.Runtime.CompilerServices;

namespace EventHandling_For_employee_Day_006
{
    internal class Program
    {
            static void Main(string[] args)
            {
                //Console.WriteLine("Employee Net Salary.");
               
                Company objCmp = new Company();
                objCmp.Invalido += objCmp_Invalido;
                objCmp.Name = null;
                objCmp.EmpNo = 123;
                objCmp.Basic = -45000.45M;
                objCmp.DeptNo = -2;
                //objCmp.GetNetSalary();
            } 
            private static void objCmp_Invalido()
            {
            Console.WriteLine("Event Occured here objCmp_Invalido");
            }
    }

        public delegate void InvalidEventCanBeOccure();
        public class Company
        {
        public event InvalidEventCanBeOccure Invalido;
            private string name;
            public string Name
            {
                set
                {
                    if (value == null)
                    {
                    //throw new TryException("Enter the valid name");
                        if (Invalido != null)
                            Invalido();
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
                        if (Invalido != null)
                            Invalido();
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
                    if (value <= 500000.00M || value >= 10000.00M)
                    {
                    //throw new TryException("Salary is bellow Expectations.");
                    if (Invalido != null)
                        Invalido();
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
                    if (Invalido != null)
                        Invalido();
                }
                }
                get
                {
                    return deptNo;
                }
            }


        //public decimal GetNetSalary()
        //{
        //    if (Basic < 0)
        //    {
        //        //throw new TryException("Enter salary cant be in negative");
        //        if (Invalido != null)
        //            Invalido();
        //    }
        
        //    else
        //    {
        //        decimal deduction = 18 / 100M;
        //        // return basic * 0.18M;
        //        return basic * deduction;
        //    }
        //}
        }
    }
