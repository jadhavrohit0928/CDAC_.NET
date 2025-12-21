namespace OverloadHidingDerived
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseClass obj;
            obj = new BaseClass();

            obj.Display2();
            obj.Display3();

            Console.WriteLine();
            obj = new DerivedClass();
            obj.Display2();
            obj.Display3();

            Console.WriteLine();
            obj = new subDerivedClass();
            obj.Display2();
            obj.Display3();

            Console.WriteLine();
            obj = new subSubDerivedClass();
            obj.Display2();
            obj.Display3();



        }
    }
    public class BaseClass
    {
        public void Display1()
        {
            Console.WriteLine("Display base 1!");
        }
        public void Display2()
        {
            Console.WriteLine("Display base 2!");
        }
        // virtual
        public virtual void Display3()
        {
            Console.WriteLine("Display base 3!");
        }
    }
    // the momemt you declare obj that only call baseclss in early binding
    // derived called bacause it chackes what you calling by that obj 1st check what i am pointing to the obj or memory {virtual methods are slower than non virtual methods}
    //   ex. baseclas obj = new baseclass();     and obj = new derivedclass();

    // virtual method gives more flexibility if you dont want go non-virtual methods
    // virtual on top (in baseclass) => override (in derivedclass)=> override (in derivedclass) =>override (in derivedclass) =>>tilll  n number of subderived
    // to stop virtuality mark it as sealed method  (sealed override method1())   by default non virtual after the sealed
    // sealed is compulsarily attached with orride 
    public class DerivedClass : BaseClass
    {
        // hidding
        public new void Display2()
        {
            Console.WriteLine("Display derived 2!");
        }

        override
        public void Display3()
        {
            Console.WriteLine("Display derived 3!");
        }

    }

    public class subDerivedClass : DerivedClass
    {
        override 
        public
            sealed 
            void Display3()
        {
            Console.WriteLine("Display subderived 3!");
        }
    }

    public class subSubDerivedClass : subDerivedClass
    {
        public void Display2()
        {
            Console.WriteLine("Display subsubderived 2!");
        }

        // override
        public new void Display3()
        {
            Console.WriteLine("Display subsubderived 3!");
        }

    }


}

