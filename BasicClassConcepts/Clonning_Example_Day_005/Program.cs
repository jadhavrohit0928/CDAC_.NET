namespace Clonning_Example_Day_005
{
    internal class Program
    {
        static void Main()
        {
            Employee e1 = new Employee
            {\\
                Id = 1,
                Name = "Karam",
                EmpAddress = new Address { City = "Pune" }
            };

            Employee e2 = (Employee)e1.Clone(); // copy of e1

            e2.Name = "Dharam";
            e2.EmpAddress.City = "Mumbai"; // change city in copied object

            Console.WriteLine("Original Employee: " + e1.Name + " " + e1.EmpAddress.City);
            Console.WriteLine("Cloned Employee: " + e2.Name + " " + e2.EmpAddress.City);
        }
    }


    class Address
    {
        public string? City { get; set; }
    }

    class Employee : ICloneable
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public Address? EmpAddress { get; set; }

        // Shallow copy
        public object Clone()
        {
            return this.MemberwiseClone();  // built-in shallow copy
        }
    }
}

