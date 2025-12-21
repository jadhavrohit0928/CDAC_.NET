

namespace Abstract_Class_As_PVF_Day003
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            subDerAbs2 obj = new subDerAbs2() ;
            obj.Display();
            obj.Show();
            //obj.Method1();
            //obj.Method2();

        }
    }

    public abstract class Abs1
    {
        public void Method1()
        {
            Console.WriteLine("Method 1 Called");
        }
    }
    public abstract class Abs2 : Abs1
    {
        public void Method2()
        {
            Console.WriteLine("Method 1 Called");
        }
        public abstract void Display();
        public abstract void Show();
    }
    public class DerAbs3 : Abs2
    {
        public override void Display()
        {
            Console.WriteLine("DerAbs3 d");
        }

        public override void Show()
        {
            Console.WriteLine("DerAbs3 s");
        }

    }

    // either override if not override then class it self get abstracted
    public class subDerAbs2 : DerAbs3
    {
        public override void Display()
        {
            Console.WriteLine(" subDerAbs2 d");
        }

        public override void Show()
        {
            Console.WriteLine("subDerAbs2 s");
        }
    }
    
    //{
    //    public override void Display()
    //    {
    //        Console.WriteLine("d");
    //    }

    //    public override void Show()
    //    {
    //        Console.WriteLine("s");
    //    }

    }

