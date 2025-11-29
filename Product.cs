using System.ComponentModel;
using System.Text.Json.Serialization;

namespace ETicaret.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Stock { get; set; }
        public decimal? Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool? IsHome { get; set; }
        public bool? IsApproved { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public string? CategoryName { get; set; }

        public int? SubCategoryId { get; set; }  // alt kategori ID'si
        public Category? SubCategory { get; set; }  //alt kategori bilgisi


        public int Rating { get; set; } = 4; // Sabit değer, örneğin 4 yıldız
        public string StockStatus { get; set; } = "Stokta"; // Sabit metin, "Stokta" veya "Tükendi"

        // Ürün Fiyatı Güncelleme
        public void UpdatePrice(decimal newPrice)
        {
            Price = newPrice;
        }

        // Ürün Stok Güncelleme
        public void UpdateStock(int newStock)
        {
            Stock = newStock;
        }
    }
}
