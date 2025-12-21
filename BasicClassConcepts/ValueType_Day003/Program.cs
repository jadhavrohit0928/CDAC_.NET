namespace ValueType_Day003
{
    internal class Program
    {
        static void Main()
        {

            //Class1 o1 = new Class1();
            //Class1 o2 = new Class1();
            // For Value type
            //o1.i = 100;
            //o2.i = 200;
            //o1 = o2;
            //o2.i = 300;



            // for reference type
            int o1, o2;
            o1 = 100;
            o2= 200;
            o1 = o2;
            o2 = 300;

            Console.WriteLine("Reference Type");
            Console.WriteLine();
            Console.WriteLine(o1);
            Console.WriteLine(o2);
            Console.WriteLine();
            Console.WriteLine("Value Type");
            Console.WriteLine();
            //Console.WriteLine(o1.i);
            //Console.WriteLine(o2.i);


        }
    }
    //public class Class1
    //{
    //    //public int i;
    //}

}
