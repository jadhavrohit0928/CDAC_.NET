namespace Array_Task_Day004
{
    internal class Program
    {
        //    static void Main()
        //    {
        //        int[][][] baches = new int[5][][];
        //        baches[0][5] = new int[5];
        //        baches[1][5] = new int[5];
        //        baches[2][6] = new int[6];
        //        baches[3][4] = new int[4];
        //        baches[4][5] = new int[5];



        //    }
        //}
        static void Main()
        {
            Employee[] arr = new Employee[4];
            arr[0] = new Employee();
            arr[1] = new Employee();
            arr[2] = new Employee();
            arr[3] = new Employee();
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = new Employee();
            }
            arr[0].EmpNo = int.Parse(Console.ReadLine());
            arr[0].Name = Console.ReadLine();
            foreach (Employee item in arr)
            {
                //item = new Employee();  //error 
                //item.Name = Console.ReadLine(); //allowed
                Console.WriteLine(item.Name);
            }

        }
    }
    public class Employee
    {
        public int EmpNo { get; set; }
        public string? Name { get; set; }

    }
}

  

