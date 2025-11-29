namespace ETicaret.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public List<Category> SubCategories { get; set; } = new List<Category>(); // Alt kategoriler
        public int? ParentCategoryId { get; set; }

        // Kategoriyi Güncelleme
        public void UpdateCategory(string newName, string newDescription)
        {
            Name = newName;
            Description = newDescription;
        }
    }
}
