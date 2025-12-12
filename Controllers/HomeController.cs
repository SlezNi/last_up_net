using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CombinedProject.Models;

namespace CombinedProject.Controllers
{
    public class HomeController : Controller
    {
        // In a real app use DB; here use sample in-memory data for UI
        private static readonly List<Category> _categories = new List<Category>
        {
            new Category { Id = 1, Name = "Electronics", ImageUrl = "/images/categories/electronics.jpg" },
            new Category { Id = 2, Name = "Books", ImageUrl = "/images/categories/books.jpg" },
            new Category { Id = 3, Name = "Clothing", ImageUrl = "/images/categories/clothing.jpg" }
        };
        private static readonly List<Product> _products = new List<Product>
        {
            new Product { Id = 1, CategoryId = 1, Name = "Smartphone", Description = "Fast phone with great camera", Price = 499 },
            new Product { Id = 2, CategoryId = 1, Name = "Laptop", Description = "Lightweight laptop", Price = 899 },
            new Product { Id = 3, CategoryId = 2, Name = "Novel", Description = "Bestselling novel", Price = 19 },
            new Product { Id = 4, CategoryId = 3, Name = "T-Shirt", Description = "100% cotton", Price = 25 }
        };

        public IActionResult Index(string q = null)
        {
            // search by name or description
            var products = string.IsNullOrWhiteSpace(q) ? _products :
                _products.Where(p => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                                  || p.Description.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

            var vm = new HomeIndexViewModel
            {
                Categories = _categories,
                Products = products,
                Query = q
            };
            return View(vm);
        }

        public IActionResult Category(int id)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            if (category == null) return NotFound();
            var products = _products.Where(p => p.CategoryId == id).ToList();
            var vm = new CategoryViewModel
            {
                Category = category,
                Products = products
            };
            return View(vm);
        }

        public IActionResult Product(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}
