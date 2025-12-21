namespace Extension_Method_Day_007
{
    internal class Program
    {
        static void Main(string[] args)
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
    }
}
