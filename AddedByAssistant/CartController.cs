using Microsoft.AspNetCore.Mvc;
using ProjectNamespace.Services;
using System.Linq;

namespace ProjectNamespace.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cart;
        private readonly IProductRepository _products; // assume project has this

        public CartController(ICartService cart, IProductRepository products)
        {
            _cart = cart;
            _products = products;
        }

        public IActionResult Index()
        {
            var model = _cart.GetCart();
            if (model.IsEmpty) return RedirectToAction("Index", "Home");
            return View(model);
        }

        [HttpPost]
        public IActionResult Add(int productId, int qty = 1)
        {
            var p = _products.GetById(productId);
            if (p == null) return NotFound();
            _cart.AddToCart(new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price }, qty);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Increase(int productId)
        {
            var cart = _cart.GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
                _cart.UpdateQuantity(productId, item.Quantity + 1);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Decrease(int productId)
        {
            var cart = _cart.GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
                _cart.UpdateQuantity(productId, item.Quantity - 1);
            var updated = _cart.GetCart();
            if (updated.IsEmpty) return RedirectToAction("Index", "Home");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            _cart.RemoveFromCart(productId);
            var updated = _cart.GetCart();
            if (updated.IsEmpty) return RedirectToAction("Index", "Home");
            return RedirectToAction("Index");
        }
    }
}
