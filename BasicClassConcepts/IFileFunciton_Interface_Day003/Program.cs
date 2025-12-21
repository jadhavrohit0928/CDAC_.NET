namespace Interface_Abstract_Day003
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Class1 obj = new Class1();
            //obj.Display();
            //obj.delete();
            //Console.WriteLine("// method-1  ");
            //Console.WriteLine();

            IDbFunctions oIDb;
            oIDb = obj;
            obj.Insert();
            obj.Update();
            obj.delete();
            Console.WriteLine();

            //Console.WriteLine("// method-2  ");

            IFileFunctions oIFile;
            oIFile = obj;
            oIFile.Open();
            oIFile.Close();
            obj.delete();

            Console.WriteLine(" // Method-3 Implicint ref");
            Console.WriteLine();

            // Method-3 Implicint ref

            ((IFileFunctions)obj).delete();
            ((IDbFunctions)obj).delete();
           
            
            Console.WriteLine("// Method-4 Implicint ref ");

            Console.WriteLine();
            // Method-4 Implicint ref    [ 3 or 4 are both same]
            (obj as IFileFunctions).delete();
            (obj as IDbFunctions).delete();

        }
    }
    public interface IDbFunctions
    {
        void Insert();

        void Update();

        void delete();
    }
    public interface IFileFunctions : IDbFunctions
    {// containing signatures not code interfaces only returns functions and that functions not containing code
        void Close();

        void Open();

        //new void delete(); // inherits and hide the methods here to be not overloaded
        void delete();

    }

    public  class Class1 : IDbFunctions, IFileFunctions
    {
        public void Insert()
        {
            Console.WriteLine("IDbFunctions open ");
        }
        public void Update()
        {
            Console.WriteLine("IDbFunctions close");
        }
        public void delete()
        {
            Console.WriteLine("IDbFunctions Delete");
        }
        public void Display()
        {
            Console.WriteLine("Display");
        }

        // (IFileFunctions) => impliment all code explicitly
        void IFileFunctions.Close()
        {
            Console.WriteLine("IFileFunctions Close");
        }

        void IFileFunctions.Open() 
        {
            Console.WriteLine("IFileFunctions Open");
        }

        void IFileFunctions.delete()
        {
            Console.WriteLine("IFileFunctions Delete");
        }
    }

    // public sealed class Class1 : IDbFunctions, IFileFunctions
    //public class Class2: Class1
    //{
          // class1 could not be inherited by the class2 because class 1 is sealed and 
          // another member class will not access it 
    //}


}
