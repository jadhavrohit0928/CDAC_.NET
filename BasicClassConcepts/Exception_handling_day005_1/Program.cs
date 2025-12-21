namespace Exception_handling_day005_1
{
    internal class Program
    {

        static void Main()
        {
            Class1 objXclass = new Class1();
            try
            {
                int x = Convert.ToInt32(Console.ReadLine());
                objXclass.X1 = 1 / x;
                Console.WriteLine(objXclass.X1);
                Console.WriteLine("No Exception");
            }
            catch (FormatException ex)
            {
                try
                {
                    Console.WriteLine("FormateOccured. Enter only number");
                    int x = Convert.ToInt32(Console.ReadLine());
                    objXclass.X1 = 10 / x;
                    Console.WriteLine(objXclass.X1);
                }
                catch
                {
                    Console.WriteLine("Nested Catched");
                }
                //finally
                //{
                //    Console.WriteLine("Nested Finally occured");
                //}
            }
            catch(DivideByZeroException ex) 
            {
                Console.WriteLine("DivideByZeroException");
            }
            catch(NullReferenceException ex)
            {
                Console.WriteLine("NullReferenceException");
            }
            catch(Exception ex)
            {
                Console.WriteLine("Final Exception default.");
            }
            Console.WriteLine();
        }
    }
    public class Class1
    {
        private int x1;
        public int X1

        {
            get { return x1; }  
            set { x1 = value; } 
        }
    }
}