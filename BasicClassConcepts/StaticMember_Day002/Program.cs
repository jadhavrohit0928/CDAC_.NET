namespace StaticMember_Day002
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Class1 obj = new Class1();
            obj.i = 5;
            ////obj.sI = 6;
            //obj.Display1();

            Class1.si = 1234;
            Class1.sDisplay();
            Class1.sProp1 = 10;

            //obj.sDisplay();
        }
    }
    public class Class1
    {

        public int i;
        public static int si;

        public void Display1()
        {
            Console.WriteLine(i);
            Console.WriteLine(si);
            Console.WriteLine("Display");
        }

        public static void sDisplay()
        {
            //Console.WriteLine(i);
            Console.WriteLine(si);
            Console.WriteLine("Display");
        }
        private static int sprop1;
        public static int sProp1
        {
            set
            {
                if (value <= 100)
                    sprop1 = value;
                else
                    Console.WriteLine("invalid value");
            }
            get
            {
                return sprop1;
            }
        }

        public Class1()
        {
            Console.WriteLine("cons");
        }
        static Class1()
        {
            Console.WriteLine("static cons");
            si = 333;
            sProp1 = 12;
        }
    }
}
