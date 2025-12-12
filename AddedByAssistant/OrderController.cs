using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectNamespace.Services;
using ProjectNamespace.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectNamespace.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ICartService _cart;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public OrderController(ICartService cart, ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _cart = cart;
            _db = db;
            _userManager = userManager;
        }

        // GET /Order/Create
        public IActionResult Create()
        {
            var cart = _cart.GetCart();
            if (cart.IsEmpty) return RedirectToAction("Index", "Home");
            var guid = Guid.NewGuid();
            TempData["checkoutGuid"] = guid.ToString();
            return RedirectToAction("CreateByGuid", new { guid });
        }

        // GET /Order/Create/{guid}
        [HttpGet("Order/Create/{guid}")]
        public IActionResult CreateByGuid(Guid guid)
        {
            var cart = _cart.GetCart();
            if (cart.IsEmpty) return RedirectToAction("Index", "Home");
            return View("Checkout", cart);
        }

        // POST /Order/Create/{guid}
        [HttpPost("Order/Create/{guid}")]
        public async Task<IActionResult> Submit(Guid guid)
        {
            var user = await _userManager.GetUserAsync(User);
            var cart = _cart.GetCart();
            if (cart.IsEmpty) return RedirectToAction("Index", "Home");

            var order = new Order { UserId = user.Id };
            foreach (var it in cart.Items)
            {
                order.Items.Add(new OrderItem {
                    ProductId = it.ProductId,
                    ProductName = it.ProductName,
                    UnitPrice = it.UnitPrice,
                    Quantity = it.Quantity
                });
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            _cart.Clear();

            return RedirectToAction("CreateSuccess", new { guid = order.Id });
        }

        // GET /Order/CreateSuccess/{guid}
        [HttpGet("Order/CreateSuccess/{guid}")]
        public IActionResult CreateSuccess(Guid guid)
        {
            var order = _db.Orders
                .Where(o => o.Id == guid)
                .Select(o => new {
                    o.Id, o.CreatedAt, o.Status, Items = o.Items
                }).FirstOrDefault();

            if (order == null) return NotFound();
            return View(order);
        }

        // GET /Order/List
        public async Task<IActionResult> List()
        {
            var user = await _userManager.GetUserAsync(User);
            var orders = _db.Orders
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
            return View(orders);
        }
    }
}
