using AspCore_Application_CRUD_DAY002.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System;
using System.Diagnostics;

namespace AspCore_Application_CRUD_DAY002.Controllers
{
    [Route("student")]  // ✅ Attribute Routing Base
    public class StudentController : Controller
    {
        public IConfiguration Configuration { get; }

        public StudentController(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        [HttpGet]
        [Route("")]
        [Route("index")]   // Matches /student or /student/index
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(Student student)
        {
            List<Student> studentList = new List<Student>();
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Students";
                SqlCommand command = new SqlCommand(sql, connection);

                using (SqlDataReader dataReader = command.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        Student s = new Student
                        {
                           RollNo = Convert.ToInt32(dataReader["RollNo"]),
                            StdName = Convert.ToString(dataReader["StdName"]),
                            Age = Convert.ToInt32(dataReader["Age"]),
                            Gender = Convert.ToString(dataReader["Gender"]),
                            Birthdate = Convert.ToDateTime(dataReader["Birthdate"])
                        };
                        studentList.Add(s);
                    }
                }
                connection.Close();
            }
            return View(studentList);
        }

        [Route("privacy")]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
