using ETicaret.Models;

namespace ETicaret.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }   //? kaldırdım
        public DateTime OrderDate { get; set; }  //?kaldırdım
        public string? OrderState { get; set; }
        public string? AddressTitle { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? PostalCode { get; set; }

        // Sipariş Durumu Güncelleme
        public void UpdateOrderState(string newState)
        {
            OrderState = newState;
        }
    }
}
