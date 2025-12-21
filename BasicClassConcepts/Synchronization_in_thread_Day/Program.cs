namespace Synchronization_in_thread_Day
{
    internal class Program
    {


        static void Main()
        {
            Thread T1 = new Thread(new ThreadStart(FuncLock));
            T1.Start();
            Thread T2 = new Thread(FuncInternalocked);
            T2.Start();
            Thread T3 = new Thread(FuncMonitor);
            T3.Start();

        }
        static int i = 0;
        static object localObject = new object();

        static void FuncLock()
        {
            //i++;
            //Console.WriteLine("First FuncLock " + i);
            //i++;
            //Console.WriteLine("First FuncLock " + i);
            //i++;
            //Console.WriteLine("First FuncLock " + i);
            //i++;
            //Console.WriteLine("First FuncLock " + i);
            //i++;
            //i++;
            //Console.WriteLine("First FuncLock " + i);
            //i++;
            //Console.WriteLine("First FuncLock " + i);
            //i++;
            //Console.WriteLine("First FuncLock " + i);
            //i++;
            //Console.WriteLine("First FuncLock " + i);
            //i++;

            for (int i = 0; i < 50; i++)
            {
                Console.WriteLine("First FuncLock " + i);
            }
        }
        static void FuncMonitor()
        {
            i++;
            Console.WriteLine("First FuncMonitor " + i.ToString());
            i++;
            Console.WriteLine("First FuncMonitor " + i.ToString());
            i++;
            Console.WriteLine("First FuncMonitor " + i.ToString());
            i++;
            Console.WriteLine("First FuncMonitor " + i.ToString());

            i++;
            Console.WriteLine("First FuncMonitor " + i.ToString());
            i++;
            Console.WriteLine("First FuncMonitor " + i.ToString());
            i++;
            Console.WriteLine("First FuncMonitor " + i.ToString());
            i++;
            Console.WriteLine("First FuncMonitor " + i.ToString());
            i++;
        }
        static void FuncInternalocked()
        {
            Interlocked.Add(ref i, 1);
            Console.WriteLine("First FuncInternalocked " + i.ToString());

            Interlocked.Increment(ref i);  // ++i
            Console.WriteLine("First FuncInternalocked " + i.ToString());

            Interlocked.Decrement(ref i); // --i
            Console.WriteLine("First FuncInternalocked " + i.ToString());

            Interlocked.Exchange(ref i, 1); // i = 100
            Console.WriteLine("First FuncInternalocked " + i.ToString());

        }

    }
}




//class Program
//{
//    static int counter = 0;

//    static void Main()
//    {
//        Thread t1 = new Thread(Increment);
//        Thread t2 = new Thread(Increment);
//        t1.Start();
//        t2.Start();
//        t1.Join();
//        t2.Join();
//        Console.WriteLine("Final Counter: " + counter);
//    }

//    static void Increment()
//    {
//        for (int i = 0; i < 1000; i++)
//        {
//            counter++; // shared variable
//        }
//    }
//}


