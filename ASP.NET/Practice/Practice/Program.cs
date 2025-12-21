/*
namespace Practice
{
    internal class Program
    {

        interface A
        {
             void Display()
            {
                Console.WriteLine("call by C I am A");
            }
        }

        interface B
        {
             void Display()
            {
                Console.WriteLine("call by C I am B");
            }
        }

        class C : A, B
        {
            override
            public void A.Display()
            {
                A.Display(this);
            }
            
        }
            static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            C c = new C();  
             c.Display();


        }
    }
}
*/

/*
namespace Practice1
{
    internal class Program1
    {
        public class Demo
        {
            private int x;
            private int y;

            public Demo(int x, int y)
            {
                this.x = x;
                this.y = y;
            }

            public void setX(int x)
            {
                this.x = x;
            }
            public int getX() { return x; }

            public void setX()
            {
                this.y = y;
            }
            public int getY() { return y; }
            
            public int add()
            {
                return x + y;
            }

            public int sub()
            {
                return x - y;
            }
            
        }
        static void Main()
        {
            Demo d = new Demo(5,6);
            int b = d.add();
            Console.WriteLine(b);
        }
    }
}
*/

/*
namespace Practice2
{
    internal class Program2
    {
        static void Main()
        {
            Product pro = new Product();

            try
            {
                Console.WriteLine("Enter the  price: ");
                string? priceint = Console.ReadLine();

                if (!decimal.TryParse(priceint, out decimal price))
                {
                    Console.WriteLine("Invalid price format.");
                    return;
                } 

                Console.WriteLine("Enter the name: ");
                string? namein = Console.ReadLine();
                if(!string.IsNullOrEmpty(namein))
                {
                    Console.WriteLine("Invalid price format.");
                    return;
                }
                pro.Name = namein;
                pro.Price = price;

                Console.WriteLine($"Name is : {pro.Name} Price is : {pro.Price}");
            }
            catch(Exception ex)
            {
               Console.WriteLine(ex.Message);   
            }

           
        }

        public class Product
        {
            private decimal price;
            public decimal Price
            {
               
                set
                {
                    if(value<0)
                    {
                        Console.WriteLine("Price is Not valid");
                    }
                    else
                    {
                        this.price = value;
                    }
                }
                get
                {
                    return this.price;
                }

            }
            private string? name;
            public string? Name
            {
                set
                {
                    if(value == null)
                    {
                        Console.WriteLine("Name cannot be null");
                    }
                    else
                    {
                        this.name = value;
                    }
                }
                get
                {
                    return this.name;
                }
            }


        }
    }
}
*/

namespace Practice2
{
    internal class Program2
    {
        static void Main()
        {
        }
    }
}