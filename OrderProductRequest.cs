using System.Text.Json.Serialization;

namespace ETicaret.Models
{
    public class OrderProductRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        //public decimal Price { get; set; }
        [JsonIgnore] public decimal Price { get; set; }
    }
}
