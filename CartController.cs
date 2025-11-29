using ETicaret.Models;
using ETicaret.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;

namespace ETicaret.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Giriş yapan herkesin erişebilmesini sağlıyoruz

    public class CartController : Controller
    {
        private readonly ProductManager _productManager;  // ProductManager'ı enjekte ediyoruz

        // Bellekte geçici bir sepet listesi
        private static List<CartItem> cartItems = new List<CartItem>();

        public CartController(ProductManager productManager)
        {
            _productManager = productManager;  // ProductManager'ı controller'a enjekte ediyoruz
        }

        //yeni yeni yeni
        [HttpGet("/Cart/Index")]
        [AllowAnonymous]
        public IActionResult Login()
            => View("~/Views/Cart/Index.cshtml");


        [HttpGet("carts")]
        public IActionResult GetProducts()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Geçerli kullanıcı bulunamadı.");
            int kullaniciId = int.Parse(userIdClaim.Value);
            var products = CartItem.GetCartItem(kullaniciId);// _productManager.GetCartItem();  // Veritabanından tüm ürünleri alıyoruz
            return Json(products);
        }

        // Sepete ürün ekle
        [HttpPost("add")]
        public IActionResult AddToCart([FromBody] CartItem item)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Geçerli kullanıcı bulunamadı.");

            int userId = int.Parse(userIdClaim.Value);

            item.UserId = userId;

            string connectionString = "Server=(LocalDb)\\MSSQLLocalDB;Database=ETicaretDb;Trusted_Connection=True;";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Sepetteki mevcut ürünü kontrol et (UPDATE yapılacaksa)
                string checkProductQuery = "SELECT COUNT(*) FROM CartItems WHERE UserId = @UserId AND ProductId = @ProductId";
                using (var checkCommand = new SqlCommand(checkProductQuery, connection))
                {
                    checkCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    checkCommand.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;

                    int existingProductCount = (int)checkCommand.ExecuteScalar();

                    if (existingProductCount > 0)
                    {
                        // Ürün varsa, miktarı arttır (UPDATE)
                        string updateQuery = "UPDATE CartItems SET Quantity = Quantity + @Quantity WHERE UserId = @UserId AND ProductId = @ProductId";
                        using (var updateCommand = new SqlCommand(updateQuery, connection))
                        {
                            updateCommand.Parameters.AddWithValue("@Quantity", item.Quantity);
                            updateCommand.Parameters.AddWithValue("@UserId", userId);
                            updateCommand.Parameters.AddWithValue("@ProductId", item.ProductId);

                            updateCommand.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Ürün yoksa, sepete ekle (INSERT)
                        string insertQuery = "INSERT INTO CartItems (UserId, ProductId, Quantity) VALUES (@UserId, @ProductId, @Quantity)";
                        using (var insertCommand = new SqlCommand(insertQuery, connection))
                        {
                            insertCommand.Parameters.AddWithValue("@UserId", userId);
                            insertCommand.Parameters.AddWithValue("@ProductId", item.ProductId);
                            insertCommand.Parameters.AddWithValue("@Quantity", item.Quantity);

                            insertCommand.ExecuteNonQuery();
                        }
                    }
                }
            }

            return Json(new { success = true, message = "Ürün sepete eklendi." });
        }

        // Sepeti listele
        [HttpGet]
        public IActionResult GetCart()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Geçerli kullanıcı bulunamadı.");

            int userId = int.Parse(userIdClaim.Value);

            var userCart = cartItems.Where(c => c.UserId == userId).ToList();
            return Json(userCart);
        }

        // Sepetten ürün çıkar
        //[HttpDelete("remove/{productId}")]
        //public IActionResult RemoveFromCart(int productId)
        //{
        //    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        //    if (userIdClaim == null)
        //        return Unauthorized("Geçerli kullanıcı bulunamadı.");

        //    int userId = int.Parse(userIdClaim.Value);
        //    cartItems.RemoveAll(c => c.UserId == userId && c.ProductId == productId);
        //    return Json(new { message = "Ürün sepetten çıkarıldı." });
        //}

        [HttpDelete("remove/{productId}")]
        public IActionResult RemoveFromCart(int productId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Geçerli kullanıcı bulunamadı.");

            int userId = int.Parse(userIdClaim.Value);

            string connectionString = "Server=(LocalDb)\\MSSQLLocalDB;Database=ETicaretDb;Trusted_Connection=True;";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Sepetteki ürünü silme sorgusu
                string deleteQuery = "DELETE FROM CartItems WHERE Id = @ProductId";

                using (var deleteCommand = new SqlCommand(deleteQuery, connection))
                {
                    deleteCommand.Parameters.AddWithValue("@ProductId", productId);

                    int rowsAffected = deleteCommand.ExecuteNonQuery();  // Sorguyu çalıştırıyoruz

                    if (rowsAffected > 0)
                    {
                        return Json(new { success = true, message = "Ürün sepetten çıkarıldı." });
                    }
                    else
                    {
                        return NotFound("Ürün bulunamadı veya daha önce silindi.");
                    }
                }
            }
        }


        // Sepeti temizle
        [HttpDelete("clear")]
        public IActionResult ClearCart()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Geçerli kullanıcı bulunamadı.");

            int userId = int.Parse(userIdClaim.Value);

            cartItems.RemoveAll(c => c.UserId == userId);
            return Json(new { message = "Sepet temizlendi." });
        }


        [AllowAnonymous]
        [HttpGet("products/{productId}")]
        public IActionResult GetProductById(int productId)
        {
            var product = _productManager.GetProductById(productId);  // Burada ürün ID'sine göre veriyi alıyoruz
            if (product == null)
                return NotFound("Ürün bulunamadı.");
            return Json(product);  // Ürün verisini döndürüyoruz
        }
    }
}




