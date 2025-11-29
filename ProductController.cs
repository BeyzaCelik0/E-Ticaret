using ETicaret.Models;
using ETicaret.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

namespace ETicaret.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller // ControllerBase'i değil, Controller sınıfını kullanıyoruz. web apide controllerbase, MVC tarafında ise Controller sınıfı
    {
        private readonly ProductManager _productManager; // ProductManager sınıfını inject ediyoruz

        // Constructor'da ProductManager'ı enjekte ediyoruz
        public ProductController(ProductManager productManager)
        {
            _productManager = productManager;
        }

        // GET: api/Product
        [HttpGet("products")]
        [AllowAnonymous]
        public ActionResult<List<Product>> GetProducts()
        {
            var products = _productManager.GetAllProducts(); // ProductManager'dan veriyi alıyoruz
            return Ok(products); // Veriyi döndürüyoruz
        }
       
        // GET: api/Product/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public ActionResult<Product> GetProduct(int id)
        {
            var product = _productManager.GetProductById(id); // Ürünü ID ile buluyoruz
            if (product == null)
            {
                return NotFound(); // Eğer ürün bulunamazsa NotFound döndürüyoruz
            }
            return View(product); // Ürünü döndürüyoruz
        }

        // POST: api/Product
        [AllowAnonymous]
        [HttpPost]
        public ActionResult<Product> AddProduct(Product product)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);    //FindFirst 'i FindFirstValue ile değiştirdim
            if (User.IsInRole("admin"))
            {
                var isAdded = _productManager.AddProduct(product); // Ürünü ekliyoruz
                if (isAdded)
                {
                    return Ok(product); // Ürün eklenirse Created döndürüyoruz
                }
            }
            return BadRequest(); // Hata durumunda BadRequest döndürüyoruz
        }

        // PUT: api/Product/5
        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public ActionResult UpdateProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest(); // ID'ler uyuşmazsa BadRequest döndürüyoruz
            }

            var isUpdated = _productManager.UpdateProduct(product); // Ürünü güncelliyoruz
            if (!isUpdated)
            {
                return NotFound(); // Güncelleme başarısızsa NotFound döndürüyoruz
            }

            return NoContent(); // Güncelleme başarılıysa NoContent döndürüyoruz
        }

        // DELETE: api/Product/5
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public ActionResult DeleteProduct(int id)
        {
            var isDeleted = _productManager.DeleteProduct(id); // Ürünü siliyoruz
            if (!isDeleted)
            {
                return NotFound(); // Silme başarısızsa NotFound döndürüyoruz
            }

            return NoContent(); // Silme başarılıysa NoContent döndürüyoruz
        }
    }
}
