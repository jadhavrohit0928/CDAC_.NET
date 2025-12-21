
namespace Deligate_Examples_Day_005
{
    public delegate void ClassD();
    public delegate int AddD(int a, int b);
    internal class Program
    {
        //static void Main1()
        //{
        //ClassD obj = new ClassD(Dislay);
        //ClassD obj = new ClassD(Dislay);
        //ClassD obj = Display;
        //obj();
        //obj += Show;
        //obj();
        //Console.WriteLine();
        //obj += Display;
        //obj();
        //obj += Show;
        //obj();
        //Console.WriteLine();
        //obj -= Display;
        //obj();
        //obj -= Show;
        //obj();
        ////obj1();
        //}
        //static void main2()
        //{
        //    ClassD obj = (ClassD)Delegate.Combine(new ClassD(Display), new ClassD(Show), new ClassD(Display));
        //    obj();
        //    //obj = (ClassD)Delegate.Remove(obj, new ClassD(Show));
        //    //obj();
        //    //obj = (ClassD)Delegate.RemoveAll(obj, new ClassD(Display));
        //    //obj();
        //}
        static void Main()
        {
            AddD objAdd = new AddD();
            //AddD objAdd =  delegate ()
            //{
            //    static int Add(int a, int b)
            //    {
            //        return a + b;
            //    }
            //};
            Console.WriteLine(objAdd(10, 20));
        }     
        static void Display()
        {
            Console.WriteLine("Display Deligate");
        }
        static void Show()
        {
            Console.WriteLine("Show Deligate");
        }
        //static int Add(int a, int b)
        //{
        //    return a + b;
        //}
    }
}
