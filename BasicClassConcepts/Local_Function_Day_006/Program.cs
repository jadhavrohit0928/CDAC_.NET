namespace Local_Function_Day_006
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LocalFunc obj = new LocalFunc();
            obj.Display();
            Console.WriteLine();
        }
        class LocalFunc
        {
            public void Display()
            {
                int i = 100;
                DoSomething();

                void DoSomething()
                {
                    i++;
                }
            }
            // overloading not works here
            //public Employee(int Id, string Name, decimal Basic)
            //{
            //    this.Id = Id;
            //    this.Name = Name;
            //    this.Basic = Basic;
            //}
        }
        
    }

}
