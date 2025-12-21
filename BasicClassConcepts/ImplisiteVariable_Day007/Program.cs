using System;

namespace ImplisiteVariable_Day007
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            Abc a = new Abc();
            a.Display();
        }
        public partial class Abc
        {
            public void Display()
            {
                Console.WriteLine("Partial method called!");
                OnDisplay();
            }
            partial void OnDisplay();  // partial method 

        }
        public partial class Abc
        {
            partial void OnDisplay()
            {
                //Console.WriteLine("onDisplay also called");
            }
        }

        static void Main()
        {
            var obj1 = new { a = 1, b = "aaa", c = 12312.00M };
            var obj2 = new { a = true };
            Console.WriteLine(obj1);
            Console.WriteLine(obj1.a);
            Console.WriteLine(obj1.b);
            Console.WriteLine(obj1.c);
            Console.WriteLine(obj1.GetType());
            Console.WriteLine(obj2.GetType());

        }

    }
}
