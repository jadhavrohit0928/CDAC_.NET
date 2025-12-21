using System.ComponentModel.DataAnnotations;

namespace MyWebApplication_Day001_Task.Models
{
    //internal class Program
    //{

        //public static void Main()
        //{
        //    List<Employee> list = new List<Employee>();
        //    {
        //        var Emp1 = new Employee { EmpId = 101, Name = "A", Gender = "Male", DeptId = 3, Age = 45, Salary = 25000.00M };
        //        var Emp2 = new Employee { EmpId = 102, Name = "B", Gender = "Female", DeptId = 5, Age = 55, Salary = 25000.00M };
        //        var Emp3 = new Employee { EmpId = 103, Name = "C", Gender = "Female", DeptId = 2, Age = 35, Salary = 25000.00M };
        //        var Emp4 = new Employee { EmpId = 104, Name = "A", Gender = "Male", DeptId = 5, Age = 40, Salary = 25000.00M };
        //        var Emp5 = new Employee { EmpId = 105, Name = "B", Gender = "Male", DeptId = 3, Age = 25, Salary = 25000.00M };
        //        var Emp6 = new Employee { EmpId = 106, Name = "C", Gender = "Female", DeptId = 2, Age = 19, Salary = 25000.00M };
        //        var Emp7 = new Employee { EmpId = 107, Name = "D", Gender = "Male", DeptId = 1, Age = 43, Salary = 25000.00M };
        //        var Emp8 = new Employee { EmpId = 108, Name = "E", Gender = "Male", DeptId = 6, Age = 50, Salary = 25000.00M };
        //        var Emp9 = new Employee { EmpId = 109, Name = "F", Gender = "Female", DeptId = 1, Age = 55, Salary = 25000.00M };
        //        var Emp10 = new Employee { EmpId = 110, Name = "G", Gender = "Male", DeptId = 4, Age = 40, Salary = 25000.00M };
        //    }
        //    ;
        //}

        public class Employee
        {
            [Required(ErrorMessage = "Employee Id is required")]

            public int EmpId { get; set; }

            [Required(ErrorMessage = "Employee Name is required")]
            public string? Name { get; set; }

            [Required(ErrorMessage = "Employee Gender is required")]
            public string? Gender { get; set; }

            [Required]
            [Range(1, 20, ErrorMessage = "It Should not be grater than 20 and less than 1")]
            public int DeptId { get; set; }

            [Required]
            [Range(18, 65, ErrorMessage = "No age Should be less than 18")]
            public int Age { get; set; }

            [Required]
            [Range(0, 50000.00, ErrorMessage = "Salary Should Not be negative or Empty")]
            public decimal Salary { get; set; }

            [Required(ErrorMessage = "Email Required")]
            public String? EmpEmailId { get; set; }
        }
    }


