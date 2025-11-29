using ETicaret.Models;
using ETicaret.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ETicaret.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class ManageController : Controller
    {
        private readonly ProductManager _productManager;

        public ManageController(ProductManager productManager)
        {
            _productManager = productManager; 
        }

        [HttpGet("/Manage/Index")]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View("~/Views/Manage/Index.cshtml");
        }
        [HttpPost("add")]
        public IActionResult AddProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest("Geçersiz ürün verisi.");
            }

            string connectionString = "Server=(LocalDb)\\MSSQLLocalDB;Database=ETicaretDb;Trusted_Connection=True;";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string insertQuery = "INSERT INTO Products (Name, Description, Stock, Price, ImageUrl, IsHome, IsApproved, CategoryId, SubCategoryId) " +
                                     "VALUES (@Name, @Description, @Stock, @Price, @ImageUrl, @CategoryId, @SubCategoryId)";

                using (var command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Description", product.Description);
                    command.Parameters.AddWithValue("@Stock", product.Stock);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@ImageUrl", product.ImageUrl);
                    command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
                    command.Parameters.AddWithValue("@SubCategoryId", product.SubCategoryId);

                    command.ExecuteNonQuery();
                }
            }

            return Json(new { success = true, message = "Ürün başarıyla eklendi." });
        }
        [HttpGet("list")]
        public IActionResult GetProductList()
        {
            var products = _productManager.GetAllProducts(); 

            return Json(products);  
        }
    }
}
