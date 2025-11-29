using ETicaret.Data;
using ETicaret.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;

namespace ETicaret.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly DatabaseManager _databaseManager;

        public OrderController(DatabaseManager databaseManager) //Constructor eklendi
        {
            _databaseManager = databaseManager;
        }

        //private static readonly List<Order> orders = new();
        //private static readonly List<OrderDetails> orderDetails = new();

        //manuel ıd vermek istediğimde kullan 
        //private static int orderIdCounter = 1;
        //private static int orderDetailIdCounter = 1;

        // POST: /api/order/create
        [HttpPost("create")]
        public IActionResult CreateOrder([FromBody] OrderRequestModel request)
        {
            // Null kontrolü ekleniyor
            if (request == null)
                return BadRequest("İstek geçersiz.");

            // Ürün listesi kontrolü
            if (request.Products == null || request.Products.Count == 0)
                return BadRequest("Ürün listesi boş olamaz.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized("Kullanıcı doğrulanamadı.");

            DateTime orderDate = DateTime.Now;

            using (var connection = _databaseManager.GetConnection())
            {
                connection.Open();

                //  LOG TESTİ
                Console.WriteLine(connection.GetType().FullName); // Microsoft.Data.SqlClient.SqlConnection olmalı

                using var testCommand = connection.CreateCommand();
                Console.WriteLine(testCommand.GetType().FullName); // Microsoft.Data.SqlClient.SqlCommand olmalı



                // --- Orders INSERT ---
                using (var orderCommand = connection.CreateCommand())
                {
                    orderCommand.CommandText = @"
                    INSERT INTO Orders (UserId, OrderDate, OrderState, AddressTitle, Address, City, District, PostalCode)
                    VALUES (@UserId, @OrderDate, @OrderState, @AddressTitle, @Address, @City, @District, @PostalCode);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";

                    // TIPLI parametre ekle (AddWithValue kullanma)
                    orderCommand.Parameters.Add(new SqlParameter("@UserId", System.Data.SqlDbType.Int) { Value = userId });
                    orderCommand.Parameters.Add(new SqlParameter("@OrderDate", System.Data.SqlDbType.DateTime2) { Value = orderDate });
                    orderCommand.Parameters.Add(new SqlParameter("@OrderState", System.Data.SqlDbType.NVarChar, 50) { Value = "Hazırlanıyor" });
                    orderCommand.Parameters.Add(new SqlParameter("@AddressTitle", System.Data.SqlDbType.NVarChar, 100) { Value = (object?)request.AddressTitle ?? DBNull.Value });
                    orderCommand.Parameters.Add(new SqlParameter("@Address", System.Data.SqlDbType.NVarChar, 250) { Value = (object?)request.Address ?? DBNull.Value });
                    orderCommand.Parameters.Add(new SqlParameter("@City", System.Data.SqlDbType.NVarChar, 100) { Value = (object?)request.City ?? DBNull.Value });
                    orderCommand.Parameters.Add(new SqlParameter("@District", System.Data.SqlDbType.NVarChar, 100) { Value = (object?)request.District ?? DBNull.Value });
                    orderCommand.Parameters.Add(new SqlParameter("@PostalCode", System.Data.SqlDbType.NVarChar, 20) { Value = (object?)request.PostalCode ?? DBNull.Value });

                    var orderIdObj = orderCommand.ExecuteScalar();
                    if (orderIdObj is null) throw new Exception("SCOPE_IDENTITY null döndü.");
                    int orderId = (int)orderIdObj;

                    foreach (var item in request.Products)
                    {
                        using (var priceCmd = connection.CreateCommand())
                        {
                            priceCmd.CommandText = "SELECT Price FROM Products WHERE Id = @ProductId";
                            priceCmd.Parameters.Add(new SqlParameter("@ProductId", System.Data.SqlDbType.Int) { Value = item.ProductId });
                            var priceObj = priceCmd.ExecuteScalar();
                            if (priceObj is null) throw new Exception($"Ürün yok: {item.ProductId}");
                            var priceFromDb = Convert.ToDecimal(priceObj);

                            using (var detailCmd = connection.CreateCommand())
                            {
                                detailCmd.CommandText = @"
                                INSERT INTO OrderDetails (OrderId, ProductId, Quantity, Price)
                                VALUES (@OrderId, @ProductId, @Quantity, @Price);";

                                detailCmd.Parameters.Add(new SqlParameter("@OrderId", System.Data.SqlDbType.Int) { Value = orderId });
                                detailCmd.Parameters.Add(new SqlParameter("@ProductId", System.Data.SqlDbType.Int) { Value = item.ProductId });
                                detailCmd.Parameters.Add(new SqlParameter("@Quantity", System.Data.SqlDbType.Int) { Value = item.Quantity });
                                detailCmd.Parameters.Add(new SqlParameter("@Price", System.Data.SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = priceFromDb });

                                detailCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }


            return Ok("Sipariş başarıyla veritabanına kaydedildi.");
        }


        [HttpGet("my-orders")]
        public IActionResult GetMyOrders()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized("Kullanıcı doğrulanamadı.");

            using var connection = _databaseManager.GetConnection();
            connection.Open();

            var sql = @"
            SELECT Id, UserId, OrderDate, OrderState, AddressTitle, Address, City, District, PostalCode
            FROM Orders
            WHERE UserId = @UserId
            ORDER BY Id;

            SELECT d.OrderId, d.ProductId, d.Quantity, d.Price
            FROM OrderDetails d
            INNER JOIN Orders o ON o.Id = d.OrderId
            WHERE o.UserId = @UserId
            ORDER BY d.OrderId, d.ProductId;";

            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.Add(new SqlParameter("@UserId", System.Data.SqlDbType.Int) { Value = userId });

            // İki tabloyu tek seferde doldur
            var ds = new DataSet();
            using (var da = new SqlDataAdapter(cmd))
                da.Fill(ds);

            var ordersTable = ds.Tables[0]; // Orders
            var detailsTable = ds.Tables[1]; // OrderDetails

            // orderId -> VM
            var map = new Dictionary<int, OrderVm>();

            foreach (DataRow row in ordersTable.Rows)
            {
                var id = Convert.ToInt32(row["Id"]);
                map[id] = new OrderVm
                {
                    Id = id,
                    UserId = Convert.ToInt32(row["UserId"]),
                    OrderDate = Convert.ToDateTime(row["OrderDate"]),
                    OrderState = row["OrderState"]?.ToString(),
                    AddressTitle = row["AddressTitle"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    City = row["City"]?.ToString(),
                    District = row["District"]?.ToString(),
                    PostalCode = row["PostalCode"]?.ToString(),
                    Details = new List<OrderDetailVm>()
                };
            }

            foreach (DataRow row in detailsTable.Rows)
            {
                var orderId = Convert.ToInt32(row["OrderId"]);
                if (map.TryGetValue(orderId, out var order))
                {
                    var qty = Convert.ToInt32(row["Quantity"]);
                    var price = Convert.ToDecimal(row["Price"]);

                    order.Details.Add(new OrderDetailVm
                    {
                        ProductId = Convert.ToInt32(row["ProductId"]),
                        Quantity = qty,
                        Price = price,
                        Total = qty * price
                    });
                }
            }

            return Ok(map.Values.ToList());
        }

        [Authorize(Roles = "admin")]
        [HttpPut("update-status/{orderId}")]
        public IActionResult UpdateOrderState(int orderId, [FromBody] string newState)
        {
            using var connection = _databaseManager.GetConnection();
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE Orders SET OrderState = @state WHERE Id = @id";
            cmd.Parameters.Add(new SqlParameter("@state", System.Data.SqlDbType.NVarChar, 50) { Value = newState });
            cmd.Parameters.Add(new SqlParameter("@id", System.Data.SqlDbType.Int) { Value = orderId });

            var affected = cmd.ExecuteNonQuery();
            if (affected == 0)
                return NotFound("Sipariş bulunamadı.");

            return Ok("Sipariş durumu güncellendi.");
        }

        private class OrderVm
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public DateTime OrderDate { get; set; }
            public string? OrderState { get; set; }
            public string? AddressTitle { get; set; }
            public string? Address { get; set; }
            public string? City { get; set; }
            public string? District { get; set; }
            public string? PostalCode { get; set; }
            public List<OrderDetailVm> Details { get; set; } = new();
        }
        private class OrderDetailVm
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal Total { get; set; }
        }
    }

}