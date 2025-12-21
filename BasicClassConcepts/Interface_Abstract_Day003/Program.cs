namespace Interface_Abstract_Day003
{
    internal class IDbfunctions
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Class1 obj = new Class1();
            obj.Display();
            Console.WriteLine("// method-1  ");
            // method 1 -directly  only faster when you have display the code of base class
            obj.insert();
            obj.delete();
            obj.update();


            Console.WriteLine("// method-2  ");
            // method-2     faster when only the needed data want to be printed or executed
            Class1 oIDb;
            oIDb = obj; // IDb pointing tho the object of[new class()]
            oIDb.insert();
            obj.delete();
            obj.update();

            Console.WriteLine(" // Method-3 Implicint ref");

            // Method-3 Implicit ref

            ((Class1)obj).delete();
            Console.WriteLine("// Method-4 Implicint ref ");

            // Method-4 Implicint ref    [ 3 or 4 are both same]
           (obj as Class1).delete();

        }
    }
    public interface IDnFunctions
    {
        void delete();

        void insert();

        void update();
    }
    public class Class1: IDnFunctions
    {
        public void delete()
        {
            Console.WriteLine("Delete");
        }
        public void insert()
        {
            Console.WriteLine("insert");
        }
        public void update()
        {
            Console.WriteLine("update");
        }
        public void Display()
        {
            Console.WriteLine("Display");
        }

    }
}
