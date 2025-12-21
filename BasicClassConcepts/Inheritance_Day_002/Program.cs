namespace AccessSpecified_Day_002
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseClass obj = new BaseClass();
            TestAccessSpec_Library_Dependecies_Day002.BaseClass obj1 = new TestAccessSpec_Library_Dependecies_Day002.BaseClass();
        }
    }

    public class BaseClass
    {

        int i;

        public int PUBLIC;
        private int PRIVATE;
        protected int PROTECTED;
        internal int INTERNAL;
        protected internal int PI;
        private protected int PP;

    }

    public class DerivedClass: TestAccessSpec_Library_Dependecies_Day002.BaseClass 
    {
        // private access member not in derived class
        void doNothing()
        {
            this.doNothing();
        }

    }
}
