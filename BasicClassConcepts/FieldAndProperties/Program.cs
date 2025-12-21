namespace FieldAndProperties
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Prop1 obj = new Prop1();

            Console.WriteLine(obj.I = 105);

            Console.WriteLine(obj.S = "Rama");
        }
    }
    public class Prop1
    {
        private int i;
        public int I

        {
            set
            {
                if (value <= 100)
                    i = value;
                else
                    Console.WriteLine("Invalid Marks");
            }
            get
            {
                return i;
            }
        }
        private string s;
        public string S
        {
            set
            { s = value;}
            get
            { return s;}
        }

    }
}





// validation   => are for properties if your code dont have properties your code dont have validataion
// ease of use 


// filed biggind with small letter and property begin eith captal letter
// in get{return validation variable private};