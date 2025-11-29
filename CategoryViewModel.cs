using ETicaret.Models; 

namespace ETicaret.ViewModels
{
    public class CategoryViewModel
    {
        public string? CategoryName { get; set; }
        public List<Product> Products { get; set; }
        public List<Product> SubCategories { get; set; }
    }
}
