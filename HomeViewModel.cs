using ETicaret.Models;
using System.Collections.Generic;

namespace ETicaret.ViewModels
{


    public class HomeViewModel
    {
        public Dictionary<int, string> CategoryNames { get; set; }  // Kategorilerin isimleri
        public Dictionary<int, List<Product>> ProductsByCategory { get; set; }  // Her kategoriye ait 4 ürün
    }

}


