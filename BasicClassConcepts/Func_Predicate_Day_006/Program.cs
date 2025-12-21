using System.Xml.Serialization;

namespace Func_Predicate_Day_006
{
    internal class Program
    {
        // Func
        static void Main1()
        {

            Func<string> obj1 = GetTime;
            Console.WriteLine(obj1());
            Console.WriteLine();
            Func<int, int, int> obj2 = Div;
            Console.WriteLine(obj2(5, 3));
            Console.WriteLine();
            Employee sal = new Employee { Id = 1, Name = "A", Basic = 25000.00M };
            Console.WriteLine();
            Predicate<Employee> obj3 = ISSalary;
            Console.WriteLine(obj3(sal));

            Console.WriteLine();
            Func<int, int> obj4 = intDouble;
            Console.WriteLine(obj4(5));
        }
        static void Main()
        {
            Action DateTimeo = GetTime;
            DateTimeo();

            Action<int, int, int> Divop = Div;
            Divop(5,3);

            Action<int,int,int> indoub = intDouble;
            indoub();
        }
        //static string GetTime()
        //{
        //    return
        //        DateTime.Now.ToShortTimeString();
        //}

        //static int Div(int a, int b)
        //{
        //    return a / b;

        //}

        //static int intDouble(int a)
        //{
        //    return a * 2;
        //}

        //static bool ISSalary(Employee obj)
        //{
        //    if (obj.Basic > 1000)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        // action
        static void GetTime()
        {
            Console.WriteLine(DateTime.Now.ToShortTimeString());
            
        }

        static void Div(int a, int b)
        {
            Console.WriteLine("Div: "+ a/b);

        }

        static void intDouble(int a)
        {
            Console.WriteLine("double: "+);
        }

        static void ISSalary(Employee obj)
        {
            if (obj.Basic > 1000)
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }
        }
    }
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Basic { get; set; }

        //public Employee(int Id, string? Name, decimal Basic)
        //{
        //    this.Id = Id;
        //    this.Name = Name;
        //    this.Basic = Basic;
        //}



    }
}



