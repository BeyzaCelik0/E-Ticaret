using Microsoft.Data.SqlClient;

namespace ETicaret.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int UserId { get; set; }

        public Product Product { get; set; }  // İlişkili ürün
        public User? User { get; set; }        // İlişkili kullanıcı


        public static List<CartItem> GetCartItem(int userId)
        {
            List<CartItem> c = new List<CartItem>();
            string connectionString = "Server=(LocalDb)\\MSSQLLocalDB;Database=ETicaretDb;Trusted_Connection=True;";
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();


            string productQuery = @"
    SELECT c.Id, 
           c.UserId, 
           c.ProductId, 
           c.Quantity, 
           p.Name, 
           p.Price, 
           p.ImageUrl
    FROM CartItems c
    LEFT JOIN Products p ON c.ProductId = p.Id
    WHERE c.UserId = @userId";

         using (var cmd = new SqlCommand(productQuery, connection))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var cartItems = new CartItem();
                        cartItems.UserId = userId;
                        cartItems.Id = Convert.ToInt32(reader["Id"]);
                        cartItems.Quantity = Convert.ToInt32(reader["Quantity"]); 
                        cartItems.Product = new Product
                        {
                            Id = Convert.ToInt32(reader["ProductId"]),
                            Name = reader["Name"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            ImageUrl = reader["ImageUrl"].ToString()
                        };

                        c.Add(cartItems);
                    }
                }
            }
            
            return c;
        }
    }
}
