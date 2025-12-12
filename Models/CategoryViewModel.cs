using System.Collections.Generic;

namespace CombinedProject.Models
{
    public class CategoryViewModel
    {
        public Category Category { get; set; }
        public IEnumerable<Product> Products { get; set; }
    }
}
