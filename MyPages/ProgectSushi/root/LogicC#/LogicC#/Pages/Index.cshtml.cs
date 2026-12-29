using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using LogicC_.Data;
using LogicC_.Models;
using System.Collections.Generic;
using System.Linq;

namespace LogicC_.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;

        public string LogoText { get; set; } = "𝓢𝓾𝓼𝓱𝓲𝓡𝓮𝓼𝓽";
        public string Phone1 { get; set; } = "8 (800) 555-35-35";
        public string Phone2 { get; set; } = "+7 (300) 777-66-66";
        public string WorkTime { get; set; } = "с 10:00 до 23:00";
        public int CartCount { get; set; } = 0;
        public bool IsScrolled { get; set; } = false;

        public List<Product> PopularProducts { get; set; }
        public List<Product> HotProducts { get; set; }
        public List<Product> Sushi { get; set; }
        public List<Product> Drinks { get; set; }

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            PopularProducts = _db.Products
                .Where(p => p.Category == "popular" && p.Stock > 0)
                .ToList();

            HotProducts = _db.Products
                .Where(p => p.Category == "hot" && p.Stock > 0)
                .ToList();

            Sushi = _db.Products
                .Where(p => p.Category == "sushi" && p.Stock > 0)
                .ToList();

            Drinks = _db.Products
                .Where(p => p.Category == "drinks" && p.Stock > 0)
                .ToList();
        }
    }
}