namespace Anonymous_Methods_Day_006
{
    internal class Program
    {
        static void Main()
        {
            //Action obj = delegate()
            //{
            //    int i = 100;
            //    //DoSomething();

            ////void DoSomething()
            ////{
            //    i++;
            ////}

            //    Console.WriteLine();
            //};

            Func<int,int,int> obj1 = (a, b) => a / b;
            Console.WriteLine(obj1(5, 3));
            Console.WriteLine();
            Func<int, int, int> obj2 = (a, b) => a + b;
            Console.WriteLine(obj2(5, 3));

            Func<string> obj3 = () => DateTime.Now.ToShortTimeString();
            Console.WriteLine(obj3());

            Func<bool> obj4 = (a) =>
            {
                if (a % 2 == 0)
                {
                    Console.WriteLine("True");
                }
                else
                {
                    Console.WriteLine("False");
                }
            };
        //static string GetTime()
        //{
        //    DateTime.Now.ToShortTimeString();

        //}

        static void Div(int a, int b)
            {
                Console.WriteLine("Div: " + a / b);

            }

            static void intDouble(int a)
            {
                Console.WriteLine("double: " );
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
       
    }

    }



   
