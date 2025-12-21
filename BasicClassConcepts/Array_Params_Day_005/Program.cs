using System.Diagnostics.CodeAnalysis;

namespace Array_Params_Day_005
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("first add: "+ Add(10, 20));
            Console.WriteLine("second add: " + Add(10, 20, 30, 40, 50));
        }
        static int Add(params int[] arr)
        {
            int Sum = 0;

            foreach (int item in arr)
            {
                Sum += item;
            }
            return Sum;
        }
    }
    
}
