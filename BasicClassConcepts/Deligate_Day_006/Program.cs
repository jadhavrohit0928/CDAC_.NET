using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
namespace Deligate_Day_006
{
    public delegate int DEllDay5();
    internal class Program
    {
        static void Main()
        {
            //Employee obj = new Employee { Id=1, Name="a", Basic= 20000.00M}; 



        }


        static delegate ObjectofAllOperations(delegate DEllDay5)
            {
                 
            }


}
    class Employee
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public decimal Basic { get; set; }

        



}
    



}
