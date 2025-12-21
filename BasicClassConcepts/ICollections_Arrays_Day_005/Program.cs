using System.Collections;
using System.Collections.Generic;
namespace ICollections_Arrays_Day_005
{
    internal class Program
    {
        static void Main()//SortedList
        {
            //Employee obj = new Employee(5,"ddd");


            // Sorted Array list
            //SortedList<int, Employee> Employee = new SortedList<int, Employee>();
            //Employee.Add(1, new Employee (1,"Karam"));
            //Employee.Add(2, new Employee (2,"Dharam" ));
            //Employee.Add(3, new Employee (3, "Param"));

            //foreach (KeyValuePair<int, Employee> item in Employee)
            //{
            //    Console.Write("id: "+item.Key);
            //    Console.WriteLine(" Name: "+item.Value.Name);

            //}

            // Sorted Array list
            SortedList<int, Employee> Employee = new SortedList<int, Employee>();
            Employee.Add(1, new Employee(1, "Karam"));
            Employee.Add(2, new Employee(2, "Dharam"));
            Employee.Add(3, new Employee(3, "Param"));

            foreach (KeyValuePair<int, Employee> item in Employee)
            {
                Console.Write("id: " + item.Key);
                Console.WriteLine(" Name: " + item.Value.Name);
            }

            if (Employee.ContainsKey(1))
            {
                Console.WriteLine("Found");
            }
            else
            {
                Console.WriteLine("!Found");
            }



            if (!Employee.ContainsValue("Dharam"))
            {
                Console.WriteLine("!Found");
            }
            else
            {
                Console.WriteLine("!Found");
            }


            //    Hashtable objHt = new Hashtable();
            //    objHt.Add(1, "Karam");
            //    objHt.Add(3, "Dharam");
            //    objHt.Add(5, "Sharam");
            //    objHt.Add(2, "Aram");
            //    objHt.Add(4, "Garam");
            //    objHt.Add(6, "Laksh");

            //int[] keys = new int[objHt.Count];
            //objHt.Keys.CopyTo(keys, 0);
            //Array.Sort(keys);
            //foreach (DictionaryEntry item in objHt)
            //{
            //   // Console.WriteLine(item.Key + ":"+ item.Value);
            //    //Console.WriteLine();

            //    //Console.WriteLine();
            //    Console.WriteLine(item.Key + ":" + item.Value);
            //}

        }
            //<int, Employee, index> 
        }

        //static void MainSt()
        //{
        //    Stack obj1 = new Stack();
        //    obj1.Push("Karam");
        //    //obj1.Push("Dharam");
        //    //obj1.Push("Viru");

            
        //    Console.WriteLine("Readen:- "+obj1.Peek());
        //    Console.WriteLine("Out:- "+obj1.Pop());
            
        //}

        //static void MainQueue()
        //{
        //    Queue Q = new Queue();
        //    Q.Enqueue("King");
        //    Console.WriteLine("Readen " + Q.Peek());
        //    Console.WriteLine("Out " + Q.Dequeue());
        //}


    
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public Employee(int Id = 0, String Name = "default")
        {
            this.Id = Id;
            this.Name = Name;
        }
    }
}