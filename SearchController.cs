using ETicaret.Data;
using ETicaret.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Text;

namespace ETicaret.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly DatabaseManager _db;
        public SearchController(DatabaseManager db) => _db = db;

        // GET: /api/Search/products?q=asus&categoryId=2&minPrice=10000&maxPrice=40000&sort=price_asc&page=1&pageSize=20
        [HttpGet("products")]
        public ActionResult<object> SearchProducts(
        string? q = null,
        int? categoryId = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? sort = null,
        int page = 1,
        int pageSize = 20)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0 || pageSize > 100) pageSize = 20;
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
                return BadRequest("minPrice maxPrice'dan büyük olamaz.");

            using var conn = _db.GetConnection();
            conn.Open();

            var where = new StringBuilder("WHERE p.IsApproved = 1 ");
            if (!string.IsNullOrWhiteSpace(q))
                where.Append("AND (p.Name LIKE @Q OR p.Description LIKE @Q) ");
            if (categoryId.HasValue)
                where.Append("AND p.CategoryId = @CategoryId ");
            if (minPrice.HasValue)
                where.Append("AND p.Price >= @MinPrice ");
            if (maxPrice.HasValue)
                where.Append("AND p.Price <= @MaxPrice ");

            string orderBy = sort switch
            {
                "price_asc" => "p.Price ASC",
                "price_desc" => "p.Price DESC",
                "name_asc" => "p.Name ASC",
                "name_desc" => "p.Name DESC",
                _ => "p.Id DESC"
            };

            // total
            var countSql = $"SELECT COUNT(*) FROM Products p {where}";
            using var countCmd = new SqlCommand(countSql, conn);
            if (!string.IsNullOrWhiteSpace(q)) countCmd.Parameters.AddWithValue("@Q", $"%{q.Trim()}%");
            if (categoryId.HasValue) countCmd.Parameters.AddWithValue("@CategoryId", categoryId.Value);
            if (minPrice.HasValue) countCmd.Parameters.AddWithValue("@MinPrice", minPrice.Value);
            if (maxPrice.HasValue) countCmd.Parameters.AddWithValue("@MaxPrice", maxPrice.Value);

            var total = (int)countCmd.ExecuteScalar();

            // page
            var sql = $@"
            SELECT p.Id, p.Name, p.Description, p.Price, p.ImageUrl, p.Stock, p.CategoryId
            FROM Products p
            {where}
            ORDER BY {orderBy}
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;";
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(q)) cmd.Parameters.AddWithValue("@Q", $"%{q.Trim()}%");
            if (categoryId.HasValue) cmd.Parameters.AddWithValue("@CategoryId", categoryId.Value);
            if (minPrice.HasValue) cmd.Parameters.AddWithValue("@MinPrice", minPrice.Value);
            if (maxPrice.HasValue) cmd.Parameters.AddWithValue("@MaxPrice", maxPrice.Value);
            cmd.Parameters.AddWithValue("@Skip", (page - 1) * pageSize);
            cmd.Parameters.AddWithValue("@Take", pageSize);

            var items = new List<Product>();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                items.Add(new Product
                {
                    Id = r.GetInt32(r.GetOrdinal("Id")),
                    Name = r.IsDBNull(r.GetOrdinal("Name")) ? null : r.GetString(r.GetOrdinal("Name")),
                    Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description")),
                    Price = r.IsDBNull(r.GetOrdinal("Price")) ? null : r.GetDecimal(r.GetOrdinal("Price")),
                    ImageUrl = r.IsDBNull(r.GetOrdinal("ImageUrl")) ? null : r.GetString(r.GetOrdinal("ImageUrl")),
                    Stock = r.IsDBNull(r.GetOrdinal("Stock")) ? null : r.GetInt32(r.GetOrdinal("Stock")),
                    CategoryId = r.IsDBNull(r.GetOrdinal("CategoryId")) ? null : r.GetInt32(r.GetOrdinal("CategoryId"))
                });
            }

            var hasMore = page * pageSize < total;
            return Ok(new { total, page, pageSize, hasMore, items });
        }

    }
}
