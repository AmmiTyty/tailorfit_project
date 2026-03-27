using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using tailorfit.Models;
using tailorfit.Data;

namespace tailorfit.Controllers
{
    public class CartController : Controller
    {
        private const string SessionKeyCart = "CartSession";
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // 🛒 View Cart
        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        // ➕ Add to Cart (CONNECTED TO DATABASE)
        public IActionResult AddToCart(int id)
        {
            var cart = GetCartFromSession();

            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                var existing = cart.CartItems.FirstOrDefault(x => x.ProductId == product.Id);

                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    cart.CartItems.Add(new CartItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = 1
                    });
                }

                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        // ➕ Increase Quantity
        public IActionResult IncreaseQuantity(int id)
        {
            var cart = GetCartFromSession();

            var item = cart.CartItems.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                item.Quantity++;
                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        // ➖ Decrease Quantity
        public IActionResult DecreaseQuantity(int id)
        {
            var cart = GetCartFromSession();

            var item = cart.CartItems.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    cart.CartItems.Remove(item);
                }

                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        // ❌ Remove Item
        public IActionResult RemoveItem(int id)
        {
            var cart = GetCartFromSession();

            var item = cart.CartItems.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                cart.CartItems.Remove(item);
                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        // 📦 Get Cart from Session
        private CartViewModel GetCartFromSession()
        {
            var sessionCart = HttpContext.Session.GetString(SessionKeyCart);

            if (string.IsNullOrEmpty(sessionCart))
                return new CartViewModel();

            return JsonConvert.DeserializeObject<CartViewModel>(sessionCart) ?? new CartViewModel();
        }

        // 💾 Save Cart to Session
        private void SaveCartToSession(CartViewModel cart)
        {
            var json = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(SessionKeyCart, json);
        }
    }
}