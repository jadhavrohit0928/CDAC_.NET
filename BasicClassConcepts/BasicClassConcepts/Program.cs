// using System;
namespace BasicClassConcepts
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            Console.WriteLine("Hello, World!");    // console is actually a class which has system namespace
            System.Console.WriteLine("HW!");     // System is a namespace => console (class name){class dependencies} gives all static members of that class

            Class1 obj;
            obj = new Class1();

            Class1 obj2 = new Class1();
            obj2.display();
            obj.display();
            // if it has static method you can call it as directly, but if you don't then create reference obj of the perticular method class whcih you want to call 
            
        }

        static void Main(string[] args)
        {

            Class1 obj2 = new Class1();
            obj2.Display("Rohit");


            Class1 obj3 = new Class1();
   




            // position parameters depends on position
            Console.WriteLine(obj3.add());
            Console.WriteLine(obj3.add(10));
            Console.WriteLine(obj3.add(10,20));
            Console.WriteLine(obj3.add(10, 20, 30));

            // name parameters depends on name much better than position parameter
            Console.WriteLine(obj3.add(a:20,c:50));
            Console.WriteLine(obj3.add(c:10));

        }
    }
    public class Class1
    {
        public void display()
        {
            Console.WriteLine("Display Called!");
        }
        public void Display(string s)   // function overloadding with same name with diferent parametres
        {
            Console.WriteLine("S "+ s);
        }

       public int add(int a = 0, int b = 0, int c =0)
        {
            return a + b + c;
        }

        



    }
}



namespace n2
{
    public class Class1 { }
    public class Class2 { }
    namespace n1                                  // nested namespace in the namespace 
        {

    }
}
namespace Payroll
{
    public class Employee1 { } 
    public class Employee2 { }
}
namespace CricketTeam
{
    public class Baller { }
    public class Batter { }
}