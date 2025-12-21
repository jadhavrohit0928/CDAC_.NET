namespace Array_Task_Day_004
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter the Number of Batches: ");
            int batchCount = int.Parse(Console.ReadLine());
            int[][] marks = new int[batchCount][];
            for(int i = 0; i < batchCount; i++)
            {
                Console.Write($"Enter the Number of Students {i+1}: ");
                int studentCount = int.Parse(Console.ReadLine());

                marks[i] = new int[studentCount];

                for(int j = 0; j < studentCount; j++)
                {
                    Console.Write($"Enter the Marks of Students {j+1} in batch {i + 1}: ");
                    marks[i][j] = int.Parse(Console.ReadLine());

                }
            }


            Console.WriteLine("Display the Marks of Student");
            for (int i = 0; i < batchCount; i++)
            {
                Console.WriteLine($"\nBatch {i+1} marks is: ");

                for (int j = 0; j < marks[i].Length; j++)
                {
                    Console.Write($"\nStudent {j} : {marks[i][j]}");
                }
            }

            
            Console.ReadLine();
        }
    }
    //public class Batches
    //{
    //    public int Student { get; set; }
    //    public int Marks { get; set; }
    //}
}
