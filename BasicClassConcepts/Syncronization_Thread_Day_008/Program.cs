namespace Syncronization_Thread_Day_008
{
    internal class Program
    {
        static Lock lockObject = new Lock();
        static int i = 0;
        static void Main()
        {
            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(Func2);
            Thread t3 = new Thread(Func3);
            Thread t4 = new Thread(Func4);
            Thread t5 = new Thread(Func5);
            t1.Start();
            t2.Start();
            t3.Start();
            t4.Start();
            t5.Start();
        }

        static void Func1()
        {
            using (lockObject.EnterScope())
            {
                Console.WriteLine("1st occurs");

                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
            }
        }
        static void Func2()
        {
            using (lockObject.EnterScope())
            {
                Console.WriteLine("2nd occurs");

                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
            }
        }
        static void Func3()
        {
            lock (lockObject)
            {
                Console.WriteLine("3rd occurs");

                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
            }
        }
        static void Func4()
        {
            lockObject.Enter();
            {
                Console.WriteLine("4th occurs");

                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                lockObject.Exit();
            }
            else
            {
                Console.WriteLine("$th not accept");
            }
        }
        static void Func5()
        {
            if (lockObject.TryEnter())
            {
                Console.WriteLine("5th occurs");

                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;
                Console.WriteLine("First Lock " + i);
                i++;

                lockObject.Exit();
            }
            else
            {
                Console.WriteLine("Not used 5th Function");
            }
        }
    }
}
