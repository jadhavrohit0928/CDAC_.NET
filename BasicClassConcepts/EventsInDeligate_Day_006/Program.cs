using System.Security.Cryptography;

namespace EventsInDeligate_Day_006
{
    internal class Program
    {
        
        static void Main()
        {
            InvalidEvent objEvent = new InvalidEvent();
            //objEvent.Invalid1 += objEvent_Invalid1;
            objEvent.Invalid1 += Handler2;
            objEvent.A1 = 99;
        }
        private static void objEvent_Invalid1()
        {
            Console.WriteLine("event handler here");
        }
        private static void Handler2()
        {
            Console.WriteLine("envent handler here ALSO");
        }
    }
    public delegate void DeliForEvent();
    public class InvalidEvent
    {
        public event DeliForEvent Invalid1;

        private int a1;
        public int A1
        {
            get { return a1; }
            set 
            { 
                if(value < 100)
                a1 = value;
                else
                {
                    // Raising event here
                    if (Invalid1 != null)
                        Invalid1();
                }
            }
        }

    }
    
}
