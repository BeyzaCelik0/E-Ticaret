using ETicaret.Data;
using ETicaret.Models;
using ETicaret.Services;
using ETicaret.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
public class HomeController : Controller
{
    private readonly ProductManager _productManager;

    public HomeController(ProductManager productManager)
    {
        _productManager = productManager;
    }
    [HttpGet("")]
    [HttpGet("Home")]
    [HttpGet("Home/Index")]
    public IActionResult Index()
    {
        var categories = new List<int> { 1, 2, 3, 4, 5, 6 };  // Kategoriler
        var productsByCategory = new Dictionary<int, List<Product>>();  // Kategorilere göre ürünler
        var categoryNames = new Dictionary<int, string>();  // Kategori isimleri

        // Kategorileri ve her kategoriye ait ürünleri alıyoruz
        foreach (var categoryId in categories)
        {
            var categoryName = _productManager.GetCategoryNameById(categoryId);
            var products = _productManager.GetProductsByCategory(categoryId).ToList(); 
            categoryNames.Add(categoryId, categoryName);
            productsByCategory.Add(categoryId, products);
        }

        var model = new HomeViewModel
        {
            CategoryNames = categoryNames,
            ProductsByCategory = productsByCategory
        };

        return View(model);
    }


    [HttpGet("Home/Category/{categoryId},{subCategoryId}")]
    public IActionResult Category(int categoryId,int subCategoryId)
    {

        var categoryName = _productManager.GetCategoryNameById(categoryId);

        List<Product> products = new List<Product>();  
        List<Product> subCategories = new List<Product>();  


        // Eğer kategori alt kategorilere sahipse (Bilgisayar Parçaları ve Ev Aletleri)
        if (categoryId == 2 || categoryId == 6)
        {
            // Alt kategorilere ait ürünleri alıyoruz
            subCategories = _productManager.GetProductsBySubCategory(categoryId,subCategoryId);

            // Alt kategoriye ait ürünleri alıyoruz
            if (subCategories.Any())
            {
                // Eğer alt kategori varsa, ürünleri alt kategoriye göre çekiyoruz
                products = new List<Product>(); // Alt kategorilerdeki ürünleri burada yükleyeceğiz
                foreach (var subCategory in subCategories)
                {
                    // Her alt kategori için, alt kategoriye ait ürünleri alıyoruz
                    var productsInSubCategory = _productManager.GetProductsBySubCategory(categoryId,subCategoryId);
                    products.AddRange(productsInSubCategory);  // Tüm ürünleri birleştiriyoruz
                }
            }
        }
        else
        {
            // Alt kategori yoksa, tüm ürünleri bu kategoriye göre alıyoruz
            products = _productManager.GetProductsByCategory(categoryId);
        }

        var model = new CategoryViewModel
        {
            CategoryName = categoryName,
            Products = products,
            SubCategories = subCategories
        };

        return View("Category", model);
    }


    // Ürün detay sayfası için aksiyon
    [HttpGet]
    public IActionResult Details(int productId)
    {
        var product = _productManager.GetProductById(productId); // Veritabanından ürünü getir
        if (product == null)
        {
            return NotFound(); // Ürün bulunamazsa hata göster
        }
        return View("~/Views/Product/Details.cshtml", product);
    }




}
