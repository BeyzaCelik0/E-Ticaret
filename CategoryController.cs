using ETicaret.Data;
using ETicaret.Models;
using ETicaret.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace ETicaret.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : Controller  // ControllerBase'i değil, Controller sınıfını kullanıyoruz
    {
        private readonly DatabaseManager _db;
        private readonly ProductManager _productManager;

        public CategoryController(DatabaseManager db, ProductManager productManager)
        {
            _db = db;
            _productManager = productManager;
        }

        // Kategorileri almak için metod
        [HttpGet]
        public ActionResult<List<Category>> GetCategories()
        {
            var list = new List<Category>();
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT Id, Name, Description FROM Categories ORDER BY Name", conn);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Category
                {
                    Id = r.GetInt32(r.GetOrdinal("Id")),
                    Name = r.IsDBNull(r.GetOrdinal("Name")) ? null : r.GetString(r.GetOrdinal("Name")),
                    Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description"))
                });
            }
            return Ok(list);
        }

        [HttpGet("{parentid}")]
        public ActionResult<List<SubCategory>> GetSubCategories(int parentid)
        {
            var list = new List<SubCategory>();
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT Id, Name, Description, ParentId FROM SubCategories WHERE ParentId = @parentid ORDER BY Name", conn);
            cmd.Parameters.AddWithValue("@parentid", parentid);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new SubCategory
                {
                    Id = r.GetInt32(r.GetOrdinal("Id")),
                    Name = r.IsDBNull(r.GetOrdinal("Name")) ? null : r.GetString(r.GetOrdinal("Name")),
                    Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description")),
                    ParentId = r.GetInt32(r.GetOrdinal("ParentId"))
                });
            }
            return Ok(list);

        }



        // Kategoriyi ID ile almak için metod
      /*  [HttpGet("{id:int}")]
        public ActionResult<Category> GetCategory(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT Id, Name, Description FROM Categories WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return NotFound();

            var cat = new Category
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Name = r.IsDBNull(r.GetOrdinal("Name")) ? null : r.GetString(r.GetOrdinal("Name")),
                Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description"))
            };
            return Ok(cat);
        }
      */
        // Kategorinin ürünlerini almak için metod
        [HttpGet("{id:int}/products")]
        public ActionResult<List<Product>> GetProductsByCategory(int id)
        {
            var products = _productManager.GetProductsByCategory(id);  // Kategoriye ait ürünleri alıyoruz
            return Ok(products);  // Ürünleri geri döndürüyoruz
        }
    }
}
