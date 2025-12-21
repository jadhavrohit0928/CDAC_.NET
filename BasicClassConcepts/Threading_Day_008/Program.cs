namespace Threading_Day_008
{
    internal class Program
    {
        static void Main0()
        {
            Console.WriteLine("MainThread \n ");
            for (int i = 0; i < 50; i++)
            {
                Console.WriteLine(i + " ");
            }

            Thread t1 = new Thread(new ThreadStart (Func1));
            t1.Start();
            t1.Join();
   
            Thread t2 = new Thread(new ThreadStart(Func2));
            t2.Start();
            t2.Join();
            
        }

        static void Main1()
        {
            Console.WriteLine("MainThread \n ");
            for (int i = 0; i < 50; i++)
            {
                Console.WriteLine(i + " ");
            }

            Thread t1 = new Thread(new ThreadStart(Func1));
            t1.IsBackground = false; //terminates if not complete within a time 
            //t1.Start();
            //t1.Join();
            

            Thread t2 = new Thread(new ThreadStart(Func2));
            t2.IsBackground = false;
            t2.Start();
            //t2.Join();

        }

        static void Main2()
        {
            //Console.WriteLine("MainThread \n ");
            //for (int i = 0; i < 50; i++)
            //{
            //    Console.WriteLine(i + " ");
            //}

            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(Func2);
            
            t1.Priority = ThreadPriority.Highest;
            t2.Priority = ThreadPriority.Lowest;   
            
            //t1.Join();

            
            t2.Start();
            t1.Start();
            //t2.Join();

        }

        // threadstate
        static void Main3()
        {
            //Console.WriteLine("MainThread \n ");
            //for (int i = 0; i < 50; i++)
            //{
            //    Console.WriteLine(i + " ");
            //}

            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(Func2);
            t1.Start();
            if (t1.ThreadState == ThreadState.Unstarted)
               t1.Start();
            //t1.Join();
            t2.Start();         
            //t2.Join();
        }
        static void Main4(Thread thread)
        {
            //Console.WriteLine("MainThread \n ");
            //for (int i = 0; i < 50; i++)
            //{
            //    Console.WriteLine(i + " ");
            //}

            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(Func2);
            //t1.Start();
            if (t1.ThreadState == ThreadState.Unstarted)
                t1.Start();
            
            //t1.Join();
            t2.Start();
            //t2.Join();
            Console.WriteLine("MainThread \n ");
            for (int i = 0; i < 50; i++)
            {
                Console.WriteLine(i + " ");
            }
        }

        static void Main()
        {
            AutoResetEvent wh = new AutoResetEvent(false);
            Thread t1 = new Thread(delegate ()
            {
                
                for (int i = 0; i < 50; i++)
                {
                    Console.WriteLine(i + " ");
                    if (i % 3 == 1)
                   // Console.WriteLine(i + " ");
                    Console.WriteLine("Waiting....");
                    wh.WaitOne();
                }
            });
            t1.Start();

            Thread.Sleep(1000);
            //Console.ReadLine();
            Console.WriteLine("resuming 1....");
            wh.Set();
            Thread.Sleep(1000);
            //Console.ReadLine();
            Console.WriteLine("resuming 1....");
            wh.Set();
            Thread.Sleep(1000);
            //Console.ReadLine();
            Console.WriteLine("resuming 1....");
            wh.Set();
            Thread.Sleep(1000);
            //Console.ReadLine();
            Console.WriteLine("resuming 1....");
            wh.Set();
            Thread.Sleep(1000);
            //Console.ReadLine();
            Console.WriteLine("resuming 1....");
            wh.Set();
            Console.ReadLine();
            
        }
        static void Func1()
        {
            Console.WriteLine("Func1\n");
            for (int i = 0; i < 50; i++) {
                Console.WriteLine(i + " F ");
                Thread.Sleep(1000); 

            }
        }
        static void Func2()
        {
            Console.WriteLine("Func2\n");
            for (int i = 0; i < 50; i++)
            {
                Console.WriteLine(i + " S ");
            }
        }
    }
}
