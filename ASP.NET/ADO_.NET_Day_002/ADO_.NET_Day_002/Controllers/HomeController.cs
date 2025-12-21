using ADO_.NET_Day_002.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Diagnostics;
namespace ADO.NET_Day_002.Controllers
{
    public class HomeController : Controller
    {
        public IConfiguration Configuration { get; }
        public HomeController(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        
        public IActionResult Index()
        {
            List<Product> productList = new List<Product>();

            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "Select * From Product";
                //string sql = "ReadProduct";

                SqlCommand command = new SqlCommand(sql, connection);
                //command.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader dataReader = command.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        Product products = new Product();
                        products.Id = Convert.ToInt32(dataReader["Id"]);
                        products.Name = Convert.ToString(dataReader["Name"]);
                        products.Price = Convert.ToDecimal(dataReader["Price"]);
                        products.Quantity = Convert.ToInt32(dataReader["Quantity"]);
                        // products.AddedOn = Convert.ToDateTime(dataReader["AddedOn"]);

                        productList.Add(products);
                    }
                }

                connection.Close();
            }
            return View(productList);
        }
        [Route("CallingRouter")]
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
           

            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            using (SqlConnection connection = new SqlConnection(connectionString))
            {


                string sql = "INSERT INTO Product (Id, Name, Price, Quantity) VALUES (@Id, @Name, @Price, @Quantity)";

                //string sql = "ReadProduct";

                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", product.Id);
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@Qauntity", product.Quantity);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            return RedirectToAction("Index");
        }

        // ✅ UPDATE (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Product product = new Product();
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Product WHERE Id=@Id";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        product.Id = (int)reader["Id"];
                        product.Name = reader["Name"].ToString();
                        product.Price = (decimal)reader["Price"];
                        product.Quantity = (int)reader["Quantity"];
                    }
                }
            }
            return View(product);
        }

        // ✅ UPDATE (POST)
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "UPDATE Product SET Name=@Name, Price=@Price, Quantity=@Quantity WHERE Id=@Id";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", product.Id);
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@Quantity", product.Quantity);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            return RedirectToAction("Index");
        }

        // ✅ DELETE (GET)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Product product = new Product();
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Product WHERE Id=@Id";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        product.Id = (int)reader["Id"];
                        product.Name = reader["Name"].ToString();
                        product.Price = (decimal)reader["Price"];
                        product.Quantity = (int)reader["Quantity"];
                    }
                }
            }
            return View(product);
        }

        // ✅ DELETE (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "DELETE FROM Product WHERE Id=@Id";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            return RedirectToAction("Index");
        }
 


[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
