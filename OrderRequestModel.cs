using ETicaret.Controllers;

namespace ETicaret.Models
{
    public class OrderRequestModel
    {
        public string? AddressTitle { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? PostalCode { get; set; }

        public List<OrderProductRequest> Products { get; set; } = new List<OrderProductRequest>();
    }
}
