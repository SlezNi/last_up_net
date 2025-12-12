using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;

namespace ProjectNamespace.Services
{
    public class CartDto
    {
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
        public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);
        public bool IsEmpty => !Items.Any();
    }
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
    public class ProductDto { public int Id { get; set; } public string Name { get; set; } = string.Empty; public decimal Price { get; set; } }

    public interface ICartService
    {
        CartDto GetCart();
        void SaveCart(CartDto cart);
        void AddToCart(ProductDto product, int qty = 1);
        void UpdateQuantity(int productId, int newQty);
        void RemoveFromCart(int productId);
        void Clear();
    }

    public class SessionCartService : ICartService
    {
        private const string SessionKey = "cart.session";
        private readonly IHttpContextAccessor _ctx;
        public SessionCartService(IHttpContextAccessor ctx) => _ctx = ctx;

        public CartDto GetCart()
        {
            var session = _ctx.HttpContext?.Session;
            if (session == null) return new CartDto();
            var json = session.GetString(SessionKey);
            return string.IsNullOrEmpty(json) ? new CartDto() : JsonSerializer.Deserialize<CartDto>(json)!;
        }

        public void SaveCart(CartDto cart)
        {
            var session = _ctx.HttpContext?.Session;
            if (session == null) return;
            session.SetString(SessionKey, JsonSerializer.Serialize(cart));
        }

        public void AddToCart(ProductDto product, int qty = 1)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);
            if (item == null)
            {
                cart.Items.Add(new CartItemDto {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = qty
                });
            }
            else
            {
                item.Quantity += qty;
            }
            SaveCart(cart);
        }

        public void UpdateQuantity(int productId, int newQty)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item == null) return;
            if (newQty <= 0)
                cart.Items.Remove(item);
            else
                item.Quantity = newQty;
            SaveCart(cart);
        }

        public void RemoveFromCart(int productId)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null) cart.Items.Remove(item);
            SaveCart(cart);
        }

        public void Clear()
        {
            SaveCart(new CartDto());
        }
    }
}
