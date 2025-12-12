using System.Collections.Generic;

namespace CombinedProject.Models
{
    public class HomeIndexViewModel
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Product> Products { get; set; }
        public string Query { get; set; }
    }
}
